using System;

namespace InventoryService.Domain.Events;

public record TaskCreateEvent(
    string Title,
    string Description,
    string TaskType,
    DateTime Deadline,
    string? AssignedRole,
    string? Metadata,
    DateTime Timestamp);
