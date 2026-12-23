using FinanceTracker.Application.Common;
using FinanceTracker.Domain.Common;
using MediatR;

namespace FinanceTracker.Application.Accounts.ListAccounts
{
    /// <summary>
    /// Every Account of one owner, closed ones included, ordered by name.
    /// Balances are not part of it: each one is summed from the Account's
    /// Transactions, which GetAccountBalance does for one Account at a time.
    /// </summary>
    public sealed record ListAccountsQuery(UserId OwnerId) : IRequest<Result<IReadOnlyList<AccountSummaryDto>>>;
}
