using FinanceTracker.Application.Categories.ListCategories;
using FinanceTracker.Domain.Common;
using FluentAssertions;

namespace FinanceTracker.Application.UnitTests.Categories.ListCategories
{
    public class ListCategoriesQueryValidatorTests
    {
        private readonly ListCategoriesQueryValidator _validator = new();

        [Fact]
        public void Validate_WithValidQuery_IsValid()
        {
            var query = new ListCategoriesQuery(new UserId(Guid.NewGuid()));

            _validator.Validate(query).IsValid.Should().BeTrue();
        }

        [Fact]
        public void Validate_WithDefaultOwnerId_IsInvalid()
        {
            var result = _validator.Validate(new ListCategoriesQuery(default));

            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.PropertyName == nameof(ListCategoriesQuery.OwnerId));
        }
    }
}
