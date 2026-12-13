using FluentValidation;
using Atm.Application.DTOs;
using Atm.Application.Utilities.Validation;

namespace Atm.Application.Validators;

/// <summary>
/// Input rules for <see cref="WithdrawRequestDto"/>.
/// </summary>
internal class WithdrawRequestDtoValidator : AbstractValidator<WithdrawRequestDto>
{
    public WithdrawRequestDtoValidator()
    {
        RuleFor(request => request.AccountId).RequiredId();
        RuleFor(request => request.Amount).ValidAmount();
    }
}
