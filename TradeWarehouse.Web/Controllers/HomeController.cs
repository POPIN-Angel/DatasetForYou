using System.Globalization;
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

    public async Task<IActionResult> Index(DateTime? dateFrom, DateTime? dateTo, string? productTypeFilter, int? supplierFilter, int? warehouseFilter)
    {
        var today = DateTime.UtcNow.Date;
        var tomorrow = today.AddDays(1);
        var orderDates = await _db.Orders.AsNoTracking()
            .Where(x => x.OrderDate < tomorrow)
            .GroupBy(_ => 1)
            .Select(group => new
            {
                From = (DateTime?)group.Min(x => x.OrderDate),
                To = (DateTime?)group.Max(x => x.OrderDate)
            })
            .SingleOrDefaultAsync();
        var deliveryDates = await _db.Deliveries.AsNoTracking()
            .Where(x => x.DeliveryDate < tomorrow)
            .GroupBy(_ => 1)
            .Select(group => new
            {
                From = (DateTime?)group.Min(x => x.DeliveryDate),
                To = (DateTime?)group.Max(x => x.DeliveryDate)
            })
            .SingleOrDefaultAsync();

        var firstActivity = new[] { orderDates?.From?.Date, deliveryDates?.From?.Date }
            .Where(x => x.HasValue)
            .Select(x => x.GetValueOrDefault())
            .DefaultIfEmpty(new DateTime(today.Year, today.Month, 1))
            .Min();
        var lastActivity = new[] { orderDates?.To?.Date, deliveryDates?.To?.Date }
            .Where(x => x.HasValue)
            .Select(x => x.GetValueOrDefault())
            .DefaultIfEmpty(today)
            .Max();
        var defaultFrom = firstActivity;
        var defaultTo = lastActivity;
        var periodStart = (dateFrom ?? defaultFrom).Date;
        var periodEnd = (dateTo ?? defaultTo).Date;

        if (periodStart > periodEnd)
        {
            ModelState.AddModelError(nameof(DashboardViewModel.DateTo), "Дата начала периода не может быть позже даты окончания.");
            periodStart = defaultFrom;
            periodEnd = today;
        }

        if (periodStart > today)
        {
            ModelState.AddModelError(nameof(DashboardViewModel.DateFrom), "Начало периода не может быть в будущем.");
            periodStart = defaultFrom;
        }

        if (periodEnd > today)
        {
            ModelState.AddModelError(nameof(DashboardViewModel.DateTo), "Окончание периода не может быть в будущем.");
            periodEnd = today;
        }

        periodStart = DateTime.SpecifyKind(periodStart, DateTimeKind.Utc);
        periodEnd = DateTime.SpecifyKind(periodEnd, DateTimeKind.Utc);

        var productTypes = await _db.Products
            .Select(x => x.ProductType)
            .Distinct()
            .OrderBy(x => x)
            .Select(x => new SelectListItem { Value = x, Text = x })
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

        if (productTypeFilter is not null && !productTypes.Any(x => x.Value == productTypeFilter))
        {
            ModelState.AddModelError(nameof(DashboardViewModel.ProductTypeFilter), "Выбранный тип товара не найден.");
            productTypeFilter = null;
        }

        if (supplierFilter.HasValue && !suppliers.Any(x => x.Value == supplierFilter.Value.ToString()))
        {
            ModelState.AddModelError(nameof(DashboardViewModel.SupplierFilter), "Выбранный поставщик не найден.");
            supplierFilter = null;
        }

        if (warehouseFilter.HasValue && !warehouses.Any(x => x.Value == warehouseFilter.Value.ToString()))
        {
            ModelState.AddModelError(nameof(DashboardViewModel.WarehouseFilter), "Выбранный склад не найден.");
            warehouseFilter = null;
        }

        var endExclusive = periodEnd.AddDays(1);
        var hasDimensionFilters = productTypeFilter is not null || supplierFilter.HasValue || warehouseFilter.HasValue;

        var periodOrders = await _db.Orders.AsNoTracking()
            .Where(x => x.OrderDate >= periodStart && x.OrderDate < endExclusive)
            .Select(x => new { x.OrderId, x.OrderDate, x.ClientId, x.StatusId })
            .ToListAsync();

        var salesQuery =
            from item in _db.OrderItems.AsNoTracking()
            join order in _db.Orders.AsNoTracking() on item.OrderId equals order.OrderId
            join product in _db.Products.AsNoTracking() on item.ProductId equals product.ProductId
            join supplier in _db.Suppliers.AsNoTracking() on product.SupplierId equals (int?)supplier.SupplierId into supplierJoin
            from productSupplier in supplierJoin.DefaultIfEmpty()
            where order.OrderDate >= periodStart && order.OrderDate < endExclusive
            select new
            {
                order.OrderId,
                order.OrderDate,
                order.StatusId,
                item.WarehouseId,
                item.Quantity,
                product.Name,
                product.ProductType,
                product.SupplierId,
                SupplierName = productSupplier == null ? "Собственное производство" : productSupplier.Name,
                product.SalePrice
            };

        if (productTypeFilter is not null)
            salesQuery = salesQuery.Where(x => x.ProductType == productTypeFilter);
        if (supplierFilter.HasValue)
            salesQuery = salesQuery.Where(x => x.SupplierId == supplierFilter.Value);
        if (warehouseFilter.HasValue)
            salesQuery = salesQuery.Where(x => x.WarehouseId == warehouseFilter.Value);

        var sales = await salesQuery.ToListAsync();
        var matchingOrderIds = hasDimensionFilters
            ? sales.Select(x => x.OrderId).ToHashSet()
            : periodOrders.Select(x => x.OrderId).ToHashSet();
        var selectedOrders = periodOrders.Where(x => matchingOrderIds.Contains(x.OrderId)).ToList();

        var statusIds = selectedOrders.Select(x => x.StatusId).Distinct().ToList();
        var statuses = await _db.Statuses.AsNoTracking()
            .Where(x => statusIds.Contains(x.StatusId))
            .ToDictionaryAsync(x => x.StatusId, x => x.Name);
        var clientIds = selectedOrders.Select(x => x.ClientId).Distinct().ToList();
        var clientNames = await _db.Clients.AsNoTracking()
            .Where(x => clientIds.Contains(x.ClientId))
            .ToDictionaryAsync(x => x.ClientId, x => x.Name);

        var completedOrders = selectedOrders.Count(x => statuses.GetValueOrDefault(x.StatusId) == "выполнен");
        var cancelledOrders = selectedOrders.Count(x => statuses.GetValueOrDefault(x.StatusId) == "отменен");
        var totalOrders = selectedOrders.Count;
        var completedStatusIds = statuses
            .Where(x => x.Value == "выполнен")
            .Select(x => x.Key)
            .ToHashSet();
        var completedSales = sales.Where(x => completedStatusIds.Contains(x.StatusId)).ToList();
        var totalRevenue = completedSales.Sum(x => x.Quantity * x.SalePrice);
        var totalItemsSold = completedSales.Sum(x => x.Quantity);

        var revenueByDay = completedSales
            .GroupBy(x => x.OrderDate.Date)
            .ToDictionary(x => x.Key, x => x.Sum(y => y.Quantity * y.SalePrice));
        var ordersByDay = selectedOrders
            .GroupBy(x => x.OrderDate.Date)
            .ToDictionary(x => x.Key, x => x.Count());
        var timeSeries = BuildTimeSeries(periodStart, periodEnd, revenueByDay, ordersByDay);

        var orderStatuses = selectedOrders
            .GroupBy(x => statuses.GetValueOrDefault(x.StatusId, "Не указан"))
            .Select(x => new { label = x.Key, value = x.Count() })
            .OrderByDescending(x => x.value)
            .ToList();

        var clientOrders = selectedOrders
            .GroupBy(x => clientNames.GetValueOrDefault(x.ClientId, "Не указан"))
            .Select(x => new { label = x.Key, value = x.Count() })
            .OrderByDescending(x => x.value)
            .Take(5)
            .ToList();

        var topProducts = completedSales
            .GroupBy(x => x.Name)
            .Select(x => new { label = x.Key, value = x.Sum(y => y.Quantity), revenue = x.Sum(y => y.Quantity * y.SalePrice) })
            .OrderByDescending(x => x.value)
            .Take(5)
            .ToList();

        var revenueByProductType = completedSales
            .GroupBy(x => x.ProductType)
            .Select(x => new { label = x.Key, value = x.Sum(y => y.Quantity * y.SalePrice) })
            .OrderByDescending(x => x.value)
            .ToList();

        var revenueBySupplier = completedSales
            .GroupBy(x => x.SupplierName)
            .Select(x => new { label = x.Key, value = x.Sum(y => y.Quantity * y.SalePrice) })
            .OrderByDescending(x => x.value)
            .Take(10)
            .ToList();

        var soldByProductType = completedSales
            .GroupBy(x => x.ProductType)
            .Select(x => new { label = x.Key, value = x.Sum(y => y.Quantity) })
            .OrderByDescending(x => x.value)
            .ToList();

        var deliveryQuery =
            from delivery in _db.Deliveries.AsNoTracking()
            join supplier in _db.Suppliers.AsNoTracking() on delivery.SupplierId equals (int?)supplier.SupplierId into supplierJoin
            from deliverySupplier in supplierJoin.DefaultIfEmpty()
            where delivery.DeliveryDate >= periodStart && delivery.DeliveryDate < endExclusive
            select new
            {
                delivery.DeliveryId,
                delivery.DeliveryDate,
                delivery.SupplierId,
                delivery.WarehouseId,
                SupplierName = deliverySupplier == null ? "Без поставщика" : deliverySupplier.Name
            };

        if (supplierFilter.HasValue)
            deliveryQuery = deliveryQuery.Where(x => x.SupplierId == supplierFilter.Value);
        if (warehouseFilter.HasValue)
            deliveryQuery = deliveryQuery.Where(x => x.WarehouseId == warehouseFilter.Value);

        var periodDeliveries = await deliveryQuery.ToListAsync();
        if (productTypeFilter is not null)
        {
            var deliveryIds = periodDeliveries.Select(x => x.DeliveryId).ToList();
            var matchingDeliveryIds = await _db.DeliveryItems.AsNoTracking()
                .Where(x => deliveryIds.Contains(x.DeliveryId))
                .Join(_db.Products.AsNoTracking(), x => x.ProductId, x => x.ProductId, (item, product) => new { item.DeliveryId, product.ProductType })
                .Where(x => x.ProductType == productTypeFilter)
                .Select(x => x.DeliveryId)
                .Distinct()
                .ToListAsync();
            var matchingDeliveryIdSet = matchingDeliveryIds.ToHashSet();
            periodDeliveries = periodDeliveries.Where(x => matchingDeliveryIdSet.Contains(x.DeliveryId)).ToList();
        }

        var selectedDeliveryIds = periodDeliveries.Select(x => x.DeliveryId).ToList();
        var deliveredItems = selectedDeliveryIds.Count == 0
            ? 0
            : await _db.DeliveryItems.AsNoTracking()
                .Where(x => selectedDeliveryIds.Contains(x.DeliveryId))
                .Join(_db.Products.AsNoTracking(), x => x.ProductId, x => x.ProductId, (item, product) => new { item.Quantity, product.ProductType })
                .Where(x => productTypeFilter == null || x.ProductType == productTypeFilter)
                .SumAsync(x => (int?)x.Quantity) ?? 0;

        var supplierDeliveries = periodDeliveries
            .GroupBy(x => x.SupplierName)
            .Select(x => new { label = x.Key, value = x.Count() })
            .OrderByDescending(x => x.value)
            .Take(10)
            .ToList();

        var recentOrders = await _db.Orders.AsNoTracking()
            .OrderByDescending(x => x.OrderDate)
            .Take(5)
            .Select(x => "Заказ №" + x.OrderId + " (" + x.OrderDate.ToString("dd.MM.yyyy") + ")")
            .ToListAsync();

        var model = new DashboardViewModel
        {
            ProductsCount = await _db.Products.CountAsync(),
            OrdersCount = await _db.Orders.CountAsync(),
            ClientsCount = await _db.Clients.CountAsync(),
            SuppliersCount = await _db.Suppliers.CountAsync(),
            RecentOrders = recentOrders,
            DateFrom = periodStart,
            DateTo = periodEnd,
            ProductTypeFilter = productTypeFilter,
            SupplierFilter = supplierFilter,
            WarehouseFilter = warehouseFilter,
            ProductTypes = productTypes,
            Suppliers = suppliers,
            Warehouses = warehouses,
            TotalRevenue = totalRevenue,
            TotalOrdersInPeriod = totalOrders,
            TotalItemsSold = totalItemsSold,
            AvgOrderValue = completedOrders > 0 ? totalRevenue / completedOrders : 0,
            CompletedOrders = completedOrders,
            CancelledOrders = cancelledOrders,
            CompletionRate = totalOrders > 0 ? Math.Round((double)completedOrders / totalOrders * 100, 1) : 0,
            DeliveriesCount = periodDeliveries.Count,
            DeliveredItems = deliveredItems
        };

        ViewBag.Today = today.ToString("yyyy-MM-dd");
        ViewBag.RevenueByDay = JsonSerializer.Serialize(timeSeries.Revenue);
        ViewBag.OrdersByDay = JsonSerializer.Serialize(timeSeries.Orders);
        ViewBag.RevenueByProductType = JsonSerializer.Serialize(revenueByProductType);
        ViewBag.RevenueBySupplier = JsonSerializer.Serialize(revenueBySupplier);
        ViewBag.ProductTypes = JsonSerializer.Serialize(soldByProductType);
        ViewBag.OrderStatuses = JsonSerializer.Serialize(orderStatuses);
        ViewBag.TopProducts = JsonSerializer.Serialize(topProducts);
        ViewBag.ClientOrders = JsonSerializer.Serialize(clientOrders);
        ViewBag.SupplierDeliveries = JsonSerializer.Serialize(supplierDeliveries);

        return View(model);
    }

    private static (List<object> Revenue, List<object> Orders) BuildTimeSeries(
        DateTime from,
        DateTime to,
        IReadOnlyDictionary<DateTime, decimal> revenueByDay,
        IReadOnlyDictionary<DateTime, int> ordersByDay)
    {
        var days = (to - from).Days + 1;
        if (days <= 62)
        {
            var revenue = new List<object>(days);
            var orders = new List<object>(days);
            for (var date = from; date <= to; date = date.AddDays(1))
            {
                var label = date.ToString("dd.MM");
                revenue.Add(new { label, value = revenueByDay.GetValueOrDefault(date) });
                orders.Add(new { label, value = ordersByDay.GetValueOrDefault(date) });
            }
            return (revenue, orders);
        }

        if (days <= 366)
        {
            var revenueByWeek = new Dictionary<DateTime, decimal>();
            foreach (var entry in revenueByDay)
            {
                var week = from.AddDays((entry.Key - from).Days / 7 * 7);
                revenueByWeek[week] = revenueByWeek.GetValueOrDefault(week) + entry.Value;
            }

            var ordersByWeek = new Dictionary<DateTime, int>();
            foreach (var entry in ordersByDay)
            {
                var week = from.AddDays((entry.Key - from).Days / 7 * 7);
                ordersByWeek[week] = ordersByWeek.GetValueOrDefault(week) + entry.Value;
            }

            var revenue = new List<object>();
            var orders = new List<object>();
            for (var week = from; week <= to; week = week.AddDays(7))
            {
                var label = week.ToString("dd.MM");
                revenue.Add(new { label, value = revenueByWeek.GetValueOrDefault(week) });
                orders.Add(new { label, value = ordersByWeek.GetValueOrDefault(week) });
            }
            return (revenue, orders);
        }

        var revenueByMonth = revenueByDay
            .GroupBy(x => new DateTime(x.Key.Year, x.Key.Month, 1))
            .ToDictionary(x => x.Key, x => x.Sum(y => y.Value));
        var ordersByMonth = ordersByDay
            .GroupBy(x => new DateTime(x.Key.Year, x.Key.Month, 1))
            .ToDictionary(x => x.Key, x => x.Sum(y => y.Value));
        var monthlyRevenue = new List<object>();
        var monthlyOrders = new List<object>();
        for (var month = new DateTime(from.Year, from.Month, 1); month <= to; month = month.AddMonths(1))
        {
            var label = month.ToString("MMM yyyy", CultureInfo.GetCultureInfo("ru-RU"));
            monthlyRevenue.Add(new { label, value = revenueByMonth.GetValueOrDefault(month) });
            monthlyOrders.Add(new { label, value = ordersByMonth.GetValueOrDefault(month) });
        }
        return (monthlyRevenue, monthlyOrders);
    }

    public IActionResult Privacy() => View();
    public IActionResult Error() => View();
}
