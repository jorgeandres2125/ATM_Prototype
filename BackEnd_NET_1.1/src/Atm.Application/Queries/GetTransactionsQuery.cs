namespace Atm.Application.Queries;

/// <summary>
/// Gets one page of an account history, newest first.
/// </summary>
public record class GetTransactionsQuery(Guid AccountId, int Page, int PageSize) : PagedQuery(Page, PageSize);
