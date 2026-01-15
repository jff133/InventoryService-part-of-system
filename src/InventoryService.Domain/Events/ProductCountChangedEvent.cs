using System;
using InventoryService.Domain.Enums;

namespace InventoryService.Domain.Events;

public record ProductCountChangedEvent(
    Guid ProductId,
    string ProductName,
    ProductType ProductType,
    int OldQuantity,
    int NewQuantity,
    DateTime Timestamp);
