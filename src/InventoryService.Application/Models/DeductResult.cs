namespace InventoryService.Application.Models;

public record DeductResult(bool Success, string? ErrorMessage, int RemainingQuantity);
