namespace Atm.Application.DTOs;

/// <summary>
/// Base of every request that returns a page: the page number, the page size and their limits.
/// </summary>
public abstract record class PagedRequestDto(int Page, int PageSize)
{
    public const int DefaultPage = 1;
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 100;
    public const int MaxPage = int.MaxValue / MaxPageSize;
}
