
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace TradeWarehouse.Web.ViewModels;

public class ProductCreateViewModel
{
    public int ProductId { get; set; }
    [Required(ErrorMessage = "Введите название товара")]
    [MaxLength(150)]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Введите артикул")]
    [MaxLength(50)]
    public string Article { get; set; } = "";

    [Required(ErrorMessage = "Выберите тип товара")]
    public string ProductType { get; set; } = "";

    [Range(0, 9999999999, ErrorMessage = "Цена не может быть отрицательной")]
    public decimal SalePrice { get; set; }

    public int? SupplierId { get; set; }

    public List<SelectListItem> Suppliers { get; set; } = new();
}

