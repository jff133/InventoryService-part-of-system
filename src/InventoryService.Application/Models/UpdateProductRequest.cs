namespace InventoryService.Application.Models;

public record UpdateProductRequest(
    decimal? PricePerUnit,
    int? MinStock,
    string? Metadata);
