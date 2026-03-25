using System.ComponentModel.DataAnnotations;

namespace casestudyforenterbridge.Models;

public class Order
{
    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    public string SubmittedByName { get; set; } = string.Empty;

    public DateTime SubmittedAt { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.Submitted;

    [StringLength(1000)]
    public string? Notes { get; set; }

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();

    public decimal TotalAmount => Items.Sum(x => x.LineTotal);
}
