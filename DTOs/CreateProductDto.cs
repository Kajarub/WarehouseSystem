namespace WarehouseSystem.DTOs;

// Dane odbierane OD klienta przy dodawaniu produktu (bez Id, Location i SupplierId)
public class CreateProductDto
{
    public string Name { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
