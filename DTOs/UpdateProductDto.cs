using System.ComponentModel.DataAnnotations;

namespace WarehouseSystem.DTOs;

// Dane odbierane przy aktualizacji produktu (PUT) – zmiana stanu magazynowego i ceny
public class UpdateProductDto
{
    [Range(0, 100000, ErrorMessage = "Ilość musi mieścić się w przedziale od 0 do 100 000 sztuk.")]
    public int Quantity { get; set; }

    [Range(0.01, 1000000, ErrorMessage = "Cena jednostkowa musi mieścić się w przedziale od 0,01 do 1 000 000 zł.")]
    public decimal UnitPrice { get; set; }
}
