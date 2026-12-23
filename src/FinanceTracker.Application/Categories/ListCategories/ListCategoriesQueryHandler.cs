using FinanceTracker.Application.Common;
using MediatR;

namespace FinanceTracker.Application.Categories.ListCategories
{
    public sealed class ListCategoriesQueryHandler
        : IRequestHandler<ListCategoriesQuery, Result<IReadOnlyList<CategorySummaryDto>>>
    {
        private readonly ICategoryRepository _categoryRepository;

        public ListCategoriesQueryHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<Result<IReadOnlyList<CategorySummaryDto>>> Handle(
            ListCategoriesQuery request, CancellationToken cancellationToken)
        {
            var categories = await _categoryRepository.GetAllAsync(request.OwnerId, cancellationToken);

            IReadOnlyList<CategorySummaryDto> results = categories
                .Select(c => new CategorySummaryDto(c.Id, c.Name, c.ParentCategoryId))
                .ToList();

            return Result.Success(results);
        }
    }
}
