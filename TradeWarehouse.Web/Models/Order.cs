using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TradeWarehouse.Web.Models;

[Table("orders")]
public class Order
{
    [Key]
    [Column("order_id")]
    public int OrderId { get; set; }

    [Column("client_id")]
    public int ClientId { get; set; }

    [Column("employee_id")]
    public int EmployeeId { get; set; }

    [Column("status_id")]
    public int StatusId { get; set; }

    [Column("order_date")]
    public DateTime OrderDate { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("city")]
    public string City { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    [Column("street")]
    public string Street { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    [Column("house_number")]
    public int HouseNumber { get; set; }

    [Column("building")]
    [Range(1, int.MaxValue)]
    public int? Building { get; set; }

    [Column("apartment")]
    [Range(1, int.MaxValue)]
    public int? Apartment { get; set; }

    public Client? Client { get; set; }
    public Employee? Employee { get; set; }
    public Status? Status { get; set; }
}