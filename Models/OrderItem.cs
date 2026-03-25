namespace casestudyforenterbridge.Models;

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPriceAtOrderTime { get; set; }
    public decimal LineTotal { get; set; }
    public string UnitOfMeasure { get; set; } = string.Empty;

    public Order? Order { get; set; }
}
