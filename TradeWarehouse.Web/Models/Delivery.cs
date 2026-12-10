using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TradeWarehouse.Web.Models;

[Table("delivery")]
public class Delivery
{
    [Key]
    [Column("delivery_id")]
    public int DeliveryId { get; set; }

    [Column("employee_id")]
    public int EmployeeId { get; set; }

    [Column("warehouse_id")]
    public int WarehouseId { get; set; }

    [Column("supplier_id")]
    public int? SupplierId { get; set; }

    [Column("delivery_date")]
    public DateTime DeliveryDate { get; set; }

    public Employee? Employee { get; set; }
    public Warehouse? Warehouse { get; set; }
    public Supplier? Supplier { get; set; }
}