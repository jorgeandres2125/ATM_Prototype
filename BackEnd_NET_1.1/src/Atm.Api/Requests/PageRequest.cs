using Atm.Application.DTOs;

namespace Atm.Api.Requests;

/// <summary>
/// Paging of a list. Defaults to the first page of 20 items; at most 100 items per page.
/// </summary>
public record class PageRequest
{
    public int Page { get; init; } = PagedRequestDto.DefaultPage;

    public int PageSize { get; init; } = PagedRequestDto.DefaultPageSize;

    public GetAccountsRequestDto ToAccountsDto() => new(Page, PageSize);

    public GetTransactionsRequestDto ToTransactionsDto(Guid accountId) => new(accountId, Page, PageSize);
}
