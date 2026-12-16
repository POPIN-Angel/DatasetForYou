using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TradeWarehouse.Web.Data;
using TradeWarehouse.Web.Models;
using TradeWarehouse.Web.ViewModels;

namespace TradeWarehouse.Web.Controllers;

[Authorize]
public class DeliveriesController : Controller
{
    private readonly AppDbContext _db;
    public DeliveriesController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? search, int? supplierId, int? warehouseId, int page = 1)
    {
        const int pageSize = 20;
        var query = _db.Deliveries.AsNoTracking()
            .Include(x => x.Employee).Include(x => x.Warehouse).Include(x => x.Supplier)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.Supplier != null && x.Supplier.Name.Contains(search));
        if (supplierId.HasValue)
            query = query.Where(x => x.SupplierId == supplierId);
        if (warehouseId.HasValue)
            query = query.Where(x => x.WarehouseId == warehouseId);

        ViewBag.Search = search;
        ViewBag.SupplierId = supplierId;
        ViewBag.WarehouseId = warehouseId;
        ViewBag.Suppliers = await _db.Suppliers.OrderBy(x => x.Name)
            .Select(x => new { x.SupplierId, x.Name }).ToListAsync();
        ViewBag.Warehouses = await _db.Warehouses.OrderBy(x => x.Name)
            .Select(x => new { x.WarehouseId, x.Name }).ToListAsync();

        var totalCount = await query.CountAsync();
        page = Math.Max(1, page);
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        if (totalPages > 0) page = Math.Min(page, totalPages);
        ViewData["RouteValues"] = new Dictionary<string, string?>
        {
            ["search"] = search,
            ["supplierId"] = supplierId?.ToString(),
            ["warehouseId"] = warehouseId?.ToString()
        };
        ViewData["Page"] = page;
        ViewData["TotalPages"] = totalPages;
        return View(new PagedResult<Delivery>
        {
            Items = await query.OrderByDescending(x => x.DeliveryDate).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        });
    }

    [Authorize(Roles = "администратор")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new DeliveryViewModel();
        await FillDropdowns(model);
        return View(model);
    }

    [Authorize(Roles = "администратор")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DeliveryViewModel model)
    {
        if (model.DeliveryDate.Date > DateTime.Today)
            ModelState.AddModelError(nameof(model.DeliveryDate), "Дата поставки не может быть в будущем.");

        if (!ModelState.IsValid)
        {
            await FillDropdowns(model);
            return View(model);
        }

        _db.Deliveries.Add(new Delivery
        {
            EmployeeId = model.EmployeeId,
            WarehouseId = model.WarehouseId,
            SupplierId = model.SupplierId,
            DeliveryDate = model.DeliveryDate
        });
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "администратор")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var d = await _db.Deliveries.FindAsync(id);
        if (d == null) return NotFound();
        var model = new DeliveryViewModel
        {
            DeliveryId = d.DeliveryId,
            EmployeeId = d.EmployeeId,
            WarehouseId = d.WarehouseId,
            SupplierId = d.SupplierId,
            DeliveryDate = d.DeliveryDate
        };
        await FillDropdowns(model);
        return View(model);
    }

    [Authorize(Roles = "администратор")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(DeliveryViewModel model)
    {
        if (model.DeliveryDate.Date > DateTime.Today)
            ModelState.AddModelError(nameof(model.DeliveryDate), "Дата поставки не может быть в будущем.");

        if (!ModelState.IsValid)
        {
            await FillDropdowns(model);
            return View(model);
        }

        var d = await _db.Deliveries.FindAsync(model.DeliveryId);
        if (d == null) return NotFound();
        d.EmployeeId = model.EmployeeId;
        d.WarehouseId = model.WarehouseId;
        d.SupplierId = model.SupplierId;
        d.DeliveryDate = model.DeliveryDate;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "администратор")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var d = await _db.Deliveries.FindAsync(id);
        if (d != null)
        {
            _db.Deliveries.Remove(d);
            try { await _db.SaveChangesAsync(); }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Нельзя удалить поставку, у которой есть состав.";
            }
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task FillDropdowns(DeliveryViewModel model)
    {
        model.Employees = await _db.Employees.OrderBy(x => x.LastName)
            .Select(x => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = x.EmployeeId.ToString(),
                Text = x.LastName + " " + x.FirstName
            }).ToListAsync();
        model.Warehouses = await _db.Warehouses.OrderBy(x => x.Name)
            .Select(x => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = x.WarehouseId.ToString(),
                Text = x.Name
            }).ToListAsync();
        model.Suppliers = await _db.Suppliers.OrderBy(x => x.Name)
            .Select(x => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = x.SupplierId.ToString(),
                Text = x.Name
            }).ToListAsync();
        model.Suppliers.Insert(0, new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Value = "", Text = "Не выбран" });
    }
}
