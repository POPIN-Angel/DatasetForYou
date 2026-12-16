using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TradeWarehouse.Web.Data;
using TradeWarehouse.Web.Models;
using TradeWarehouse.Web.ViewModels;

namespace TradeWarehouse.Web.Controllers;

[Authorize]
public class SuppliersController : Controller
{
    private readonly AppDbContext _db;
    public SuppliersController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        const int pageSize = 20;
        var query = _db.Suppliers.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.Name.Contains(search) || (x.Phone != null && x.Phone.Contains(search)) || (x.Email != null && x.Email.Contains(search)));
        var totalCount = await query.CountAsync();
        page = Math.Max(1, page);
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        if (totalPages > 0) page = Math.Min(page, totalPages);
        ViewBag.Search = search;
        ViewData["RouteValues"] = new Dictionary<string, string?> { ["search"] = search };
        ViewData["Page"] = page;
        ViewData["TotalPages"] = totalPages;
        return View(new PagedResult<Supplier>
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
        return View(new SupplierViewModel());
    }

    [Authorize(Roles = "администратор")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SupplierViewModel model)
    {
        if (await _db.Suppliers.AnyAsync(x => x.Email == model.Email && !string.IsNullOrWhiteSpace(model.Email)))
            ModelState.AddModelError(nameof(model.Email), "Поставщик с таким email уже существует.");

        if (!ModelState.IsValid)
            return View(model);

        _db.Suppliers.Add(new Supplier
        {
            Name = model.Name,
            Phone = model.Phone,
            Email = model.Email
        });
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "администратор")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var s = await _db.Suppliers.FindAsync(id);
        if (s == null) return NotFound();
        return View(new SupplierViewModel
        {
            SupplierId = s.SupplierId,
            Name = s.Name,
            Phone = s.Phone,
            Email = s.Email
        });
    }

    [Authorize(Roles = "администратор")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(SupplierViewModel model)
    {
        if (await _db.Suppliers.AnyAsync(x => x.Email == model.Email && x.SupplierId != model.SupplierId && !string.IsNullOrWhiteSpace(model.Email)))
            ModelState.AddModelError(nameof(model.Email), "Поставщик с таким email уже существует.");

        if (!ModelState.IsValid)
            return View(model);

        var s = await _db.Suppliers.FindAsync(model.SupplierId);
        if (s == null) return NotFound();
        s.Name = model.Name;
        s.Phone = model.Phone;
        s.Email = model.Email;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "администратор")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var s = await _db.Suppliers.FindAsync(id);
        if (s != null)
        {
            _db.Suppliers.Remove(s);
            try { await _db.SaveChangesAsync(); }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Нельзя удалить поставщика, который используется в товарах или поставках.";
            }
        }
        return RedirectToAction(nameof(Index));
    }
}
