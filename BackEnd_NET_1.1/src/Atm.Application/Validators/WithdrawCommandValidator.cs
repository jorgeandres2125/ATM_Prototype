using FluentValidation;
using Atm.Application.Commands;

namespace Atm.Application.Validators;

/// <summary>
/// Input rules for <see cref="WithdrawCommand"/>.
/// </summary>
internal class WithdrawCommandValidator : AbstractValidator<WithdrawCommand>
{
    public WithdrawCommandValidator()
    {
        RuleFor(request => request.AccountId).RequiredId();
        RuleFor(request => request.Amount).ValidAmount();
    }
}
