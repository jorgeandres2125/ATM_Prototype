using FluentValidation;
using Atm.Application.Abstractions.Repositories;
using Atm.Application.DTOs;
using Atm.Application.Queries;
using Atm.Application.Validators;
using Atm.Domain.DomainServices;

namespace Atm.Application.UseCases;

/// <summary>
/// Reads one page of the current user's accounts, ordered by number.
/// </summary>
internal class GetAccountsUseCase(
    IAtmReadRepository readRepository,
    ICurrentUser currentUser,
    IValidator<GetAccountsQuery> validator)
{
    public async Task<PagedResultDto<AccountDto>> ExecuteAsync(GetAccountsQuery query, CancellationToken cancellationToken)
    {
        await validator.ValidateOrThrowAsync(query, cancellationToken);

        return await readRepository.GetAccountsPageAsync(currentUser.Id, query.Page, query.PageSize, cancellationToken);
    }
}
