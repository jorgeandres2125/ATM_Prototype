using Atm.Application.Queries;

namespace Atm.Api.HttpRequests;

/// <summary>
/// Paging of a list. Defaults to the first page of 20 items; at most 100 items per page.
/// </summary>
public record class PageRequest
{
    public int Page { get; init; } = PagedQuery.DefaultPage;

    public int PageSize { get; init; } = PagedQuery.DefaultPageSize;

    public GetAccountsQuery ToAccountsQuery() => new(Page, PageSize);

    public GetTransactionsQuery ToTransactionsQuery(Guid accountId) => new(accountId, Page, PageSize);
}
