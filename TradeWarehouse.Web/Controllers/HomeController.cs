using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TradeWarehouse.Web.Data;
using TradeWarehouse.Web.ViewModels;

namespace TradeWarehouse.Web.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly AppDbContext _db;
    public HomeController(AppDbContext db) { _db = db; }

    public async Task<IActionResult> Index()
    {
        var model = new DashboardViewModel
        {
            ProductsCount = await _db.Products.CountAsync(),
            OrdersCount = await _db.Orders.CountAsync(),
            ClientsCount = await _db.Clients.CountAsync(),
            SuppliersCount = await _db.Suppliers.CountAsync()
        };

        ViewBag.ProductTypes = JsonSerializer.Serialize(await _db.Products
            .GroupBy(x => x.ProductType).Select(g => new { label = g.Key, value = g.Count() }).ToListAsync());

        ViewBag.OrderStatuses = JsonSerializer.Serialize(await _db.Orders
            .Join(_db.Statuses, o => o.StatusId, s => s.StatusId,
                (o, s) => new { s.Name })
            .GroupBy(x => x.Name).Select(g => new { label = g.Key, value = g.Count() }).ToListAsync());

        ViewBag.ClientOrders = JsonSerializer.Serialize(await _db.Orders
            .Join(_db.Clients, o => o.ClientId, c => c.ClientId,
                (o, c) => new { c.Name })
            .GroupBy(x => x.Name).Select(g => new { label = g.Key, value = g.Count() })
            .OrderByDescending(x => x.value).Take(5).ToListAsync());

        ViewBag.SupplierDeliveries = JsonSerializer.Serialize(await _db.Deliveries
            .GroupJoin(_db.Suppliers, d => d.SupplierId, s => (int?)s.SupplierId,
                (d, suppliers) => new { Supplier = suppliers.Select(x => x.Name).FirstOrDefault() ?? "Без поставщика" })
            .GroupBy(x => x.Supplier).Select(g => new { label = g.Key, value = g.Count() }).ToListAsync());

        ViewBag.TopProducts = JsonSerializer.Serialize(await _db.OrderItems
            .Join(_db.Products, i => i.ProductId, p => p.ProductId,
                (i, p) => new { p.Name, i.Quantity })
            .GroupBy(x => x.Name).Select(g => new { label = g.Key, value = g.Sum(x => x.Quantity) })
            .OrderByDescending(x => x.value).Take(5).ToListAsync());

        model.RecentOrders = await _db.Orders.OrderByDescending(x => x.OrderDate)
            .Take(5).Select(x => "Заказ №" + x.OrderId).ToListAsync();

        return View(model);
    }

    public IActionResult Privacy() => View();
    public IActionResult Error() => View();
}
