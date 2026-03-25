using casestudyforenterbridge.Models;
using casestudyforenterbridge.Services;
using casestudyforenterbridge.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace casestudyforenterbridge.Controllers;

public class ProductsController(IEnterBridgeApiService apiService) : Controller
{
    public async Task<IActionResult> Index([FromQuery] ProductCatalogQuery query, CancellationToken cancellationToken)
    {
        query.PageNumber = Math.Max(1, query.PageNumber);
        query.PageSize = query.PageSize is <= 0 or > 60 ? 24 : query.PageSize;

        try
        {
            var viewModel = new ProductCatalogViewModel
            {
                Query = query,
                Categories = await apiService.GetCategoriesAsync(cancellationToken),
                Products = await apiService.GetProductsAsync(query, cancellationToken)
            };

            return View(viewModel);
        }
        catch (HttpRequestException)
        {
            return View("ApiUnavailable", model: "The EnterBridge API is currently unavailable, so product data could not be loaded.");
        }
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        try
        {
            var product = await apiService.GetProductAsync(id, cancellationToken);
            if (product is null)
            {
                return NotFound();
            }

            var priceHistory = await apiService.GetPriceHistoryAsync(id, cancellationToken: cancellationToken);
            var viewModel = new ProductDetailsViewModel
            {
                Product = product,
                PriceHistory = priceHistory,
                TrendSummary = apiService.BuildTrendSummary(priceHistory)
            };

            return View(viewModel);
        }
        catch (HttpRequestException)
        {
            return View("ApiUnavailable", model: "The EnterBridge API is currently unavailable, so this product's live price history could not be loaded.");
        }
    }
}
