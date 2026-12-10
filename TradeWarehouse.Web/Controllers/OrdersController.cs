using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TradeWarehouse.Web.Data;

namespace TradeWarehouse.Web.Controllers;

[Authorize]
public class OrdersController : Controller
{
    private readonly AppDbContext _db;
    public OrdersController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? search)
    {
        var query = _db.Orders.AsNoTracking()
            .Include(x => x.Client).Include(x => x.Employee).Include(x => x.Status);
        if (int.TryParse(search, out var number)) query = query.Where(x => x.OrderId == number);
        else if (!string.IsNullOrWhiteSpace(search)) query = query.Where(x => x.Client != null && x.Client.Name.Contains(search));
        ViewBag.Search = search;
        return View(await query.OrderByDescending(x => x.OrderDate).Take(1000).ToListAsync());
    }
}
