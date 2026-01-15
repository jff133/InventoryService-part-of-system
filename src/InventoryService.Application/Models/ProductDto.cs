using System;
using InventoryService.Domain.Enums;

namespace InventoryService.Application.Models;

public record ProductDto(
    Guid Id,
    string Name,
    ProductType Type,
    decimal PricePerUnit,
    int Quantity,
    int MinStock,
    string? Metadata);
