using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TradeWarehouse.Web.Data;
using TradeWarehouse.Web.Models;
using TradeWarehouse.Web.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace TradeWarehouse.Web.Controllers;

[Authorize]
public class ProductsController : Controller
{
    private readonly AppDbContext _db;
    public ProductsController(AppDbContext db) { _db = db; }

    public async Task<IActionResult> Index(string? search, string? productType, int page = 1)
    {
        const int pageSize = 20;
        var query = _db.Products.Include(x => x.Supplier).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.Name.Contains(search) || x.Article.Contains(search));
        if (!string.IsNullOrWhiteSpace(productType))
            query = query.Where(x => x.ProductType == productType);

        var totalCount = await query.CountAsync();
        page = Math.Max(1, page);
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        if (totalPages > 0) page = Math.Min(page, totalPages);
        ViewData["RouteValues"] = new Dictionary<string, string?>
        {
            ["search"] = search,
            ["productType"] = productType
        };
        ViewData["Page"] = page;
        ViewData["TotalPages"] = totalPages;
        return View(new ProductListViewModel
        {
            Products = await query.OrderBy(x => x.Name).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(),
            Search = search,
            ProductType = productType,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        });
    }

    [Authorize(Roles = "администратор")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new ProductCreateViewModel();
        await FillSuppliers(model);
        return View(model);
    }

    [Authorize(Roles = "администратор")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductCreateViewModel model)
    {
        ValidateProduct(model);
        if (await _db.Products.AnyAsync(x => x.Article == model.Article))
            ModelState.AddModelError(nameof(model.Article), "Такой артикул уже существует.");
        if (!ModelState.IsValid)
        {
            await FillSuppliers(model);
            return View(model);
        }

        _db.Products.Add(new Product
        {
            Name = model.Name, Article = model.Article, ProductType = model.ProductType,
            SalePrice = model.SalePrice, SupplierId = model.SupplierId
        });
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "администратор")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var p = await _db.Products.FindAsync(id);
        if (p == null) return NotFound();
        var model = new ProductCreateViewModel
        {
            ProductId = p.ProductId, Name = p.Name, Article = p.Article,
            ProductType = p.ProductType, SalePrice = p.SalePrice, SupplierId = p.SupplierId
        };
        await FillSuppliers(model);
        return View(model);
    }

    [Authorize(Roles = "администратор")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProductCreateViewModel model)
    {
        ValidateProduct(model);
        if (await _db.Products.AnyAsync(x => x.Article == model.Article && x.ProductId != model.ProductId))
            ModelState.AddModelError(nameof(model.Article), "Такой артикул уже существует.");
        if (!ModelState.IsValid)
        {
            await FillSuppliers(model);
            return View(model);
        }
        var p = await _db.Products.FindAsync(model.ProductId);
        if (p == null) return NotFound();
        p.Name = model.Name; p.Article = model.Article; p.ProductType = model.ProductType;
        p.SalePrice = model.SalePrice; p.SupplierId = model.SupplierId;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "администратор")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var p = await _db.Products.FindAsync(id);
        if (p != null)
        {
            _db.Products.Remove(p);
            try { await _db.SaveChangesAsync(); }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Нельзя удалить товар, который уже используется в заказах или поставках.";
            }
        }
        return RedirectToAction(nameof(Index));
    }

    private void ValidateProduct(ProductCreateViewModel model)
    {
        if (model.ProductType == "Внешний поставщик" && model.SupplierId == null)
            ModelState.AddModelError(nameof(model.SupplierId), "Выберите поставщика.");
        if (model.ProductType == "Собственное производство") model.SupplierId = null;
        if (model.ProductType != "Внешний поставщик" &&
            model.ProductType != "Собственное производство")
            ModelState.AddModelError(nameof(model.ProductType), "Выберите корректный тип товара.");
    }

    private async Task FillSuppliers(ProductCreateViewModel model)
    {
        model.Suppliers = await _db.Suppliers.OrderBy(x => x.Name)
            .Select(x => new SelectListItem { Value = x.SupplierId.ToString(), Text = x.Name })
            .ToListAsync();
    }
}
