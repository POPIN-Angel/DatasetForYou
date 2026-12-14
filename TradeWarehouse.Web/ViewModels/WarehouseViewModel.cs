using System.ComponentModel.DataAnnotations;

namespace TradeWarehouse.Web.ViewModels;

public class WarehouseViewModel
{
    public int WarehouseId { get; set; }

    [Required(ErrorMessage = "Введите название склада")]
    [MaxLength(100)]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Введите город")]
    [MaxLength(100)]
    public string City { get; set; } = "";

    [Required(ErrorMessage = "Введите улицу")]
    [MaxLength(100)]
    public string Street { get; set; } = "";

    [Range(1, int.MaxValue, ErrorMessage = "Номер дома должен быть больше 0")]
    public int HouseNumber { get; set; }
}
