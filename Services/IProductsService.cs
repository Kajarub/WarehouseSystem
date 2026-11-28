using WarehouseSystem.DTOs;

namespace WarehouseSystem.Services;

// Interfejs serwisu – kontroler zna tylko ten "kontrakt", a nie konkretną implementację
public interface IProductsService
{
    IEnumerable<ProductDto> GetAll();
    ProductDto GetById(int id);
    ProductDto Create(CreateProductDto dto);
    void Update(int id, UpdateProductDto dto);
    void Delete(int id);
}
