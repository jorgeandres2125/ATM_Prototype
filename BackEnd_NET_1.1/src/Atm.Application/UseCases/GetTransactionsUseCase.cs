using FluentValidation;
using Atm.Application.Abstractions.Repositories;
using Atm.Application.DTOs;
using Atm.Application.Exceptions;
using Atm.Application.Queries;
using Atm.Application.Validators;
using Atm.Domain.Aggregates;
using Atm.Domain.DomainServices;

namespace Atm.Application.UseCases;

/// <summary>
/// Reads one page of the history of an account of the current user, newest first. Another user's account is reported as not found.
/// </summary>
internal class GetTransactionsUseCase(
    IAtmReadRepository readRepository,
    ICurrentUser currentUser,
    IValidator<GetTransactionsQuery> validator)
{
    public async Task<PagedResultDto<TransactionDto>> ExecuteAsync(GetTransactionsQuery query, CancellationToken cancellationToken)
    {
        await validator.ValidateOrThrowAsync(query, cancellationToken);

        return await readRepository.GetTransactionsPageAsync(currentUser.Id, query.AccountId, query.Page, query.PageSize, cancellationToken)
            ?? throw new NotFoundException(nameof(Account), query.AccountId);
    }
}
