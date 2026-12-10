using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TradeWarehouse.Web.Models;

[Table("delivery_item")]
public class DeliveryItem
{
    [Column("delivery_id")]
    public int DeliveryId { get; set; }

    [Column("product_id")]
    public int ProductId { get; set; }

    [Range(1, int.MaxValue)]
    [Column("quantity")]
    public int Quantity { get; set; }

    public Delivery? Delivery { get; set; }
    public Product? Product { get; set; }
}