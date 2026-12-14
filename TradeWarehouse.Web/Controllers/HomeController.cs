using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TradeWarehouse.Web.Data;
using TradeWarehouse.Web.ViewModels;

namespace TradeWarehouse.Web.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly AppDbContext _db;
    public HomeController(AppDbContext db) { _db = db; }

    public async Task<IActionResult> Index(DateTime? dateFrom, DateTime? dateTo, int? productType, int? supplier, int? warehouse)
    {
        var today = DateTime.UtcNow.Date;

        var minOrderDate = await _db.Orders.MinAsync(o => (DateTime?)o.OrderDate) ?? today;
        var maxOrderDate = await _db.Orders.MaxAsync(o => (DateTime?)o.OrderDate) ?? today;

        var defaultFrom = minOrderDate.Date;
        var defaultTo = maxOrderDate.Date;

        var from = DateTime.SpecifyKind((dateFrom ?? defaultFrom).Date, DateTimeKind.Utc);
        var to = DateTime.SpecifyKind((dateTo ?? defaultTo).Date, DateTimeKind.Utc);

        if (from > to) (from, to) = (to, from);

        var productTypes = await _db.Products
            .GroupBy(x => x.ProductType)
            .Select(g => new SelectListItem { Value = g.Key, Text = g.Key })
            .ToListAsync();
        productTypes.Insert(0, new SelectListItem { Value = "", Text = "Все типы" });

        var suppliers = await _db.Suppliers
            .OrderBy(x => x.Name)
            .Select(x => new SelectListItem { Value = x.SupplierId.ToString(), Text = x.Name })
            .ToListAsync();
        suppliers.Insert(0, new SelectListItem { Value = "", Text = "Все поставщики" });

        var warehouses = await _db.Warehouses
            .OrderBy(x => x.Name)
            .Select(x => new SelectListItem { Value = x.WarehouseId.ToString(), Text = x.Name })
            .ToListAsync();
        warehouses.Insert(0, new SelectListItem { Value = "", Text = "Все склады" });

        var orderIdsInPeriod = await _db.Orders
            .Where(o => o.OrderDate.Date >= from && o.OrderDate.Date <= to)
            .Select(o => o.OrderId).ToListAsync();

        var deliveryIdsInPeriod = await _db.Deliveries
            .Where(d => d.DeliveryDate.Date >= from && d.DeliveryDate.Date <= to)
            .Select(d => d.DeliveryId).ToListAsync();

        var orderItemsQuery = _db.OrderItems
            .Where(oi => orderIdsInPeriod.Contains(oi.OrderId))
            .Join(_db.Products, oi => oi.ProductId, p => p.ProductId, (oi, p) => new { oi.OrderId, oi.WarehouseId, oi.Quantity, p.ProductType, p.SupplierId, p.SalePrice });

        var deliveryItemsQuery = _db.DeliveryItems
            .Where(di => deliveryIdsInPeriod.Contains(di.DeliveryId))
            .Join(_db.Products, di => di.ProductId, p => p.ProductId, (di, p) => new { di.DeliveryId, di.Quantity, p.ProductType, p.SupplierId });

        if (productType.HasValue && productType.Value < productTypes.Count)
        {
            var pt = productTypes[productType.Value].Value;
            orderItemsQuery = orderItemsQuery.Where(x => x.ProductType == pt);
            deliveryItemsQuery = deliveryItemsQuery.Where(x => x.ProductType == pt);
        }

        if (supplier.HasValue)
        {
            orderItemsQuery = orderItemsQuery.Where(x => x.SupplierId == supplier);
            deliveryItemsQuery = deliveryItemsQuery.Where(x => x.SupplierId == supplier);
        }

        if (warehouse.HasValue)
        {
            orderItemsQuery = orderItemsQuery.Where(x => x.WarehouseId == warehouse);
        }

        var orderItemsInPeriod = await orderItemsQuery.ToListAsync();

        var totalRevenue = orderItemsInPeriod.Sum(x => x.Quantity * x.SalePrice);
        var totalOrdersInPeriod = orderIdsInPeriod.Count;
        var totalItemsSold = orderItemsInPeriod.Sum(x => x.Quantity);
        var avgOrderValue = totalOrdersInPeriod > 0 ? totalRevenue / totalOrdersInPeriod : 0;

        var completedOrders = await _db.Orders
            .Where(o => orderIdsInPeriod.Contains(o.OrderId) && o.Status != null && o.Status.Name == "выполнен")
            .CountAsync();
        var cancelledOrders = await _db.Orders
            .Where(o => orderIdsInPeriod.Contains(o.OrderId) && o.Status != null && o.Status.Name == "отменен")
            .CountAsync();
        var completionRate = totalOrdersInPeriod > 0 ? (double)completedOrders / totalOrdersInPeriod * 100 : 0;

        var deliveriesCount = deliveryIdsInPeriod.Count;
        var deliveredItems = await _db.DeliveryItems
            .Where(di => deliveryIdsInPeriod.Contains(di.DeliveryId))
            .SumAsync(di => (int?)di.Quantity) ?? 0;

        var productTypeStats = await _db.Products
            .GroupBy(x => x.ProductType)
            .Select(g => new { label = g.Key, value = g.Count() })
            .ToListAsync();

        var orderStatuses = await _db.Orders
            .Where(o => o.OrderDate.Date >= from && o.OrderDate.Date <= to)
            .Join(_db.Statuses, o => o.StatusId, s => s.StatusId, (o, s) => s.Name)
            .GroupBy(x => x).Select(g => new { label = g.Key, value = g.Count() })
            .ToListAsync();

        var clientOrders = await _db.Orders
            .Where(o => o.OrderDate.Date >= from && o.OrderDate.Date <= to)
            .Join(_db.Clients, o => o.ClientId, c => c.ClientId, (o, c) => c.Name)
            .GroupBy(x => x).Select(g => new { label = g.Key, value = g.Count() })
            .OrderByDescending(x => x.value).Take(5).ToListAsync();

        var supplierDeliveries = await _db.Deliveries
            .Where(d => d.DeliveryDate.Date >= from && d.DeliveryDate.Date <= to)
            .GroupJoin(_db.Suppliers, d => d.SupplierId, s => (int?)s.SupplierId,
                (d, suppliers) => new { Supplier = suppliers.Select(x => x.Name).FirstOrDefault() ?? "Без поставщика" })
            .GroupBy(x => x.Supplier).Select(g => new { label = g.Key, value = g.Count() })
            .ToListAsync();

        var topProducts = await _db.OrderItems
            .Where(oi => orderIdsInPeriod.Contains(oi.OrderId))
            .Join(_db.Products, i => i.ProductId, p => p.ProductId, (i, p) => new { p.Name, i.Quantity, p.SalePrice })
            .GroupBy(x => x.Name).Select(g => new { label = g.Key, value = g.Sum(x => x.Quantity), revenue = g.Sum(x => x.Quantity * x.SalePrice) })
            .OrderByDescending(x => x.value).Take(5).ToListAsync();

        var revenueByDay = await _db.OrderItems
            .Where(oi => orderIdsInPeriod.Contains(oi.OrderId))
            .Join(_db.Orders, oi => oi.OrderId, o => o.OrderId, (oi, o) => new { o.OrderDate, oi.ProductId, oi.Quantity })
            .Join(_db.Products, x => x.ProductId, p => p.ProductId, (x, p) => new { x.OrderDate, x.Quantity, p.SalePrice })
            .GroupBy(x => x.OrderDate.Date)
            .Select(g => new { date = g.Key, revenue = g.Sum(x => x.Quantity * x.SalePrice) })
            .OrderBy(x => x.date).ToListAsync();

        var ordersByDay = await _db.Orders
            .Where(o => orderIdsInPeriod.Contains(o.OrderId))
            .GroupBy(o => o.OrderDate.Date)
            .Select(g => new { date = g.Key, count = g.Count() })
            .OrderBy(x => x.date).ToListAsync();

        var revenueByProductType = await _db.OrderItems
            .Where(oi => orderIdsInPeriod.Contains(oi.OrderId))
            .Join(_db.Products, oi => oi.ProductId, p => p.ProductId, (oi, p) => new { oi.Quantity, p.SalePrice, p.ProductType })
            .GroupBy(x => x.ProductType)
            .Select(g => new { label = g.Key, value = g.Sum(x => x.Quantity * x.SalePrice) })
            .ToListAsync();

        var revenueBySupplier = await _db.OrderItems
            .Where(oi => orderIdsInPeriod.Contains(oi.OrderId))
            .Join(_db.Products, oi => oi.ProductId, p => p.ProductId, (oi, p) => new { oi.Quantity, p.SalePrice, p.SupplierId })
            .GroupJoin(_db.Suppliers, x => x.SupplierId, s => (int?)s.SupplierId, (x, suppliers) => new { x.Quantity, x.SalePrice, Supplier = suppliers.Select(s => s.Name).FirstOrDefault() ?? "Собственное производство" })
            .Where(x => x.Supplier != "Собственное производство")
            .GroupBy(x => x.Supplier)
            .Select(g => new { label = g.Key, value = g.Sum(x => x.Quantity * x.SalePrice) })
            .OrderByDescending(x => x.value).Take(10).ToListAsync();

        var recentOrders = await _db.Orders.OrderByDescending(x => x.OrderDate)
            .Take(5).Select(x => "Заказ №" + x.OrderId + " (" + x.OrderDate.ToString("dd.MM.yyyy") + ")").ToListAsync();

        var model = new DashboardViewModel
        {
            ProductsCount = await _db.Products.CountAsync(),
            OrdersCount = await _db.Orders.CountAsync(),
            ClientsCount = await _db.Clients.CountAsync(),
            SuppliersCount = await _db.Suppliers.CountAsync(),
            RecentOrders = recentOrders,
            DateFrom = from,
            DateTo = to,
            ProductTypeFilter = productType,
            SupplierFilter = supplier,
            WarehouseFilter = warehouse,
            ProductTypes = productTypes,
            Suppliers = suppliers,
            Warehouses = warehouses,
            TotalRevenue = totalRevenue,
            TotalOrdersInPeriod = totalOrdersInPeriod,
            TotalItemsSold = totalItemsSold,
            AvgOrderValue = avgOrderValue,
            CompletedOrders = completedOrders,
            CancelledOrders = cancelledOrders,
            CompletionRate = Math.Round(completionRate, 1),
            DeliveriesCount = deliveriesCount,
            DeliveredItems = deliveredItems
        };

        ViewBag.ProductTypes = JsonSerializer.Serialize(productTypeStats);
        ViewBag.OrderStatuses = JsonSerializer.Serialize(orderStatuses);
        ViewBag.ClientOrders = JsonSerializer.Serialize(clientOrders);
        ViewBag.SupplierDeliveries = JsonSerializer.Serialize(supplierDeliveries);
        ViewBag.TopProducts = JsonSerializer.Serialize(topProducts);
        ViewBag.RevenueByDay = JsonSerializer.Serialize(revenueByDay.Select(x => new { label = x.date.ToString("dd.MM"), value = x.revenue }));
        ViewBag.OrdersByDay = JsonSerializer.Serialize(ordersByDay.Select(x => new { label = x.date.ToString("dd.MM"), value = x.count }));
        ViewBag.RevenueByProductType = JsonSerializer.Serialize(revenueByProductType);
        ViewBag.RevenueBySupplier = JsonSerializer.Serialize(revenueBySupplier);

        return View(model);
    }

    public IActionResult Privacy() => View();
    public IActionResult Error() => View();
}