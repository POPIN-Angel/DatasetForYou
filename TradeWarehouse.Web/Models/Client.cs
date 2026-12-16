using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TradeWarehouse.Web.Models;

[Table("client")]
public class Client
{
    [Key]
    [Column("client_id")]
    public int ClientId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(12)]
    [RegularExpression(@"^\+7\d{10}$")]
    [Column("phone")]
    public string Phone { get; set; } = string.Empty;

    [MaxLength(255)]
    [EmailAddress]
    [Column("email")]
    public string? Email { get; set; }
}