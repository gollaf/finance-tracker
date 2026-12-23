namespace FinanceTracker.Api.Categories
{
    public sealed record CategoryResponse(Guid Id, string Name, Guid? ParentCategoryId);
}
