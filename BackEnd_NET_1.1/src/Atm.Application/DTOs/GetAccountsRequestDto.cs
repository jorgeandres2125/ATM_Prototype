namespace Atm.Application.DTOs;

/// <summary>
/// Gets one page of the current user's accounts, ordered by number.
/// </summary>
public record class GetAccountsRequestDto(int Page, int PageSize) : PagedRequestDto(Page, PageSize);
