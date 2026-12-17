using FluentValidation;
using Atm.Application.Queries;

namespace Atm.Application.Validators;

/// <summary>
/// Input rules for <see cref="GetTransactionsQuery"/>.
/// </summary>
internal class GetTransactionsQueryValidator : AbstractValidator<GetTransactionsQuery>
{
    public GetTransactionsQueryValidator()
    {
        RuleFor(request => request.AccountId).RequiredId();
        Include(new PagedQueryValidator());
    }
}
