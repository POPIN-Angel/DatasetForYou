using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TradeWarehouse.Web.Data;

namespace TradeWarehouse.Web.Controllers;

[Authorize]
public class WarehousesController : Controller
{
    private readonly AppDbContext _db;
    public WarehousesController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? search)
    {
        var query = _db.Warehouses.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.Name.Contains(search) || x.City.Contains(search));
        ViewBag.Search = search;
        return View(await query.OrderBy(x => x.Name).ToListAsync());
    }
}
