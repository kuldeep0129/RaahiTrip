using Application.Common.Exceptions;
using Application.Common.Model;
using Application.Common.Options;
using Application.Common.SystemMessage;
using Application.Interface.Services;
using Domain.Common.ConstrantEnums;
using Google.Apis.Auth;
using Microsoft.Extensions.Options;

namespace Infrastructure.ExternalAuth;

public sealed class GoogleTokenValidator : IExternalTokenValidator
{
    private readonly GoogleAuthSettings _settings;

    public GoogleTokenValidator(IOptions<GoogleAuthSettings> settings)
    {
        _settings = settings.Value;
    }

    public ExternalProvider Provider => ExternalProvider.Google;

    public async Task<ExternalUserInfo> ValidateAsync(string token, CancellationToken ct)
    {
        if (_settings.ClientIds.Length == 0)
            throw new AppException("Google sign-in is not configured.", 503);

        GoogleJsonWebSignature.Payload payload;
        try
        {
            payload = await GoogleJsonWebSignature.ValidateAsync(token, new GoogleJsonWebSignature.ValidationSettings
            {
                Audience = _settings.ClientIds
            });
        }
        catch (InvalidJwtException)
        {
            throw new UnauthorizedException(AppMessages.InvalidExternalToken);
        }

        if (string.IsNullOrWhiteSpace(payload.Subject) || string.IsNullOrWhiteSpace(payload.Email))
            throw new UnauthorizedException(AppMessages.InvalidExternalToken);

        if (!payload.EmailVerified)
            throw new UnauthorizedException(AppMessages.InvalidExternalToken);

        return new ExternalUserInfo(Provider, payload.Subject, payload.Email.Trim(),
            payload.GivenName, payload.FamilyName, payload.Picture,true);
    }
}