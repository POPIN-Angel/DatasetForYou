using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace TradeWarehouse.Web.ViewModels;

public class DeliveryViewModel
{
    public int DeliveryId { get; set; }

    [Required(ErrorMessage = "Выберите сотрудника")]
    public int EmployeeId { get; set; }

    [Required(ErrorMessage = "Выберите склад")]
    public int WarehouseId { get; set; }

    public int? SupplierId { get; set; }

    [Required(ErrorMessage = "Введите дату поставки")]
    [DataType(DataType.Date)]
    public DateTime DeliveryDate { get; set; } = DateTime.Today;

    public List<SelectListItem> Employees { get; set; } = new();
    public List<SelectListItem> Warehouses { get; set; } = new();
    public List<SelectListItem> Suppliers { get; set; } = new();
}
