using casestudyforenterbridge.Models;

namespace casestudyforenterbridge.ViewModels;

public class ProductDetailsViewModel
{
    public ProductSummary Product { get; init; } = new();
    public IReadOnlyList<PricePoint> PriceHistory { get; init; } = [];
    public PriceTrendSummary TrendSummary { get; init; } = new();
}
