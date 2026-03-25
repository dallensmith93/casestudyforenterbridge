using casestudyforenterbridge.Models;

namespace casestudyforenterbridge.Services;

public interface IEnterBridgeApiService
{
    Task<PaginatedResult<ProductSummary>> GetProductsAsync(ProductCatalogQuery query, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProductSummary>> GetAllProductsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<string>> GetCategoriesAsync(CancellationToken cancellationToken = default);
    Task<ProductSummary?> GetProductAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PricePoint>> GetPriceHistoryAsync(int productId, int pageSize = 60, CancellationToken cancellationToken = default);
    Task<PricePoint?> GetLatestPriceAsync(int productId, CancellationToken cancellationToken = default);
    PriceTrendSummary BuildTrendSummary(IReadOnlyList<PricePoint> prices);
}
