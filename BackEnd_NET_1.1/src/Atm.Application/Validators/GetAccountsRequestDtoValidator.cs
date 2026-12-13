using FluentValidation;
using Atm.Application.DTOs;

namespace Atm.Application.Validators;

/// <summary>
/// Input rules for <see cref="GetAccountsRequestDto"/>.
/// </summary>
internal class GetAccountsRequestDtoValidator : AbstractValidator<GetAccountsRequestDto>
{
    public GetAccountsRequestDtoValidator() => Include(new PagedRequestDtoValidator());
}
