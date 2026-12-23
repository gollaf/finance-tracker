using FinanceTracker.Domain.Common;
using FluentValidation;

namespace FinanceTracker.Application.Categories.ListCategories
{
    public sealed class ListCategoriesQueryValidator : AbstractValidator<ListCategoriesQuery>
    {
        public ListCategoriesQueryValidator()
        {
            RuleFor(q => q.OwnerId)
                .NotEqual(default(UserId))
                .WithMessage("OwnerId is required.");
        }
    }
}
