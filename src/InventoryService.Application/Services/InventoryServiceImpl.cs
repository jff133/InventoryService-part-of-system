using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using InventoryService.Application.Abstractions;
using InventoryService.Application.Models;
using InventoryService.Domain.Entities;
using InventoryService.Domain.Enums;
using InventoryService.Domain.Events;
using InventoryService.Domain.Repositories;

namespace InventoryService.Application.Services;

public class InventoryServiceImpl : IInventoryService
{
    private const string ProductCountChangedTopic = "ProductCountChangedEvent";
    private const string TaskCreateTopic = "TaskCreateTopic";

    private readonly IProductRepository _productRepository;
    private readonly IEventPublisher _eventPublisher;

    public InventoryServiceImpl(IProductRepository productRepository, IEventPublisher eventPublisher)
    {
        _productRepository = productRepository;
        _eventPublisher = eventPublisher;
    }

    public async Task<ProductDto> CreateProductAsync(CreateProductRequest request, CancellationToken cancellationToken)
    {
        bool exists = await _productRepository.ExistsAsync(request.Name, cancellationToken);
        if (exists)
        {
            throw new InvalidOperationException($"Product with name '{request.Name}' already exists");
        }

        var product = new Product(
            Guid.NewGuid(),
            request.Name,
            request.Type,
            request.PricePerUnit,
            request.Quantity,
            request.MinStock,
            request.Metadata);

        await _productRepository.AddAsync(product, cancellationToken);

        await PublishCountChangedEventAsync(product, 0, product.Quantity, cancellationToken);

        if (product.IsLowStock())
        {
            await CreateLowStockTaskAsync(product, cancellationToken);
        }

        return ToDto(product);
    }

    public async Task<ProductDto?> GetProductByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        Product? product = await _productRepository.GetByIdAsync(id, cancellationToken);
        return product is null ? null : ToDto(product);
    }

    public async Task<ProductDto?> GetProductByNameAsync(string name, CancellationToken cancellationToken)
    {
        Product? product = await _productRepository.GetByNameAsync(name, cancellationToken);
        return product is null ? null : ToDto(product);
    }

    public async Task<IReadOnlyList<ProductDto>> GetAllProductsAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<Product> products = await _productRepository.GetAllAsync(cancellationToken);
        return products.Select(ToDto).ToList();
    }

    public async Task<IReadOnlyList<ProductDto>> GetProductsByTypeAsync(ProductType type, CancellationToken cancellationToken)
    {
        IReadOnlyList<Product> products = await _productRepository.GetByTypeAsync(type, cancellationToken);
        return products.Select(ToDto).ToList();
    }

    public async Task<ProductDto?> UpdateProductAsync(Guid id, UpdateProductRequest request, CancellationToken cancellationToken)
    {
        Product? product = await _productRepository.GetByIdAsync(id, cancellationToken);
        if (product is null)
        {
            return null;
        }

        if (request.PricePerUnit.HasValue)
        {
            product.UpdatePrice(request.PricePerUnit.Value);
        }

        if (request.MinStock.HasValue)
        {
            product.UpdateMinStock(request.MinStock.Value);
        }

        if (request.Metadata is not null)
        {
            product.UpdateMetadata(request.Metadata);
        }

        await _productRepository.UpdateAsync(product, cancellationToken);

        if (product.IsLowStock())
        {
            await CreateLowStockTaskAsync(product, cancellationToken);
        }

        return ToDto(product);
    }

    public async Task<bool> DeleteProductAsync(Guid id, CancellationToken cancellationToken)
    {
        Product? product = await _productRepository.GetByIdAsync(id, cancellationToken);
        if (product is null)
        {
            return false;
        }

        await _productRepository.DeleteAsync(id, cancellationToken);
        return true;
    }

    public async Task<ProductDto?> AddStockAsync(Guid id, int amount, CancellationToken cancellationToken)
    {
        Product? product = await _productRepository.GetByIdAsync(id, cancellationToken);
        if (product is null)
        {
            return null;
        }

        int oldQuantity = product.Quantity;
        product.AddStock(amount);
        await _productRepository.UpdateAsync(product, cancellationToken);

        await PublishCountChangedEventAsync(product, oldQuantity, product.Quantity, cancellationToken);

        return ToDto(product);
    }

    public async Task<DeductResult> DeductStockAsync(Guid id, int amount, CancellationToken cancellationToken)
    {
        Product? product = await _productRepository.GetByIdAsync(id, cancellationToken);
        if (product is null)
        {
            return new DeductResult(false, "Product not found", 0);
        }

        int oldQuantity = product.Quantity;
        if (!product.TryDeductStock(amount))
        {
            return new DeductResult(false, $"Insufficient stock. Available: {product.Quantity}, requested: {amount}", product.Quantity);
        }

        await _productRepository.UpdateAsync(product, cancellationToken);

        await PublishCountChangedEventAsync(product, oldQuantity, product.Quantity, cancellationToken);

        if (product.IsLowStock())
        {
            await CreateLowStockTaskAsync(product, cancellationToken);
        }

        return new DeductResult(true, null, product.Quantity);
    }

    public async Task<IReadOnlyList<ProductDto>> GetLowStockProductsAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<Product> products = await _productRepository.GetLowStockProductsAsync(cancellationToken);
        return products.Select(ToDto).ToList();
    }

    public async Task<bool> CheckAvailabilityAsync(Guid id, int amount, CancellationToken cancellationToken)
    {
        Product? product = await _productRepository.GetByIdAsync(id, cancellationToken);
        return product is not null && product.Quantity >= amount;
    }

    private static ProductDto ToDto(Product product)
    {
        return new ProductDto(
            product.Id,
            product.Name,
            product.Type,
            product.PricePerUnit,
            product.Quantity,
            product.MinStock,
            product.Metadata);
    }

    private async Task PublishCountChangedEventAsync(
        Product product,
        int oldQuantity,
        int newQuantity,
        CancellationToken cancellationToken)
    {
        var @event = new ProductCountChangedEvent(
            product.Id,
            product.Name,
            product.Type,
            oldQuantity,
            newQuantity,
            DateTime.UtcNow);

        await _eventPublisher.PublishAsync(ProductCountChangedTopic, @event, cancellationToken);
    }

    private async Task CreateLowStockTaskAsync(Product product, CancellationToken cancellationToken)
    {
        var taskEvent = new TaskCreateEvent(
            $"Restock {product.Name}",
            $"Product '{product.Name}' is low on stock. Current quantity: {product.Quantity}, minimum stock level: {product.MinStock}",
            "Restock",
            DateTime.UtcNow.AddDays(1),
            "WarehouseWorker",
            System.Text.Json.JsonSerializer.Serialize(new { ProductId = product.Id, ProductName = product.Name }),
            DateTime.UtcNow);

        await _eventPublisher.PublishAsync(TaskCreateTopic, taskEvent, cancellationToken);
    }
}
