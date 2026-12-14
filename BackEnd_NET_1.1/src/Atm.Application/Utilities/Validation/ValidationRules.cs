using System.Globalization;
using FluentValidation;
using Atm.Domain.Business;

namespace Atm.Application.Utilities.Validation;

/// <summary>
/// FluentValidation rules shared by several validators. The amount rules reuse the <see cref="Money"/> limits.
/// </summary>
internal static class ValidationRules
{
    public static IRuleBuilderOptions<T, Guid> RequiredId<T>(this IRuleBuilder<T, Guid> rule) =>
        rule.NotEmpty().WithMessage("'{PropertyName}' is required.");

    public static IRuleBuilderOptions<T, decimal> ValidAmount<T>(this IRuleBuilderInitial<T, decimal> rule) =>
        rule.Cascade(CascadeMode.Stop)
            .GreaterThan(0m)
            .WithMessage("'{PropertyName}' must be greater than 0.")
            .Must(Money.HasValidPrecision)
            .WithMessage($"'{{PropertyName}}' cannot have more than {Money.MaxDecimals} decimal places.")
            .LessThanOrEqualTo(Money.MaxAmount)
            .WithMessage($"'{{PropertyName}}' cannot exceed {Money.MaxAmount.ToString(CultureInfo.InvariantCulture)}.");
}
