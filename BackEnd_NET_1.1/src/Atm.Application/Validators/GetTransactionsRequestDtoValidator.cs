using FluentValidation;
using Atm.Application.DTOs;
using Atm.Application.Utilities.Validation;

namespace Atm.Application.Validators;

/// <summary>
/// Input rules for <see cref="GetTransactionsRequestDto"/>.
/// </summary>
internal class GetTransactionsRequestDtoValidator : AbstractValidator<GetTransactionsRequestDto>
{
    public GetTransactionsRequestDtoValidator()
    {
        RuleFor(request => request.AccountId).RequiredId();
        Include(new PagedRequestDtoValidator());
    }
}
