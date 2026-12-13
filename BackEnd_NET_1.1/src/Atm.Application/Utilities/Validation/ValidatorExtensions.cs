using FluentValidation;
using Atm.Application.Exceptions;

namespace Atm.Application.Utilities.Validation;

/// <summary>
/// Runs a validator and turns its failures into <see cref="RequestValidationException"/>, grouped by property.
/// </summary>
internal static class ValidatorExtensions
{
    public static async Task ValidateOrThrowAsync<T>(this IValidator<T> validator, T request, CancellationToken cancellationToken)
    {
        var result = await validator.ValidateAsync(request, cancellationToken);
        if (result.IsValid)
        {
            return;
        }

        var errors = result.Errors
            .GroupBy(failure => failure.PropertyName)
            .ToDictionary(group => group.Key, group => group.Select(failure => failure.ErrorMessage).Distinct().ToArray());

        throw new RequestValidationException(errors);
    }
}
