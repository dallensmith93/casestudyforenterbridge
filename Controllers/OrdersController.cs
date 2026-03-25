using casestudyforenterbridge.Data;
using casestudyforenterbridge.Models;
using casestudyforenterbridge.Services;
using casestudyforenterbridge.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace casestudyforenterbridge.Controllers;

public class OrdersController(ApplicationDbContext dbContext, IEnterBridgeApiService apiService) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var orders = await dbContext.Orders
            .Include(x => x.Items)
            .OrderByDescending(x => x.SubmittedAt)
            .ToListAsync(cancellationToken);

        return View(new OrdersIndexViewModel { Orders = orders });
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var order = await dbContext.Orders
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (order is null)
        {
            return NotFound();
        }

        return View(new OrderDetailsViewModel { Order = order });
    }

    [HttpGet]
    public async Task<IActionResult> Create(int? reorderFromOrderId, CancellationToken cancellationToken)
    {
        var viewModel = new OrderFormViewModel();

        if (reorderFromOrderId.HasValue)
        {
            var existingOrder = await dbContext.Orders
                .Include(x => x.Items)
                .FirstOrDefaultAsync(x => x.Id == reorderFromOrderId.Value, cancellationToken);

            if (existingOrder is not null)
            {
                viewModel.SubmittedByName = existingOrder.SubmittedByName;
                viewModel.Notes = existingOrder.Notes;
                viewModel.ReorderSourceOrderId = existingOrder.Id;
                viewModel.Items = existingOrder.Items
                    .Select(x => new OrderItemInputViewModel
                    {
                        ProductId = x.ProductId,
                        Quantity = x.Quantity
                    })
                    .ToList();
            }
        }

        try
        {
            await PopulateProductOptionsAsync(viewModel, cancellationToken);
        }
        catch (HttpRequestException)
        {
            return View("ApiUnavailable", model: "The EnterBridge API is currently unavailable, so products cannot be added to a new order right now.");
        }

        if (viewModel.Items.Count == 0)
        {
            viewModel.Items.Add(new OrderItemInputViewModel());
        }

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OrderFormViewModel viewModel, CancellationToken cancellationToken)
    {
        viewModel.Items = viewModel.Items
            .Where(x => x.ProductId.HasValue || x.Quantity.HasValue)
            .ToList();

        if (viewModel.Items.Count == 0)
        {
            ModelState.AddModelError(string.Empty, "Add at least one product line to submit an order.");
        }

        foreach (var item in viewModel.Items)
        {
            if (!item.ProductId.HasValue || !item.Quantity.HasValue)
            {
                ModelState.AddModelError(string.Empty, "Each order line needs both a product and quantity.");
                break;
            }
        }

        if (!ModelState.IsValid)
        {
            await PopulateProductOptionsAsync(viewModel, cancellationToken);
            return View(viewModel);
        }

        IReadOnlyList<ProductSummary> allProducts;
        try
        {
            allProducts = await apiService.GetAllProductsAsync(cancellationToken);
        }
        catch (HttpRequestException)
        {
            ModelState.AddModelError(string.Empty, "The EnterBridge API is currently unavailable, so pricing could not be retrieved.");
            await PopulateProductOptionsAsync(viewModel, cancellationToken);
            return View(viewModel);
        }

        var order = new Order
        {
            SubmittedByName = viewModel.SubmittedByName.Trim(),
            Notes = string.IsNullOrWhiteSpace(viewModel.Notes) ? null : viewModel.Notes.Trim(),
            SubmittedAt = DateTime.UtcNow,
            Status = OrderStatus.Submitted
        };

        foreach (var item in viewModel.Items)
        {
            var productId = item.ProductId.GetValueOrDefault();
            var product = allProducts.FirstOrDefault(x => x.Id == productId);
            PricePoint? latestPrice;
            try
            {
                latestPrice = await apiService.GetLatestPriceAsync(productId, cancellationToken);
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(string.Empty, "The EnterBridge API is currently unavailable, so pricing could not be retrieved.");
                await PopulateProductOptionsAsync(viewModel, cancellationToken);
                return View(viewModel);
            }

            if (product is null || latestPrice is null)
            {
                ModelState.AddModelError(string.Empty, "One or more selected products could not be priced from the API.");
                await PopulateProductOptionsAsync(viewModel, cancellationToken);
                return View(viewModel);
            }

            var quantity = decimal.Round(item.Quantity!.Value, 2);
            var unitPrice = decimal.Round(latestPrice.Amount, 2);

            order.Items.Add(new OrderItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Quantity = quantity,
                UnitPriceAtOrderTime = unitPrice,
                LineTotal = decimal.Round(quantity * unitPrice, 2),
                UnitOfMeasure = latestPrice.UnitOfMeasure
            });
        }

        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync(cancellationToken);

        return RedirectToAction(nameof(Details), new { id = order.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Review(int id, CancellationToken cancellationToken)
    {
        var order = await dbContext.Orders.FindAsync([id], cancellationToken);
        if (order is null)
        {
            return NotFound();
        }

        return View(new OrderReviewViewModel
        {
            Id = order.Id,
            Status = order.Status,
            Notes = order.Notes
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Review(OrderReviewViewModel viewModel, CancellationToken cancellationToken)
    {
        var order = await dbContext.Orders.FindAsync([viewModel.Id], cancellationToken);
        if (order is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(viewModel);
        }

        order.Status = viewModel.Status;
        order.Notes = string.IsNullOrWhiteSpace(viewModel.Notes) ? null : viewModel.Notes.Trim();
        await dbContext.SaveChangesAsync(cancellationToken);

        return RedirectToAction(nameof(Details), new { id = order.Id });
    }

    private async Task PopulateProductOptionsAsync(OrderFormViewModel viewModel, CancellationToken cancellationToken)
    {
        var products = await apiService.GetAllProductsAsync(cancellationToken);
        viewModel.ProductOptions = products
            .Select(x => new SelectListItem($"{x.Name} ({x.Sku})", x.Id.ToString()))
            .ToList();
    }
}
