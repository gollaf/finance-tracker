using FinanceTracker.Application.Common;
using FinanceTracker.Domain.Common;
using MediatR;

namespace FinanceTracker.Application.Categories.ListCategories
{
    /// <summary>
    /// Every Category of one owner, ordered by name, as a flat list: each
    /// entry carries its ParentCategoryId, so a client can build the tree.
    /// </summary>
    public sealed record ListCategoriesQuery(UserId OwnerId) : IRequest<Result<IReadOnlyList<CategorySummaryDto>>>;
}
