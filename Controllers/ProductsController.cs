using Microsoft.AspNetCore.Mvc;
using WarehouseSystem.DTOs;
using WarehouseSystem.Services;

namespace WarehouseSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductsService _productsService;

    // Konstruktor – framework automatycznie wstrzykuje serwis (Dependency Injection)
    public ProductsController(IProductsService productsService)
    {
        _productsService = productsService;
    }

    // GET: api/products  (wszystkie produkty)
    [HttpGet]
    public ActionResult<IEnumerable<ProductDto>> GetAll()
    {
        return Ok(_productsService.GetAll());
    }

    // GET: api/products/{id}  (jeden produkt po Id)
    [HttpGet("{id}")]
    public ActionResult<ProductDto> GetById(int id)
    {
        return Ok(_productsService.GetById(id));
    }

    // POST: api/products  (dodanie nowego produktu)
    [HttpPost]
    public ActionResult<ProductDto> Create(CreateProductDto dto)
    {
        var created = _productsService.Create(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT: api/products/{id}  (aktualizacja stanu i ceny produktu)
    [HttpPut("{id}")]
    public ActionResult Update(int id, UpdateProductDto dto)
    {
        _productsService.Update(id, dto);
        return NoContent(); // 204 – zmieniono, brak treści w odpowiedzi
    }

    // DELETE: api/products/{id}  (usunięcie produktu)
    [HttpDelete("{id}")]
    public ActionResult Delete(int id)
    {
        _productsService.Delete(id);
        return NoContent();
    }
}
