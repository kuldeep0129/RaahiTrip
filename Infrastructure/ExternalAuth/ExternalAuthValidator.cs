using Application.Common.Exceptions;
using Application.Common.Model;
using Application.Interface.Services;
using Domain.Common.ConstrantEnums;

namespace Infrastructure.ExternalAuth;

public sealed class ExternalAuthValidator : IExternalAuthValidator
{
    private readonly IReadOnlyDictionary<ExternalProvider, IExternalTokenValidator> _validators;

    public ExternalAuthValidator(IEnumerable<IExternalTokenValidator> validators)
    {
        _validators = validators.ToDictionary(v => v.Provider);
    }

    public Task<ExternalUserInfo> ValidateAsync(ExternalProvider provider, string token, CancellationToken ct)
    {
        if (!_validators.TryGetValue(provider, out var validator))
            throw new AppException("Unsupported login provider.", 400);

        return validator.ValidateAsync(token, ct);
    }
}