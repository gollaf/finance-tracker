using FinanceTracker.Domain.Accounts;
using FinanceTracker.Domain.Common;
using FinanceTracker.Infrastructure.Persistence;
using FinanceTracker.Infrastructure.Persistence.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;

namespace FinanceTracker.Infrastructure.IntegrationTests.Persistence.Repositories
{
    public sealed class AccountRepositoryTests : IAsyncLifetime
    {
        private static readonly UserId Owner = new(Guid.NewGuid());
        private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:16-alpine")
            .Build();

        private FinanceTrackerDbContext _context = null!;
        private AccountRepository _repository = null!;

        public async Task InitializeAsync()
        {
            await _postgres.StartAsync();

            var optionsBuilder = new DbContextOptionsBuilder<FinanceTrackerDbContext>()
                .UseNpgsql(_postgres.GetConnectionString());

            _context = new FinanceTrackerDbContext(optionsBuilder.Options);
            await _context.Database.MigrateAsync();

            _repository = new AccountRepository(_context);
        }

        public async Task DisposeAsync()
        {
            await _context.DisposeAsync();
            await _postgres.DisposeAsync();
        }

        [Fact]
        public async Task AddAsync_ThenGetByIdAsync_RoundTripsAllFields()
        {
            var account = Account.Create(Owner, "Checking", AccountType.Checking, "USD");

            await _repository.AddAsync(account, CancellationToken.None);
            var loaded = await _repository.GetByIdAsync(Owner, account.Id, CancellationToken.None);

            loaded.Should().NotBeNull();
            loaded!.Id.Should().Be(account.Id);
            loaded.OwnerId.Should().Be(Owner);
            loaded.Name.Should().Be("Checking");
            loaded.Type.Should().Be(AccountType.Checking);
            loaded.Currency.Should().Be("USD");
            loaded.IsClosed.Should().BeFalse();
        }

        [Theory]
        [InlineData(AccountType.Checking)]
        [InlineData(AccountType.Savings)]
        [InlineData(AccountType.Credit)]
        [InlineData(AccountType.Cash)]
        [InlineData(AccountType.Investment)]
        public async Task AddAsync_ThenGetByIdAsync_RoundTripsEveryAccountType(AccountType type)
        {
            var account = Account.Create(Owner, "Test", type, "USD");

            await _repository.AddAsync(account, CancellationToken.None);
            var loaded = await _repository.GetByIdAsync(Owner, account.Id, CancellationToken.None);

            loaded!.Type.Should().Be(type);
        }

        [Fact]
        public async Task GetByIdAsync_WithUnknownId_ReturnsNull()
        {
            var loaded = await _repository.GetByIdAsync(Owner, AccountId.New(), CancellationToken.None);

            loaded.Should().BeNull();
        }

        [Fact]
        public async Task GetByIdAsync_ForAnotherOwner_ReturnsNull()
        {
            var account = Account.Create(Owner, "Checking", AccountType.Checking, "USD");
            await _repository.AddAsync(account, CancellationToken.None);

            var loaded = await _repository.GetByIdAsync(new UserId(Guid.NewGuid()), account.Id, CancellationToken.None);

            loaded.Should().BeNull();
        }

        [Fact]
        public async Task GetAllAsync_ReturnsEveryAccountOrderedByNameIncludingClosedOnes()
        {
            await _repository.AddAsync(Account.Create(Owner, "Savings", AccountType.Savings, "USD"), CancellationToken.None);
            await _repository.AddAsync(Account.Create(Owner, "Cash", AccountType.Cash, "USD"), CancellationToken.None);

            var closed = Account.Create(Owner, "Old card", AccountType.Credit, "USD");
            closed.Close();
            await _repository.AddAsync(closed, CancellationToken.None);

            var all = await _repository.GetAllAsync(Owner, CancellationToken.None);

            all.Select(a => a.Name).Should().Equal("Cash", "Old card", "Savings");
            all.Single(a => a.Id == closed.Id).IsClosed.Should().BeTrue();
        }

        [Fact]
        public async Task GetAllAsync_ReturnsOnlyTheOwnersAccounts()
        {
            await _repository.AddAsync(Account.Create(Owner, "Checking", AccountType.Checking, "USD"), CancellationToken.None);
            await _repository.AddAsync(
                Account.Create(new UserId(Guid.NewGuid()), "Someone else's", AccountType.Checking, "USD"), CancellationToken.None);

            var all = await _repository.GetAllAsync(Owner, CancellationToken.None);

            all.Select(a => a.Name).Should().Equal("Checking");
        }
    }
}
