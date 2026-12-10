using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TradeWarehouse.Web.Models;

[Table("product")]
public class Product
{
    [Key]
    [Column("product_id")]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(150)]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    [Column("article")]
    public string Article { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    [Column("product_type")]
    public string ProductType { get; set; } = string.Empty;

    [Column("supplier_id")]
    public int? SupplierId { get; set; }

    [Column("sale_price", TypeName = "numeric(12,2)")]
    [Range(0, double.MaxValue)]
    public decimal SalePrice { get; set; }

    public Supplier? Supplier { get; set; }
}
