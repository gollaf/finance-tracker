using FinanceTracker.Application.Accounts;
using FinanceTracker.Application.Accounts.ListAccounts;
using FinanceTracker.Domain.Accounts;
using FinanceTracker.Domain.Common;
using FluentAssertions;
using NSubstitute;

namespace FinanceTracker.Application.UnitTests.Accounts.ListAccounts
{
    public class ListAccountsQueryHandlerTests
    {
        private static readonly UserId Owner = new(Guid.NewGuid());

        [Fact]
        public async Task Handle_ReturnsEveryAccountInRepositoryOrder()
        {
            var cash = Account.Create(Owner, "Cash", AccountType.Cash, "PLN");
            var oldCard = Account.Create(Owner, "Old card", AccountType.Credit, "EUR");
            oldCard.Close();

            var accountRepository = Substitute.For<IAccountRepository>();
            accountRepository.GetAllAsync(Owner, Arg.Any<CancellationToken>()).Returns(new[] { cash, oldCard });

            var handler = new ListAccountsQueryHandler(accountRepository);

            var result = await handler.Handle(new ListAccountsQuery(Owner), CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.Value.Should().Equal(
                new AccountSummaryDto(cash.Id, "Cash", AccountType.Cash, "PLN", false),
                new AccountSummaryDto(oldCard.Id, "Old card", AccountType.Credit, "EUR", true));
        }

        [Fact]
        public async Task Handle_WithNoAccounts_ReturnsEmptyList()
        {
            var accountRepository = Substitute.For<IAccountRepository>();
            accountRepository.GetAllAsync(Owner, Arg.Any<CancellationToken>()).Returns(Array.Empty<Account>());

            var handler = new ListAccountsQueryHandler(accountRepository);

            var result = await handler.Handle(new ListAccountsQuery(Owner), CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.Value.Should().BeEmpty();
        }
    }
}
