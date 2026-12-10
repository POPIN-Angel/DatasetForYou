using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TradeWarehouse.Web.Models;

[Table("order_item")]
public class OrderItem
{
    [Column("order_id")]
    public int OrderId { get; set; }

    [Column("product_id")]
    public int ProductId { get; set; }

    [Column("warehouse_id")]
    public int WarehouseId { get; set; }

    [Range(1, int.MaxValue)]
    [Column("quantity")]
    public int Quantity { get; set; }

    public Order? Order { get; set; }
    public Product? Product { get; set; }
    public Warehouse? Warehouse { get; set; }
}