using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface.Services.Common
{
    public enum FileKind { Image, Video, Pdf }

    // PublicId + Kind DB me save karo, Get/Delete ke liye dono chahiye
    public record StoredFile(string Url, string PublicId, FileKind Kind);
    public interface IFileStorage
    {
        //Task<string> SaveAsync(Stream content, string folder, string extension, CancellationToken ct = default); 
        //void Delete(string? relativePath);
        Task<FileKind?> DetectAsync(Stream content, CancellationToken ct = default);

        // Create
        Task<StoredFile> UploadAsync(Stream content, string folder, CancellationToken ct = default);

        // Get (file na mile to null)
        Task<StoredFile?> GetAsync(string publicId, FileKind kind, CancellationToken ct = default);

        // Update: nayi upload -> persist (DB save) -> purani delete.
        // persist fail hua to nayi file delete ho jati hai, purani safe rehti hai.
        Task<StoredFile> ReplaceAsync(Stream content, string folder, string? oldPublicId, FileKind oldKind,
            Func<StoredFile, Task> persist, CancellationToken ct = default);

        // Delete (kabhi throw nahi karta, fail hone par false)
        Task<bool> DeleteAsync(string? publicId, FileKind kind);
    }
}
