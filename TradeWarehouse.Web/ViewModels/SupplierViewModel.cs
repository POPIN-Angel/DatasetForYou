using System.ComponentModel.DataAnnotations;

namespace TradeWarehouse.Web.ViewModels;

public class SupplierViewModel
{
    public int SupplierId { get; set; }

    [Required(ErrorMessage = "Введите название поставщика")]
    [MaxLength(150)]
    public string Name { get; set; } = "";

    [MaxLength(12)]
    [RegularExpression(@"^\+7\d{10}$", ErrorMessage = "Телефон в формате +7XXXXXXXXXX")]
    public string? Phone { get; set; }

    [MaxLength(255)]
    [EmailAddress(ErrorMessage = "Некорректный email")]
    public string? Email { get; set; }
}
