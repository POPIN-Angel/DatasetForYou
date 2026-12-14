using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TradeWarehouse.Web.Data;
using TradeWarehouse.Web.Models;
using TradeWarehouse.Web.ViewModels;

namespace TradeWarehouse.Web.Controllers;

[Authorize]
public class ClientsController : Controller
{
    private readonly AppDbContext _db;
    public ClientsController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? search)
    {
        var query = _db.Clients.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.Name.Contains(search) || (x.Phone != null && x.Phone.Contains(search)) || (x.Email != null && x.Email.Contains(search)));
        ViewBag.Search = search;
        return View(await query.OrderBy(x => x.Name).ToListAsync());
    }

    [Authorize(Roles = "администратор")]
    [HttpGet]
    public IActionResult Create()
    {
        return View(new ClientViewModel());
    }

    [Authorize(Roles = "администратор")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ClientViewModel model)
    {
        if (await _db.Clients.AnyAsync(x => x.Email == model.Email && !string.IsNullOrWhiteSpace(model.Email)))
            ModelState.AddModelError(nameof(model.Email), "Клиент с таким email уже существует.");

        if (!ModelState.IsValid)
            return View(model);

        _db.Clients.Add(new Client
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
        var c = await _db.Clients.FindAsync(id);
        if (c == null) return NotFound();
        return View(new ClientViewModel
        {
            ClientId = c.ClientId,
            Name = c.Name,
            Phone = c.Phone,
            Email = c.Email
        });
    }

    [Authorize(Roles = "администратор")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ClientViewModel model)
    {
        if (await _db.Clients.AnyAsync(x => x.Email == model.Email && x.ClientId != model.ClientId && !string.IsNullOrWhiteSpace(model.Email)))
            ModelState.AddModelError(nameof(model.Email), "Клиент с таким email уже существует.");

        if (!ModelState.IsValid)
            return View(model);

        var c = await _db.Clients.FindAsync(model.ClientId);
        if (c == null) return NotFound();
        c.Name = model.Name;
        c.Phone = model.Phone;
        c.Email = model.Email;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "администратор")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var c = await _db.Clients.FindAsync(id);
        if (c != null)
        {
            _db.Clients.Remove(c);
            try { await _db.SaveChangesAsync(); }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Нельзя удалить клиента, у которого есть заказы.";
            }
        }
        return RedirectToAction(nameof(Index));
    }
}
