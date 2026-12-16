using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TradeWarehouse.Web.Data;
using TradeWarehouse.Web.Models;
using TradeWarehouse.Web.ViewModels;

namespace TradeWarehouse.Web.Controllers;

[Authorize]
public class OrdersController : Controller
{
    private readonly AppDbContext _db;
    public OrdersController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? search, int? statusId, int? clientId, int page = 1)
    {
        const int pageSize = 20;
        var query = _db.Orders.AsNoTracking()
            .Include(x => x.Client).Include(x => x.Employee).Include(x => x.Status)
            .AsQueryable();

        if (int.TryParse(search, out var number))
            query = query.Where(x => x.OrderId == number);
        else if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.Client != null && x.Client.Name.Contains(search));
        if (statusId.HasValue)
            query = query.Where(x => x.StatusId == statusId);
        if (clientId.HasValue)
            query = query.Where(x => x.ClientId == clientId);

        ViewBag.Search = search;
        ViewBag.StatusId = statusId;
        ViewBag.ClientId = clientId;
        ViewBag.Statuses = await _db.Statuses.OrderBy(x => x.Name)
            .Select(x => new { x.StatusId, x.Name }).ToListAsync();
        ViewBag.Clients = await _db.Clients.OrderBy(x => x.Name)
            .Select(x => new { x.ClientId, x.Name }).ToListAsync();

        var totalCount = await query.CountAsync();
        page = Math.Max(1, page);
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        if (totalPages > 0) page = Math.Min(page, totalPages);
        ViewData["RouteValues"] = new Dictionary<string, string?>
        {
            ["search"] = search,
            ["statusId"] = statusId?.ToString(),
            ["clientId"] = clientId?.ToString()
        };
        ViewData["Page"] = page;
        ViewData["TotalPages"] = totalPages;
        return View(new PagedResult<Order>
        {
            Items = await query.OrderByDescending(x => x.OrderDate).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        });
    }

    [Authorize(Roles = "администратор")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new OrderViewModel();
        await FillDropdowns(model);
        return View(model);
    }

    [Authorize(Roles = "администратор")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OrderViewModel model)
    {
        if (model.OrderDate.Date > DateTime.Today)
            ModelState.AddModelError(nameof(model.OrderDate), "Дата заказа не может быть в будущем.");

        if (!ModelState.IsValid)
        {
            await FillDropdowns(model);
            return View(model);
        }

        _db.Orders.Add(new Order
        {
            ClientId = model.ClientId,
            EmployeeId = model.EmployeeId,
            StatusId = model.StatusId,
            OrderDate = model.OrderDate,
            City = model.City,
            Street = model.Street,
            HouseNumber = model.HouseNumber,
            Building = model.Building,
            Apartment = model.Apartment
        });
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "администратор")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var o = await _db.Orders.FindAsync(id);
        if (o == null) return NotFound();
        var model = new OrderViewModel
        {
            OrderId = o.OrderId,
            ClientId = o.ClientId,
            EmployeeId = o.EmployeeId,
            StatusId = o.StatusId,
            OrderDate = o.OrderDate,
            City = o.City,
            Street = o.Street,
            HouseNumber = o.HouseNumber,
            Building = o.Building,
            Apartment = o.Apartment
        };
        await FillDropdowns(model);
        return View(model);
    }

    [Authorize(Roles = "администратор")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(OrderViewModel model)
    {
        if (model.OrderDate.Date > DateTime.Today)
            ModelState.AddModelError(nameof(model.OrderDate), "Дата заказа не может быть в будущем.");

        if (!ModelState.IsValid)
        {
            await FillDropdowns(model);
            return View(model);
        }

        var o = await _db.Orders.FindAsync(model.OrderId);
        if (o == null) return NotFound();
        o.ClientId = model.ClientId;
        o.EmployeeId = model.EmployeeId;
        o.StatusId = model.StatusId;
        o.OrderDate = model.OrderDate;
        o.City = model.City;
        o.Street = model.Street;
        o.HouseNumber = model.HouseNumber;
        o.Building = model.Building;
        o.Apartment = model.Apartment;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "администратор")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var o = await _db.Orders.FindAsync(id);
        if (o != null)
        {
            _db.Orders.Remove(o);
            try { await _db.SaveChangesAsync(); }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Нельзя удалить заказ, у которого есть состав.";
            }
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task FillDropdowns(OrderViewModel model)
    {
        model.Clients = await _db.Clients.OrderBy(x => x.Name)
            .Select(x => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = x.ClientId.ToString(),
                Text = x.Name
            }).ToListAsync();
        model.Employees = await _db.Employees.OrderBy(x => x.LastName)
            .Select(x => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = x.EmployeeId.ToString(),
                Text = x.LastName + " " + x.FirstName
            }).ToListAsync();
        model.Statuses = await _db.Statuses.OrderBy(x => x.Name)
            .Select(x => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = x.StatusId.ToString(),
                Text = x.Name
            }).ToListAsync();
    }
}
