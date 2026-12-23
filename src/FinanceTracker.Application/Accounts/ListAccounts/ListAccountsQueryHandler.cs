using FinanceTracker.Application.Common;
using MediatR;

namespace FinanceTracker.Application.Accounts.ListAccounts
{
    public sealed class ListAccountsQueryHandler
        : IRequestHandler<ListAccountsQuery, Result<IReadOnlyList<AccountSummaryDto>>>
    {
        private readonly IAccountRepository _accountRepository;

        public ListAccountsQueryHandler(IAccountRepository accountRepository)
        {
            _accountRepository = accountRepository;
        }

        public async Task<Result<IReadOnlyList<AccountSummaryDto>>> Handle(
            ListAccountsQuery request, CancellationToken cancellationToken)
        {
            var accounts = await _accountRepository.GetAllAsync(request.OwnerId, cancellationToken);

            IReadOnlyList<AccountSummaryDto> results = accounts
                .Select(a => new AccountSummaryDto(a.Id, a.Name, a.Type, a.Currency, a.IsClosed))
                .ToList();

            return Result.Success(results);
        }
    }
}
