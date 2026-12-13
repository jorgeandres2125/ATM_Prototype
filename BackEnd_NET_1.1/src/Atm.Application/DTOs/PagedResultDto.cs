namespace Atm.Application.DTOs;

/// <summary>
/// One page of a list and the total number of items across all pages.
/// </summary>
public record class PagedResultDto<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);
