using casestudyforenterbridge.Models;

namespace casestudyforenterbridge.ViewModels;

public class OrdersIndexViewModel
{
    public IReadOnlyList<Order> Orders { get; init; } = [];
}
