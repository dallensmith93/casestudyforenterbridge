using System.Net.Http.Json;
using casestudyforenterbridge.Models;
using Microsoft.Extensions.Caching.Memory;

namespace casestudyforenterbridge.Services;

public class EnterBridgeApiService(HttpClient httpClient, IMemoryCache cache) : IEnterBridgeApiService
{
    private static readonly TimeSpan CatalogCacheDuration = TimeSpan.FromMinutes(10);
    private static readonly TimeSpan PriceCacheDuration = TimeSpan.FromMinutes(5);

    public async Task<PaginatedResult<ProductSummary>> GetProductsAsync(ProductCatalogQuery query, CancellationToken cancellationToken = default)
    {
        var url = $"/api/products?PageNumber={query.PageNumber}&PageSize={query.PageSize}&sortBy=name&sortDirection=asc";

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            url += $"&name={Uri.EscapeDataString(query.Search.Trim())}";
        }

        if (!string.IsNullOrWhiteSpace(query.Category))
        {
            url += $"&category={Uri.EscapeDataString(query.Category.Trim())}";
        }

        var response = await httpClient.GetFromJsonAsync<ProductResponse>(url, cancellationToken)
            ?? new ProductResponse();

        return new PaginatedResult<ProductSummary>
        {
            PageNumber = response.PageNumber,
            PageSize = response.PageSize,
            TotalCount = response.TotalCount,
            TotalPages = response.TotalPages,
            HasPreviousPage = response.HasPreviousPage,
            HasNextPage = response.HasNextPage,
            Items = response.Items.Select(MapProduct).ToList()
        };
    }

    public Task<IReadOnlyList<ProductSummary>> GetAllProductsAsync(CancellationToken cancellationToken = default) =>
        cache.GetOrCreateAsync("products:all", async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = CatalogCacheDuration;
            var response = await httpClient.GetFromJsonAsync<ProductResponse>("/api/products?PageNumber=1&PageSize=500&sortBy=name&sortDirection=asc", cancellationToken)
                ?? new ProductResponse();
            return (IReadOnlyList<ProductSummary>)response.Items.Select(MapProduct).ToList();
        })!;

    public Task<IReadOnlyList<string>> GetCategoriesAsync(CancellationToken cancellationToken = default) =>
        cache.GetOrCreateAsync("products:categories", async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = CatalogCacheDuration;
            var categories = await httpClient.GetFromJsonAsync<List<string>>("/api/products/categories", cancellationToken) ?? [];
            return (IReadOnlyList<string>)categories.OrderBy(x => x).ToList();
        })!;

    public Task<ProductSummary?> GetProductAsync(int id, CancellationToken cancellationToken = default) =>
        cache.GetOrCreateAsync($"product:{id}", async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = CatalogCacheDuration;
            var response = await httpClient.GetFromJsonAsync<ProductDto>($"/api/products/{id}", cancellationToken);
            return response is null ? null : MapProduct(response);
        });

    public Task<IReadOnlyList<PricePoint>> GetPriceHistoryAsync(int productId, int pageSize = 60, CancellationToken cancellationToken = default) =>
        cache.GetOrCreateAsync($"prices:{productId}:{pageSize}", async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = PriceCacheDuration;
            var response = await httpClient.GetFromJsonAsync<PriceResponse>($"/api/prices?productId={productId}&PageNumber=1&PageSize={pageSize}&sortBy=DateTime&sortDirection=desc", cancellationToken)
                ?? new PriceResponse();
            return (IReadOnlyList<PricePoint>)response.Items
                .OrderByDescending(x => x.DateTime)
                .Select(MapPrice)
                .ToList();
        })!;

    public async Task<PricePoint?> GetLatestPriceAsync(int productId, CancellationToken cancellationToken = default) =>
        (await GetPriceHistoryAsync(productId, 1, cancellationToken)).FirstOrDefault();

    public PriceTrendSummary BuildTrendSummary(IReadOnlyList<PricePoint> prices)
    {
        if (prices.Count == 0)
        {
            return new PriceTrendSummary
            {
                Explanation = "No price history is available for this product yet."
            };
        }

        var ordered = prices.OrderBy(x => x.DateTime).ToList();
        var baseline = ordered.First();
        var latest = ordered.Last();
        var changeAmount = latest.Amount - baseline.Amount;
        var changePercent = baseline.Amount == 0 ? 0 : Math.Round((changeAmount / baseline.Amount) * 100m, 1);
        var direction = Math.Abs(changePercent) switch
        {
            < 2m => "Stable",
            _ when changePercent > 0 => "Rising",
            _ => "Falling"
        };

        return new PriceTrendSummary
        {
            Direction = direction,
            LatestAmount = latest.Amount,
            BaselineAmount = baseline.Amount,
            ChangeAmount = Math.Round(changeAmount, 2),
            ChangePercent = changePercent,
            Explanation = direction switch
            {
                "Rising" => $"Prices are up {changePercent}% over the visible history window.",
                "Falling" => $"Prices are down {Math.Abs(changePercent)}% over the visible history window.",
                _ => "Prices have been relatively stable across the visible history window."
            }
        };
    }

    private static ProductSummary MapProduct(ProductDto dto) => new()
    {
        Id = dto.Id,
        Name = dto.Name ?? string.Empty,
        Description = dto.Description ?? string.Empty,
        Sku = dto.Sku ?? string.Empty,
        Category = dto.Category ?? string.Empty
    };

    private static PricePoint MapPrice(PriceDto dto) => new()
    {
        Id = dto.Id,
        Amount = dto.Amount,
        DateTime = dto.DateTime,
        Quantity = dto.Quantity,
        UnitOfMeasure = dto.UnitOfMeasure ?? string.Empty,
        ProductId = dto.ProductId
    };

    private sealed class ProductResponse
    {
        public int PageNumber { get; init; }
        public int PageSize { get; init; }
        public int TotalCount { get; init; }
        public int TotalPages { get; init; }
        public bool HasPreviousPage { get; init; }
        public bool HasNextPage { get; init; }
        public List<ProductDto> Items { get; init; } = [];
    }

    private sealed class PriceResponse
    {
        public List<PriceDto> Items { get; init; } = [];
    }

    private sealed class ProductDto
    {
        public int Id { get; init; }
        public string? Name { get; init; }
        public string? Description { get; init; }
        public string? Sku { get; init; }
        public string? Category { get; init; }
    }

    private sealed class PriceDto
    {
        public int Id { get; init; }
        public decimal Amount { get; init; }
        public DateTime DateTime { get; init; }
        public decimal Quantity { get; init; }
        public string? UnitOfMeasure { get; init; }
        public int ProductId { get; init; }
    }
}
