namespace Atm.Application.DTOs;

/// <summary>
/// Gets one page of an account history, newest first.
/// </summary>
public record class GetTransactionsRequestDto(Guid AccountId, int Page, int PageSize) : PagedRequestDto(Page, PageSize);
