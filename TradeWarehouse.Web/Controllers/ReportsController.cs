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

    // Отчёт использует orders, client, employee, status и order_item.
    // Запрос запускается в отдельной задаче и использует отдельный экземпляр DbContext.
    public async Task<IActionResult> Orders()
    {
        var rows = await Task.Run(async () =>
        {
            await using var db = await _factory.CreateDbContextAsync();
            return await db.Orders
                .Join(db.Clients, o => o.ClientId, c => c.ClientId, (o, c) => new { o, c })
                .Join(db.Employees, x => x.o.EmployeeId, e => e.EmployeeId, (x, e) => new { x.o, x.c, e })
                .Join(db.Statuses, x => x.o.StatusId, s => s.StatusId, (x, s) => new { x.o, x.c, x.e, s })
                .GroupJoin(db.OrderItems, x => x.o.OrderId, i => i.OrderId,
                    (x, items) => new OrderReportRow
                    {
                        OrderId = x.o.OrderId, Date = x.o.OrderDate,
                        Client = x.c.Name, Employee = x.e.LastName + " " + x.e.FirstName,
                        Status = x.s.Name, ItemsCount = items.Sum(i => (int?)i.Quantity) ?? 0
                    })
                .OrderByDescending(x => x.Date).ToListAsync();
        });
        return View(rows);
    }

    // Отчёт использует delivery, supplier, warehouse, employee и delivery_item.
    public async Task<IActionResult> Deliveries()
    {
        var rows = await Task.Run(async () =>
        {
            await using var db = await _factory.CreateDbContextAsync();
            return await db.Deliveries
                .Join(db.Warehouses, d => d.WarehouseId, w => w.WarehouseId, (d, w) => new { d, w })
                .Join(db.Employees, x => x.d.EmployeeId, e => e.EmployeeId, (x, e) => new { x.d, x.w, e })
                .GroupJoin(db.Suppliers, x => x.d.SupplierId, s => (int?)s.SupplierId,
                    (x, suppliers) => new { x.d, x.w, x.e, SupplierName = suppliers.Select(s => s.Name).FirstOrDefault() ?? "Не указан" })
                .GroupJoin(db.DeliveryItems, x => x.d.DeliveryId, i => i.DeliveryId,
                    (x, items) => new DeliveryReportRow
                    {
                        DeliveryId = x.d.DeliveryId, Date = x.d.DeliveryDate,
                        Supplier = x.SupplierName, Warehouse = x.w.Name,
                        Employee = x.e.LastName + " " + x.e.FirstName,
                        ItemsCount = items.Sum(i => (int?)i.Quantity) ?? 0
                    })
                .OrderByDescending(x => x.Date).ToListAsync();
        });
        return View(rows);
    }
}
