using casestudyforenterbridge.Models;

namespace casestudyforenterbridge.ViewModels;

public class ProductCatalogViewModel
{
    public ProductCatalogQuery Query { get; init; } = new();
    public PaginatedResult<ProductSummary> Products { get; init; } = new();
    public IReadOnlyList<string> Categories { get; init; } = [];
}
