using Microsoft.AspNetCore.Mvc;
using WarehouseSystem.Models;
using WarehouseSystem.DTOs;

namespace WarehouseSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    // Prosty magazyn danych w pamięci aplikacji (statyczna lista)
    private static List<Product> _products = new List<Product>
    {
        new Product { Id = 1, Name = "Skaner kodów kreskowych", Sku = "ELE-001", Quantity = 15, UnitPrice = 349.99m, Location = "A-01-03", SupplierId = 1 },
        new Product { Id = 2, Name = "Karton 60x40x40", Sku = "OPK-010", Quantity = 500, UnitPrice = 4.50m, Location = "B-02-01", SupplierId = 2 },
        new Product { Id = 3, Name = "Taśma pakowa 48 mm", Sku = "OPK-020", Quantity = 120, UnitPrice = 7.20m, Location = "B-02-04", SupplierId = 2 }
    };

    // Ręczne mapowanie modelu na DTO
    private static ProductDto ToDto(Product p) => new ProductDto
    {
        Id = p.Id,
        DisplayName = $"[{p.Sku}] {p.Name}",
        Quantity = p.Quantity,
        UnitPrice = p.UnitPrice
    };

    // GET: api/products  (wszystkie produkty)
    [HttpGet]
    public ActionResult<IEnumerable<ProductDto>> GetAll()
    {
        return Ok(_products.Select(ToDto));
    }

    // GET: api/products/{id}  (jeden produkt po Id)
    [HttpGet("{id}")]
    public ActionResult<ProductDto> GetById(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product == null) return NotFound("Nie znaleziono produktu o podanym Id!");

        return Ok(ToDto(product));
    }

    // POST: api/products  (dodanie nowego produktu)
    [HttpPost]
    public ActionResult<ProductDto> Create(CreateProductDto dto)
    {
        // REGUŁA BIZNESOWA 1: poprawny stan magazynowy – ilość nie może być ujemna, cena musi być większa od zera
        if (dto.Quantity < 0)
            return BadRequest("Ilość produktu nie może być ujemna!");
        if (dto.UnitPrice <= 0)
            return BadRequest("Cena jednostkowa musi być większa od zera!");

        // REGUŁA BIZNESOWA 2: kod magazynowy (SKU) musi być unikalny w całym magazynie
        if (_products.Any(p => p.Sku.Equals(dto.Sku, StringComparison.OrdinalIgnoreCase)))
            return Conflict($"Produkt o kodzie {dto.Sku} już istnieje w magazynie!");

        // Nowe Id = największe istniejące Id + 1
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
        return CreatedAtAction(nameof(GetById), new { id = newId }, ToDto(newProduct));
    }
}
