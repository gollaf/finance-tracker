using FinanceTracker.Application.Categories;
using FinanceTracker.Application.Categories.ListCategories;
using FinanceTracker.Domain.Categories;
using FinanceTracker.Domain.Common;
using FluentAssertions;
using NSubstitute;

namespace FinanceTracker.Application.UnitTests.Categories.ListCategories
{
    public class ListCategoriesQueryHandlerTests
    {
        private static readonly UserId Owner = new(Guid.NewGuid());

        [Fact]
        public async Task Handle_ReturnsEveryCategoryWithItsParentInRepositoryOrder()
        {
            var food = Category.Create(Owner, "Food");
            var dining = Category.Create(Owner, "Dining", food.Id);

            var categoryRepository = Substitute.For<ICategoryRepository>();
            categoryRepository.GetAllAsync(Owner, Arg.Any<CancellationToken>()).Returns(new[] { dining, food });

            var handler = new ListCategoriesQueryHandler(categoryRepository);

            var result = await handler.Handle(new ListCategoriesQuery(Owner), CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.Value.Should().Equal(
                new CategorySummaryDto(dining.Id, "Dining", food.Id),
                new CategorySummaryDto(food.Id, "Food", null));
        }

        [Fact]
        public async Task Handle_WithNoCategories_ReturnsEmptyList()
        {
            var categoryRepository = Substitute.For<ICategoryRepository>();
            categoryRepository.GetAllAsync(Owner, Arg.Any<CancellationToken>()).Returns(Array.Empty<Category>());

            var handler = new ListCategoriesQueryHandler(categoryRepository);

            var result = await handler.Handle(new ListCategoriesQuery(Owner), CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.Value.Should().BeEmpty();
        }
    }
}
