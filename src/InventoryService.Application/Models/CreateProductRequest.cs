using InventoryService.Domain.Enums;

namespace InventoryService.Application.Models;

public record CreateProductRequest(
    string Name,
    ProductType Type,
    decimal PricePerUnit,
    int Quantity,
    int MinStock,
    string? Metadata);
