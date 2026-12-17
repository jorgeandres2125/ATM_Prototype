using FluentValidation;
using Atm.Application.Commands;

namespace Atm.Application.Validators;

/// <summary>
/// Input rules for <see cref="DepositCommand"/>.
/// </summary>
internal class DepositCommandValidator : AbstractValidator<DepositCommand>
{
    public DepositCommandValidator()
    {
        RuleFor(request => request.AccountId).RequiredId();
        RuleFor(request => request.Amount).ValidAmount();
    }
}
