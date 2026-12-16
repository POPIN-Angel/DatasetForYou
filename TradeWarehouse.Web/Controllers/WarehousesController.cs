using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TradeWarehouse.Web.Data;
using TradeWarehouse.Web.Models;
using TradeWarehouse.Web.ViewModels;

namespace TradeWarehouse.Web.Controllers;

[Authorize]
public class WarehousesController : Controller
{
    private readonly AppDbContext _db;
    public WarehousesController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        const int pageSize = 20;
        var query = _db.Warehouses.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.Name.Contains(search) || x.City.Contains(search));
        var totalCount = await query.CountAsync();
        page = Math.Max(1, page);
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        if (totalPages > 0) page = Math.Min(page, totalPages);
        ViewBag.Search = search;
        ViewData["RouteValues"] = new Dictionary<string, string?> { ["search"] = search };
        ViewData["Page"] = page;
        ViewData["TotalPages"] = totalPages;
        return View(new PagedResult<Warehouse>
        {
            Items = await query.OrderBy(x => x.Name).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        });
    }

    [Authorize(Roles = "администратор")]
    [HttpGet]
    public IActionResult Create()
    {
        return View(new WarehouseViewModel());
    }

    [Authorize(Roles = "администратор")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(WarehouseViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        _db.Warehouses.Add(new Warehouse
        {
            Name = model.Name,
            City = model.City,
            Street = model.Street,
            HouseNumber = model.HouseNumber
        });
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "администратор")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var w = await _db.Warehouses.FindAsync(id);
        if (w == null) return NotFound();
        return View(new WarehouseViewModel
        {
            WarehouseId = w.WarehouseId,
            Name = w.Name,
            City = w.City,
            Street = w.Street,
            HouseNumber = w.HouseNumber
        });
    }

    [Authorize(Roles = "администратор")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(WarehouseViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var w = await _db.Warehouses.FindAsync(model.WarehouseId);
        if (w == null) return NotFound();
        w.Name = model.Name;
        w.City = model.City;
        w.Street = model.Street;
        w.HouseNumber = model.HouseNumber;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "администратор")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var w = await _db.Warehouses.FindAsync(id);
        if (w != null)
        {
            _db.Warehouses.Remove(w);
            try { await _db.SaveChangesAsync(); }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Нельзя удалить склад, который используется в заказах или поставках.";
            }
        }
        return RedirectToAction(nameof(Index));
    }
}
