using FinanceTracker.Application.Accounts.ListAccounts;
using FinanceTracker.Domain.Common;
using FluentAssertions;

namespace FinanceTracker.Application.UnitTests.Accounts.ListAccounts
{
    public class ListAccountsQueryValidatorTests
    {
        private readonly ListAccountsQueryValidator _validator = new();

        [Fact]
        public void Validate_WithValidQuery_IsValid()
        {
            var query = new ListAccountsQuery(new UserId(Guid.NewGuid()));

            _validator.Validate(query).IsValid.Should().BeTrue();
        }

        [Fact]
        public void Validate_WithDefaultOwnerId_IsInvalid()
        {
            var result = _validator.Validate(new ListAccountsQuery(default));

            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.PropertyName == nameof(ListAccountsQuery.OwnerId));
        }
    }
}
