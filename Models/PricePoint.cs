namespace casestudyforenterbridge.Models;

public class PricePoint
{
    public int Id { get; init; }
    public decimal Amount { get; init; }
    public DateTime DateTime { get; init; }
    public decimal Quantity { get; init; }
    public string UnitOfMeasure { get; init; } = string.Empty;
    public int ProductId { get; init; }
}
