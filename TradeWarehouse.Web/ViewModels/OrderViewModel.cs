using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace TradeWarehouse.Web.ViewModels;

public class OrderViewModel
{
    public int OrderId { get; set; }

    [Required(ErrorMessage = "Выберите клиента")]
    public int ClientId { get; set; }

    [Required(ErrorMessage = "Выберите сотрудника")]
    public int EmployeeId { get; set; }

    [Required(ErrorMessage = "Выберите статус")]
    public int StatusId { get; set; }

    [Required(ErrorMessage = "Введите дату заказа")]
    [DataType(DataType.Date)]
    public DateTime OrderDate { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Введите город")]
    [MaxLength(100)]
    public string City { get; set; } = "";

    [Required(ErrorMessage = "Введите улицу")]
    [MaxLength(100)]
    public string Street { get; set; } = "";

    [Range(1, int.MaxValue, ErrorMessage = "Номер дома должен быть больше 0")]
    public int HouseNumber { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Номер корпуса должен быть больше 0")]
    public int? Building { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Номер квартиры/офиса должен быть больше 0")]
    public int? Apartment { get; set; }

    public List<SelectListItem> Clients { get; set; } = new();
    public List<SelectListItem> Employees { get; set; } = new();
    public List<SelectListItem> Statuses { get; set; } = new();
}
