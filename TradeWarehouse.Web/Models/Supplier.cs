using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TradeWarehouse.Web.Models;

[Table("supplier")]
public class Supplier
{
    [Key]
    [Column("supplier_id")]
    public int SupplierId { get; set; }

    [Required]
    [MaxLength(150)]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(12)]
    [RegularExpression(@"^\+7\d{10}$")]
    [Column("phone")]
    public string? Phone { get; set; }

    [MaxLength(255)]
    [EmailAddress]
    [Column("email")]
    public string? Email { get; set; }
}