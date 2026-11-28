namespace WarehouseSystem.DTOs;

// Dane wysyłane DO klienta API
public class ProductDto
{
    public int Id { get; set; }
    public string DisplayName { get; set; } = string.Empty; // łączymy Sku + Name w jedno pole
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
