namespace WarehouseSystem.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;       // kod magazynowy produktu, np. ELE-001
    public int Quantity { get; set; }                     // liczba sztuk na stanie
    public decimal UnitPrice { get; set; }                // cena za sztukę
    public string Location { get; set; } = string.Empty;  // miejsce w magazynie, np. A-01-03 (pole wewnętrzne)
    public int SupplierId { get; set; }                   // relacja: produkt należy do dostawcy (pole wewnętrzne)
}
