using WarehouseSystem.DTOs;
using WarehouseSystem.Exceptions;
using WarehouseSystem.Models;

namespace WarehouseSystem.Services;

public class ProductsService : IProductsService
{
    // Lista danych przeniesiona z kontrolera – teraz zarządza nią serwis
    private static List<Product> _products = new List<Product>
    {
        new Product { Id = 1, Name = "Skaner kodów kreskowych", Sku = "ELE-001", Quantity = 15, UnitPrice = 349.99m, Location = "A-01-03", SupplierId = 1 },
        new Product { Id = 2, Name = "Karton 60x40x40", Sku = "OPK-010", Quantity = 500, UnitPrice = 4.50m, Location = "B-02-01", SupplierId = 2 },
        new Product { Id = 3, Name = "Taśma pakowa 48 mm", Sku = "OPK-020", Quantity = 120, UnitPrice = 7.20m, Location = "B-02-04", SupplierId = 2 }
    };

    public IEnumerable<ProductDto> GetAll()
    {
        return _products.Select(ToDto);
    }

    public ProductDto GetById(int id)
    {
        return ToDto(FindOrThrow(id));
    }

    public ProductDto Create(CreateProductDto dto)
    {
        // REGUŁA BIZNESOWA 1: kod magazynowy (SKU) musi być unikalny w całym magazynie
        if (_products.Any(p => p.Sku.Equals(dto.Sku, StringComparison.OrdinalIgnoreCase)))
            throw new DomainException($"Produkt o kodzie {dto.Sku} już istnieje w magazynie!");

        var newId = _products.Any() ? _products.Max(p => p.Id) + 1 : 1;

        var newProduct = new Product
        {
            Id = newId,
            Name = dto.Name,
            Sku = dto.Sku,
            Quantity = dto.Quantity,
            UnitPrice = dto.UnitPrice,
            Location = "PRZYJĘCIE",  // nowy towar trafia najpierw do strefy przyjęć
            SupplierId = 1           // testowo stały dostawca
        };

        _products.Add(newProduct);
        return ToDto(newProduct);
    }

    public void Update(int id, UpdateProductDto dto)
    {
        var product = FindOrThrow(id);

        product.Quantity = dto.Quantity;
        product.UnitPrice = dto.UnitPrice;
    }

    public void Delete(int id)
    {
        var product = FindOrThrow(id);

        // REGUŁA BIZNESOWA 2: nie można usunąć produktu, który jest jeszcze na stanie magazynu
        if (product.Quantity > 0)
            throw new DomainException($"Nie można usunąć produktu {product.Sku} – na stanie jest jeszcze {product.Quantity} szt. Najpierw wyzeruj stan magazynowy.");

        _products.Remove(product);
    }

    // Wyszukanie produktu po Id – jeśli go nie ma, rzucamy własny wyjątek (404)
    private static Product FindOrThrow(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product == null)
            throw new NotFoundException($"Produkt o Id {id} nie istnieje.");
        return product;
    }

    // Ręczne mapowanie modelu na DTO
    private static ProductDto ToDto(Product p) => new ProductDto
    {
        Id = p.Id,
        DisplayName = $"[{p.Sku}] {p.Name}",
        Quantity = p.Quantity,
        UnitPrice = p.UnitPrice
    };
}
