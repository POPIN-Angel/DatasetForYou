
using TradeWarehouse.Web.Models;

namespace TradeWarehouse.Web.ViewModels;

public class ProductListViewModel
{
    public List<Product> Products { get; set; } = new();

    public string? Search { get; set; }

    public string? ProductType { get; set; }
}
