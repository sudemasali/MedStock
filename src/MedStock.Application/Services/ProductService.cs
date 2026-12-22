using MedStock.Application.DTOs;
using MedStock.Application.Interfaces;
using MedStock.Domain.Entities;

namespace MedStock.Application.Services;

public class ProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> CreateProductAsync(CreateProductDTO dto)
    {
        var product = new Product(
            dto.Name,
            dto.Price,
            dto.StockQuantity
        );

        await _repository.AddAsync(product);

        return product.Id;
    }

    public async Task<Product?> GetProductByIdAsync(Guid id)
{
    return await _repository.GetByIdAsync(id);
} 
}