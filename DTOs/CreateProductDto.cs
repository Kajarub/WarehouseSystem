using System.ComponentModel.DataAnnotations;

namespace WarehouseSystem.DTOs;

// Dane odbierane OD klienta przy dodawaniu produktu (bez Id, Location i SupplierId)
public class CreateProductDto
{
    [Required(ErrorMessage = "Nazwa produktu jest wymagana.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Nazwa produktu musi mieć od 2 do 100 znaków.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kod magazynowy (SKU) jest wymagany.")]
    [StringLength(20, ErrorMessage = "Kod SKU nie może przekraczać 20 znaków.")]
    public string Sku { get; set; } = string.Empty;

    [Range(0, 100000, ErrorMessage = "Ilość musi mieścić się w przedziale od 0 do 100 000 sztuk.")]
    public int Quantity { get; set; }

    [Range(0.01, 1000000, ErrorMessage = "Cena jednostkowa musi mieścić się w przedziale od 0,01 do 1 000 000 zł.")]
    public decimal UnitPrice { get; set; }
}
