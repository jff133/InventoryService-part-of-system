using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using InventoryService.Application.Models;
using InventoryService.Domain.Enums;

namespace InventoryService.Application.Services;

public interface IInventoryService
{
    Task<ProductDto> CreateProductAsync(CreateProductRequest request, CancellationToken cancellationToken);

    Task<ProductDto?> GetProductByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<ProductDto?> GetProductByNameAsync(string name, CancellationToken cancellationToken);

    Task<IReadOnlyList<ProductDto>> GetAllProductsAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<ProductDto>> GetProductsByTypeAsync(ProductType type, CancellationToken cancellationToken);

    Task<ProductDto?> UpdateProductAsync(Guid id, UpdateProductRequest request, CancellationToken cancellationToken);

    Task<bool> DeleteProductAsync(Guid id, CancellationToken cancellationToken);

    Task<ProductDto?> AddStockAsync(Guid id, int amount, CancellationToken cancellationToken);

    Task<DeductResult> DeductStockAsync(Guid id, int amount, CancellationToken cancellationToken);

    Task<IReadOnlyList<ProductDto>> GetLowStockProductsAsync(CancellationToken cancellationToken);

    Task<bool> CheckAvailabilityAsync(Guid id, int amount, CancellationToken cancellationToken);
}
