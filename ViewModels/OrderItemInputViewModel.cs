using System.ComponentModel.DataAnnotations;

namespace casestudyforenterbridge.ViewModels;

public class OrderItemInputViewModel
{
    [Range(1, int.MaxValue)]
    public int? ProductId { get; set; }

    [Range(typeof(decimal), "0.01", "1000000")]
    public decimal? Quantity { get; set; }
}
