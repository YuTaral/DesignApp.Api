using static DesignApp.Domain.Constants;

namespace DesignApp.Application.Objects;

/// <summary>Which shared products to list: a category and/or some ids, one page at a time.</summary>
/// <param name="Category">Only products of this category; <c>null</c> for every category.</param>
/// <param name="Ids">Only these products; <c>null</c> for any.</param>
/// <param name="Skip">How many matching products to leave out first.</param>
/// <param name="Take">How many to list at most.</param>
public sealed record ProductQuery(ProductCategory? Category, IReadOnlyList<Guid>? Ids, int Skip, int Take);
