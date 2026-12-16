
using TradeWarehouse.Web.Models;

namespace TradeWarehouse.Web.ViewModels;

public class ProductListViewModel
{
    public List<Product> Products { get; set; } = new();

    public string? Search { get; set; }

    public string? ProductType { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}
