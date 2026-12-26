using Application.Common.Exceptions;
using Application.Common.Model;
using Application.Common.Options;
using Application.Common.SystemMessage;
using Application.Interface.Services;
using Domain.Common.ConstrantEnums;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace Infrastructure.ExternalAuth;

public sealed class FacebookTokenValidator : IExternalTokenValidator
{
    private readonly HttpClient _http;
    private readonly FacebookAuthSettings _settings;

    public FacebookTokenValidator(HttpClient http, IOptions<FacebookAuthSettings> settings)
    {
        _http = http;
        _settings = settings.Value;
    }

    public ExternalProvider Provider => ExternalProvider.Facebook;

    public async Task<ExternalUserInfo> ValidateAsync(string token, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(_settings.AppId) || string.IsNullOrWhiteSpace(_settings.AppSecret))
            throw new AppException("Facebook sign-in is not configured.", 503);

        try
        {
            var version = _settings.GraphApiVersion.Trim('/');
            var appAccessToken = $"{_settings.AppId}|{_settings.AppSecret}";

            var debugUrl = $"{version}/debug_token?input_token={Uri.EscapeDataString(token)}&access_token={Uri.EscapeDataString(appAccessToken)}";
            using var debugResponse = await _http.GetAsync(debugUrl, ct);
            if (!debugResponse.IsSuccessStatusCode)
                throw new UnauthorizedException(AppMessages.InvalidExternalToken);

            using var debugDoc = await JsonDocument.ParseAsync(await debugResponse.Content.ReadAsStreamAsync(ct), cancellationToken: ct);
            if (!debugDoc.RootElement.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Object)
                throw new UnauthorizedException(AppMessages.InvalidExternalToken);

            var isValid = data.TryGetProperty("is_valid", out var validProp) && validProp.ValueKind == JsonValueKind.True;
            var appId = ReadString(data, "app_id");
            var userId = ReadString(data, "user_id");

            if (!isValid || string.IsNullOrEmpty(userId) || !string.Equals(appId, _settings.AppId, StringComparison.Ordinal))
                throw new UnauthorizedException(AppMessages.InvalidExternalToken);

            var meUrl = $"{version}/me?fields=id,email,first_name,last_name,picture.type(large)&access_token={Uri.EscapeDataString(token)}";
            using var meResponse = await _http.GetAsync(meUrl, ct);
            if (!meResponse.IsSuccessStatusCode)
                throw new UnauthorizedException(AppMessages.InvalidExternalToken);

            using var meDoc = await JsonDocument.ParseAsync(await meResponse.Content.ReadAsStreamAsync(ct), cancellationToken: ct);
            var me = meDoc.RootElement;

            var meId = ReadString(me, "id");
            if (!string.Equals(meId, userId, StringComparison.Ordinal))
                throw new UnauthorizedException(AppMessages.InvalidExternalToken);

            var email = ReadString(me, "email");
            if (string.IsNullOrWhiteSpace(email))
                throw new AppException(AppMessages.ExternalEmailMissing, 400);

            string? picture = null;
            if (me.TryGetProperty("picture", out var pic) && pic.ValueKind == JsonValueKind.Object
                && pic.TryGetProperty("data", out var picData) && picData.ValueKind == JsonValueKind.Object)
            {
                picture = ReadString(picData, "url");
            }

            return new ExternalUserInfo(Provider, userId, email.Trim(),
                ReadString(me, "first_name"), ReadString(me, "last_name"), picture,true);
        }
        catch (HttpRequestException)
        {
            throw new AppException(AppMessages.ExternalProviderUnavailable, 502);
        }
        catch (TaskCanceledException) when (!ct.IsCancellationRequested)
        {
            throw new AppException(AppMessages.ExternalProviderUnavailable, 504);
        }
        catch (JsonException)
        {
            throw new AppException(AppMessages.ExternalProviderUnavailable, 502);
        }
    }

    private static string? ReadString(JsonElement obj, string name)
    {
        if (obj.ValueKind != JsonValueKind.Object || !obj.TryGetProperty(name, out var p)) return null;
        return p.ValueKind switch
        {
            JsonValueKind.String => p.GetString(),
            JsonValueKind.Number => p.GetRawText(),
            _ => null
        };
    }
}