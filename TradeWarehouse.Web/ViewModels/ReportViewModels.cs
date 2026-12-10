namespace TradeWarehouse.Web.ViewModels;

public class OrderReportRow
{
    public int OrderId { get; set; }
    public DateTime Date { get; set; }
    public string Client { get; set; } = "";
    public string Employee { get; set; } = "";
    public string Status { get; set; } = "";
    public int ItemsCount { get; set; }
}

public class DeliveryReportRow
{
    public int DeliveryId { get; set; }
    public DateTime Date { get; set; }
    public string Supplier { get; set; } = "";
    public string Warehouse { get; set; } = "";
    public string Employee { get; set; } = "";
    public int ItemsCount { get; set; }
}
