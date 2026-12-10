
namespace TradeWarehouse.Web.ViewModels;

public class DashboardViewModel
{
    public int ProductsCount { get; set; }
    public int OrdersCount { get; set; }
    public int ClientsCount { get; set; }
    public int SuppliersCount { get; set; }

    public List<string> RecentOrders { get; set; } = new();
    public List<string> PopularProducts { get; set; } = new();
}
