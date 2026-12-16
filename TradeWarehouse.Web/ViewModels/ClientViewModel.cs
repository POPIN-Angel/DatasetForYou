using System.ComponentModel.DataAnnotations;

namespace TradeWarehouse.Web.ViewModels;

public class ClientViewModel
{
    public int ClientId { get; set; }

    [Required(ErrorMessage = "Введите имя клиента")]
    [MaxLength(100)]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Введите телефон")]
    [MaxLength(12)]
    [RegularExpression(@"^\+7\d{10}$", ErrorMessage = "Телефон в формате +7XXXXXXXXXX")]
    public string Phone { get; set; } = "";

    [MaxLength(255)]
    [EmailAddress(ErrorMessage = "Некорректный email")]
    public string? Email { get; set; }
}
