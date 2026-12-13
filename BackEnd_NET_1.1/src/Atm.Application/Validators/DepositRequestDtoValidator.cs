using FluentValidation;
using Atm.Application.DTOs;
using Atm.Application.Utilities.Validation;

namespace Atm.Application.Validators;

/// <summary>
/// Input rules for <see cref="DepositRequestDto"/>.
/// </summary>
internal class DepositRequestDtoValidator : AbstractValidator<DepositRequestDto>
{
    public DepositRequestDtoValidator()
    {
        RuleFor(request => request.AccountId).RequiredId();
        RuleFor(request => request.Amount).ValidAmount();
    }
}
