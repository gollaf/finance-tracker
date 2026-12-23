using FinanceTracker.Domain.Common;
using FluentValidation;

namespace FinanceTracker.Application.Accounts.ListAccounts
{
    public sealed class ListAccountsQueryValidator : AbstractValidator<ListAccountsQuery>
    {
        public ListAccountsQueryValidator()
        {
            RuleFor(q => q.OwnerId)
                .NotEqual(default(UserId))
                .WithMessage("OwnerId is required.");
        }
    }
}
