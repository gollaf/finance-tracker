using FinanceTracker.Domain.Accounts;
using FinanceTracker.Domain.Common;

namespace FinanceTracker.Application.Accounts.ListAccounts
{
    /// <summary>Read-only projection of an Account — queries return this, never the aggregate itself.</summary>
    public sealed record AccountSummaryDto(AccountId Id, string Name, AccountType Type, string Currency, bool IsClosed);
}
