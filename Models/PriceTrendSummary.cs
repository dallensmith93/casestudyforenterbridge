namespace casestudyforenterbridge.Models;

public class PriceTrendSummary
{
    public string Direction { get; init; } = "Stable";
    public decimal LatestAmount { get; init; }
    public decimal BaselineAmount { get; init; }
    public decimal ChangeAmount { get; init; }
    public decimal ChangePercent { get; init; }
    public string Explanation { get; init; } = string.Empty;
}
