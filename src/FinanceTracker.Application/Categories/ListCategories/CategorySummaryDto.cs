using FinanceTracker.Domain.Common;

namespace FinanceTracker.Application.Categories.ListCategories
{
    /// <summary>Read-only projection of a Category — queries return this, never the aggregate itself.</summary>
    public sealed record CategorySummaryDto(CategoryId Id, string Name, CategoryId? ParentCategoryId);
}
