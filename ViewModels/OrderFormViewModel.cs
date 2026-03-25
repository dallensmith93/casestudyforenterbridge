using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace casestudyforenterbridge.ViewModels;

public class OrderFormViewModel
{
    [Required]
    [Display(Name = "Submitted by")]
    [StringLength(120)]
    public string SubmittedByName { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Notes { get; set; }

    public List<OrderItemInputViewModel> Items { get; set; } = [new()];

    public List<SelectListItem> ProductOptions { get; set; } = [];

    public int? ReorderSourceOrderId { get; set; }
}
