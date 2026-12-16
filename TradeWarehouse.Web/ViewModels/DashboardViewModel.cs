using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace TradeWarehouse.Web.ViewModels;

public class DashboardViewModel
{
    public int ProductsCount { get; set; }
    public int OrdersCount { get; set; }
    public int ClientsCount { get; set; }
    public int SuppliersCount { get; set; }

    public List<string> RecentOrders { get; set; } = new();
    public List<string> PopularProducts { get; set; } = new();

    [DataType(DataType.Date)]
    public DateTime? DateFrom { get; set; }

    [DataType(DataType.Date)]
    public DateTime? DateTo { get; set; }

    public string? ProductTypeFilter { get; set; }
    public int? SupplierFilter { get; set; }
    public int? WarehouseFilter { get; set; }

    public List<SelectListItem> ProductTypes { get; set; } = new();
    public List<SelectListItem> Suppliers { get; set; } = new();
    public List<SelectListItem> Warehouses { get; set; } = new();

    public decimal TotalRevenue { get; set; }
    public int TotalOrdersInPeriod { get; set; }
    public int TotalItemsSold { get; set; }
    public decimal AvgOrderValue { get; set; }

    public int CompletedOrders { get; set; }
    public int CancelledOrders { get; set; }
    public double CompletionRate { get; set; }
    public int DeliveriesCount { get; set; }
    public int DeliveredItems { get; set; }

    public decimal RevenueByProductType { get; set; }
    public int TopProductsCount { get; set; }
    public decimal RevenueBySupplier { get; set; }
}
