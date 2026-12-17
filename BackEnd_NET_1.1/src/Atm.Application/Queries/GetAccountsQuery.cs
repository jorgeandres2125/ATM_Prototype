namespace Atm.Application.Queries;

/// <summary>
/// Gets one page of the current user's accounts, ordered by number.
/// </summary>
public record class GetAccountsQuery(int Page, int PageSize) : PagedQuery(Page, PageSize);
