using FluentValidation;
using Atm.Application.Queries;

namespace Atm.Application.Validators;

/// <summary>
/// Input rules for <see cref="GetAccountsQuery"/>.
/// </summary>
internal class GetAccountsQueryValidator : AbstractValidator<GetAccountsQuery>
{
    public GetAccountsQueryValidator() => Include(new PagedQueryValidator());
}
