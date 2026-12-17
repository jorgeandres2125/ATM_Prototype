using FluentValidation;
using Atm.Application.Queries;

namespace Atm.Application.Validators;

/// <summary>
/// Paging rules shared by every <see cref="PagedQuery"/>; paged request validators add them with <c>Include</c>.
/// The page cap keeps <c>(page - 1) * pageSize</c> inside <see cref="int"/>.
/// </summary>
internal class PagedQueryValidator : AbstractValidator<PagedQuery>
{
    public PagedQueryValidator()
    {
        RuleFor(request => request.Page)
            .InclusiveBetween(PagedQuery.DefaultPage, PagedQuery.MaxPage)
            .WithMessage($"'{{PropertyName}}' must be between {PagedQuery.DefaultPage} and {PagedQuery.MaxPage}.");

        RuleFor(request => request.PageSize)
            .InclusiveBetween(1, PagedQuery.MaxPageSize)
            .WithMessage($"'{{PropertyName}}' must be between 1 and {PagedQuery.MaxPageSize}.");
    }
}
