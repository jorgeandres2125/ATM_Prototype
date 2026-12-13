using FluentValidation;
using Atm.Application.DTOs;
using Atm.Application.Utilities.Validation;

namespace Atm.Application.Validators;

/// <summary>
/// Input rules for <see cref="TransferRequestDto"/>. The domain checks the same-account rule again.
/// </summary>
internal class TransferRequestDtoValidator : AbstractValidator<TransferRequestDto>
{
    public TransferRequestDtoValidator()
    {
        RuleFor(request => request.SourceAccountId).RequiredId();

        RuleFor(request => request.DestinationAccountId)
            .RequiredId()
            .NotEqual(request => request.SourceAccountId)
            .WithMessage("The destination account must be different from the source account.");

        RuleFor(request => request.Amount).ValidAmount();
    }
}
