using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TradeWarehouse.Web.Data;
using TradeWarehouse.Web.ViewModels;

namespace TradeWarehouse.Web.Controllers;

[Authorize]
public class ReportsController : Controller
{
    private readonly IDbContextFactory<AppDbContext> _factory;
    public ReportsController(IDbContextFactory<AppDbContext> factory) { _factory = factory; }

    public IActionResult Index() => View();

    public async Task<IActionResult> Orders(int page = 1, bool printAll = false)
    {
        await using var db = await _factory.CreateDbContextAsync();
        var totalCount = await db.Orders.CountAsync();
        var pageSize = printAll ? Math.Max(totalCount, 1) : 20;
        page = printAll ? 1 : Math.Max(1, page);
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        if (totalPages > 0) page = Math.Min(page, totalPages);

        var items = await db.Orders.AsNoTracking()
            .Join(db.Clients, o => o.ClientId, c => c.ClientId, (o, c) => new { o, c })
            .Join(db.Employees, x => x.o.EmployeeId, e => e.EmployeeId, (x, e) => new { x.o, x.c, e })
            .Join(db.Statuses, x => x.o.StatusId, s => s.StatusId, (x, s) => new { x.o, x.c, x.e, s })
            .GroupJoin(db.OrderItems, x => x.o.OrderId, i => i.OrderId,
                (x, orderItems) => new OrderReportRow
                {
                    OrderId = x.o.OrderId,
                    Date = x.o.OrderDate,
                    Client = x.c.Name,
                    Employee = x.e.LastName + " " + x.e.FirstName,
                    Status = x.s.Name,
                    ItemsCount = orderItems.Sum(i => (int?)i.Quantity) ?? 0
                })
            .OrderByDescending(x => x.Date)
            .ThenByDescending(x => x.OrderId)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        ViewData["Page"] = page;
        ViewData["TotalPages"] = totalPages;
        ViewData["RouteValues"] = new Dictionary<string, string?>();
        ViewData["PrintAll"] = printAll;
        return View(new PagedResult<OrderReportRow>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        });
    }

    public async Task<IActionResult> Deliveries(int page = 1, bool printAll = false)
    {
        await using var db = await _factory.CreateDbContextAsync();
        var totalCount = await db.Deliveries.CountAsync();
        var pageSize = printAll ? Math.Max(totalCount, 1) : 20;
        page = printAll ? 1 : Math.Max(1, page);
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        if (totalPages > 0) page = Math.Min(page, totalPages);

        var deliveries = await db.Deliveries.AsNoTracking()
            .Include(x => x.Warehouse)
            .Include(x => x.Employee)
            .Include(x => x.Supplier)
            .OrderByDescending(x => x.DeliveryDate)
            .ThenByDescending(x => x.DeliveryId)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var deliveryIds = deliveries.Select(x => x.DeliveryId).ToList();
        var itemCounts = deliveryIds.Count == 0
            ? new Dictionary<int, int>()
            : await db.DeliveryItems.AsNoTracking()
                .Where(x => deliveryIds.Contains(x.DeliveryId))
                .GroupBy(x => x.DeliveryId)
                .Select(group => new
                {
                    DeliveryId = group.Key,
                    ItemsCount = group.Sum(x => x.Quantity)
                })
                .ToDictionaryAsync(x => x.DeliveryId, x => x.ItemsCount);

        var items = deliveries.Select(x => new DeliveryReportRow
        {
            DeliveryId = x.DeliveryId,
            Date = x.DeliveryDate,
            Supplier = x.Supplier?.Name ?? "Не указан",
            Warehouse = x.Warehouse?.Name ?? "",
            Employee = x.Employee == null ? "" : x.Employee.LastName + " " + x.Employee.FirstName,
            ItemsCount = itemCounts.GetValueOrDefault(x.DeliveryId)
        }).ToList();

        ViewData["Page"] = page;
        ViewData["TotalPages"] = totalPages;
        ViewData["RouteValues"] = new Dictionary<string, string?>();
        ViewData["PrintAll"] = printAll;
        return View(new PagedResult<DeliveryReportRow>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        });
    }
}
