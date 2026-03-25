using System.ComponentModel.DataAnnotations;
using casestudyforenterbridge.Models;

namespace casestudyforenterbridge.ViewModels;

public class OrderReviewViewModel
{
    public int Id { get; set; }

    [Required]
    public OrderStatus Status { get; set; }

    [StringLength(1000)]
    public string? Notes { get; set; }
}
