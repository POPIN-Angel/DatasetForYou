using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TradeWarehouse.Web.Data;

namespace TradeWarehouse.Web.Controllers;

[Authorize]
public class DeliveriesController : Controller
{
    private readonly AppDbContext _db;
    public DeliveriesController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var rows = await _db.Deliveries.AsNoTracking()
            .Include(x => x.Employee).Include(x => x.Warehouse).Include(x => x.Supplier)
            .OrderByDescending(x => x.DeliveryDate).Take(1000).ToListAsync();
        return View(rows);
    }
}
