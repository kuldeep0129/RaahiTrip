using Application.Common.Exceptions;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface.Services.Common
{
    public class CloudinaryFileStorage : IFileStorage
    {
        private const long MB = 1024 * 1024;
        private const string RootFolder = "raahitrip";

        private readonly Cloudinary _cloudinary;
        private readonly ILogger<CloudinaryFileStorage> _logger;

        public CloudinaryFileStorage(IConfiguration configuration, ILogger<CloudinaryFileStorage> logger)
        {
            var section = configuration.GetSection("CloudinarySettings");
            var cloud = section["CloudName"];
            var key = section["ApiKey"];
            var secret = section["ApiSecret"];
            if (string.IsNullOrWhiteSpace(cloud) || string.IsNullOrWhiteSpace(key) || string.IsNullOrWhiteSpace(secret))
                throw new InvalidOperationException("CloudinarySettings (CloudName, ApiKey, ApiSecret) missing.");

            _cloudinary = new Cloudinary(new Account(cloud, key, secret));
            _cloudinary.Api.Secure = true;
            _logger = logger;
        }

        public async Task<FileKind?> DetectAsync(Stream content, CancellationToken ct = default) =>
            (await InspectAsync(content, ct))?.Kind;

        public async Task<StoredFile> UploadAsync(Stream content, string folder, CancellationToken ct = default)
        {
            var (kind, extension) = await InspectAsync(content, ct)
                ?? throw new ArgumentException("Only JPG, PNG, WEBP (max 5 MB), MP4 (max 50 MB) or PDF (max 10 MB) files are allowed.");

            var name = Guid.NewGuid().ToString("N");
            var file = new FileDescription(name + extension, content);
            var path = $"{RootFolder}/{folder}";
            
            RawUploadResult result = kind switch
            {
                FileKind.Image => await _cloudinary.UploadAsync(
                    new ImageUploadParams { File = file, PublicId = $"{path}/{name}" }, ct),
                FileKind.Video => await _cloudinary.UploadAsync(
                    new VideoUploadParams { File = file, PublicId = $"{path}/{name}" }, ct),
                // Raw files ke PublicId me extension zaroori hai
                _ => await _cloudinary.UploadAsync(
                    new RawUploadParams { File = file, PublicId = $"{path}/{name}{extension}" }, "raw", ct)
            };

            if (result.Error != null || result.SecureUrl == null)
            {
                _logger.LogError(
                    "Cloudinary Upload Failed. Error: {Error}, PublicId: {PublicId}, SecureUrl: {SecureUrl}, ResourceType: {ResourceType}",
                    result.Error?.Message,
                    result.PublicId,
                    result.SecureUrl,
                    kind
                );

                throw new AppException(
                    "File upload failed. Please try again.",
                    502
                );
            }

            return new StoredFile(result.SecureUrl.AbsoluteUri, result.PublicId, kind);
        }

        public async Task<StoredFile?> GetAsync(string publicId, FileKind kind, CancellationToken ct = default)
        {
            // Admin API rate limited hai. Normal listing ke liye DB me saved URL use karo.
            var result = await _cloudinary.GetResourceAsync(
                new GetResourceParams(publicId) { ResourceType = ToResourceType(kind) }, ct);

            if (result.StatusCode == HttpStatusCode.NotFound) return null;
            if (result.Error != null)
            {
                _logger.LogError("Cloudinary get failed: {Error}", result.Error.Message);
                throw new AppException("Could not fetch the file.", 502);
            }
            return new StoredFile(result.SecureUrl, result.PublicId, kind);
        }

        public async Task<StoredFile> ReplaceAsync(Stream content, string folder, string? oldPublicId, FileKind oldKind,
            Func<StoredFile, Task> persist, CancellationToken ct = default)
        {
            var uploaded = await UploadAsync(content, folder, ct);
            try
            {
                await persist(uploaded);
            }
            catch
            {
                await DeleteAsync(uploaded.PublicId, uploaded.Kind);
                throw;
            }
            await DeleteAsync(oldPublicId, oldKind);
            return uploaded;
        }

        public async Task<bool> DeleteAsync(string? publicId, FileKind kind)
        {
            if (string.IsNullOrWhiteSpace(publicId)) return false;
            try
            {
                var result = await _cloudinary.DestroyAsync(
                    new DeletionParams(publicId) { ResourceType = ToResourceType(kind), Invalidate = true });
                if (result.Result == "ok") return true;

                _logger.LogWarning("Cloudinary delete {PublicId}: {Result} {Error}", publicId, result.Result, result.Error?.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Cloudinary delete failed for {PublicId}", publicId);
            }
            return false;
        }

        private static ResourceType ToResourceType(FileKind kind) => kind switch
        {
            FileKind.Image => ResourceType.Image,
            FileKind.Video => ResourceType.Video,
            _ => ResourceType.Raw
        };

        private static async Task<(FileKind Kind, string Extension)?> InspectAsync(Stream content, CancellationToken ct)
        {
            var header = new byte[12];
            content.Position = 0;
            var read = await content.ReadAtLeastAsync(header, header.Length, false, ct);
            content.Position = 0;
            if (read < header.Length) return null;

            (FileKind Kind, string Extension, long Max)? type = null;
            if (header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF)
                type = (FileKind.Image, ".jpg", 5 * MB);
            else if (header.AsSpan(0, 8).SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }))
                type = (FileKind.Image, ".png", 5 * MB);
            else if (header.AsSpan(0, 4).SequenceEqual("RIFF"u8) && header.AsSpan(8, 4).SequenceEqual("WEBP"u8))
                type = (FileKind.Image, ".webp", 5 * MB);
            else if (header.AsSpan(4, 4).SequenceEqual("ftyp"u8) && IsMp4Brand(header.AsSpan(8, 4)))
                type = (FileKind.Video, ".mp4", 50 * MB);
            else if (header.AsSpan(0, 5).SequenceEqual("%PDF-"u8))
                type = (FileKind.Pdf, ".pdf", 10 * MB);

            if (type is null || content.Length > type.Value.Max) return null;
            return (type.Value.Kind, type.Value.Extension);
        }

        // HEIC/AVIF/MOV me bhi "ftyp" hota hai, isliye brand check
        private static bool IsMp4Brand(ReadOnlySpan<byte> brand) =>
            brand.SequenceEqual("isom"u8) || brand.SequenceEqual("iso2"u8) || brand.SequenceEqual("mp41"u8) ||
            brand.SequenceEqual("mp42"u8) || brand.SequenceEqual("avc1"u8) || brand.SequenceEqual("M4V "u8) ||
            brand.SequenceEqual("iso5"u8) || brand.SequenceEqual("iso6"u8) || brand.SequenceEqual("dash"u8);

    }
}
