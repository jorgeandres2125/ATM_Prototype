using FluentValidation;
using Atm.Application.Commands;

namespace Atm.Application.Validators;

/// <summary>
/// Input rules for <see cref="TransferCommand"/>. The domain checks the same-account rule again.
/// </summary>
internal class TransferCommandValidator : AbstractValidator<TransferCommand>
{
    public TransferCommandValidator()
    {
        RuleFor(request => request.SourceAccountId).RequiredId();

        RuleFor(request => request.DestinationAccountId)
            .RequiredId()
            .NotEqual(request => request.SourceAccountId)
            .WithMessage("The destination account must be different from the source account.");

        RuleFor(request => request.Amount).ValidAmount();
    }
}
