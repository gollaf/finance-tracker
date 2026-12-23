using FinanceTracker.Domain.Accounts;

namespace FinanceTracker.Api.Accounts
{
    public sealed record AccountResponse(Guid Id, string Name, AccountType Type, string Currency, bool IsClosed);
}
