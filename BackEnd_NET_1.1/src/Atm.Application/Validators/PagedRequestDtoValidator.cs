using FluentValidation;
using Atm.Application.DTOs;

namespace Atm.Application.Validators;

/// <summary>
/// Paging rules shared by every <see cref="PagedRequestDto"/>; paged request validators add them with <c>Include</c>.
/// The page cap keeps <c>(page - 1) * pageSize</c> inside <see cref="int"/>.
/// </summary>
internal class PagedRequestDtoValidator : AbstractValidator<PagedRequestDto>
{
    public PagedRequestDtoValidator()
    {
        RuleFor(request => request.Page)
            .InclusiveBetween(PagedRequestDto.DefaultPage, PagedRequestDto.MaxPage)
            .WithMessage($"'{{PropertyName}}' must be between {PagedRequestDto.DefaultPage} and {PagedRequestDto.MaxPage}.");

        RuleFor(request => request.PageSize)
            .InclusiveBetween(1, PagedRequestDto.MaxPageSize)
            .WithMessage($"'{{PropertyName}}' must be between 1 and {PagedRequestDto.MaxPageSize}.");
    }
}
