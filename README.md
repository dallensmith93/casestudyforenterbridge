# EnterBridge Case Study

Small ASP.NET Core MVC application for a building supplies procurement workflow. The focus is a clean, explainable foundation completed quickly rather than a production-ready system.

## Stack

- ASP.NET Core MVC on .NET 9
- EF Core with SQLite for local order persistence
- `HttpClient` service layer for the EnterBridge read-only API
- Bootstrap plus lightweight custom CSS for responsive UI

## Local Setup

1. Install the .NET 9 SDK.
2. From the project folder, run `dotnet restore`.
3. Run `dotnet run`.
4. Open the local URL shown in the console.

The SQLite database is created automatically on first run as `enterbridge-case-study.db`.

## Architecture Summary

- `Controllers`
  - `ProductsController` handles product catalog and details pages.
  - `OrdersController` handles order creation, list/detail views, reorder support, and lightweight review status updates.
- `Services`
  - `EnterBridgeApiService` encapsulates all EnterBridge API calls and simple in-memory caching to avoid excessive requests.
- `Data`
  - `ApplicationDbContext` stores local `Order` and `OrderItem` records in SQLite.
- `Models`
  - Contains persistence models plus simple API-facing domain models such as products, price points, pagination, and trend summaries.
- `ViewModels`
  - Keeps MVC screens focused and easy to extend without pushing UI concerns into entities or the API service.

## Data Model Summary

### Order

- `Id`
- `SubmittedByName`
- `SubmittedAt`
- `Status`
- `Notes`

### OrderItem

- `Id`
- `OrderId`
- `ProductId`
- `ProductName`
- `Quantity`
- `UnitPriceAtOrderTime`
- `LineTotal`
- `UnitOfMeasure`

## What Was Built

- Product catalog page backed by the EnterBridge API with search, category filtering, and paging.
- Product details page with recent price history and a simple trend summary of `Rising`, `Falling`, or `Stable`.
- Order creation flow that captures submitter name without authentication.
- Local SQLite persistence for orders and order items.
- Historical snapshotting of product name and current API price at order time so old orders remain accurate if future API prices change.
- Orders list and order details pages.
- Reorder support by prefilling a new order from a previous order.
- Lightweight foreman-review groundwork through `OrderStatus` and editable order notes/status.

## What Was Intentionally Deferred

- No authentication.
- No deployment work.
- No automated tests because the timed exercise prioritizes the working application first.
- No full foreman approval workflow or per-line item review/adjustment flow.
- No advanced analytics or charting for price movement.

## Notes On Open-Ended Requirements

- Price movement visibility was implemented as recent price history plus a simple trend summary.
- Repeated ordering was implemented as reorder support from prior orders.
- Foreman review was intentionally deferred, but order status and notes groundwork was included for future extension.

## With More Time

- Add per-line review actions so a foreman can change quantities or reject individual items.
- Add client-side order-line usability improvements such as current price preview and product search.
- Add charts and richer price analytics on product details.
- Add automated tests for the API service, trend summary logic, and order workflows.
- Move database initialization to real EF migrations instead of `EnsureCreated`.
