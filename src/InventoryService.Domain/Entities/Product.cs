using InventoryService.Domain.Enums;

namespace InventoryService.Domain.Entities;

public class Product
{
    public System.Guid Id { get; private set; }

    public string Name { get; private set; }

    public ProductType Type { get; private set; }

    public decimal PricePerUnit { get; private set; }

    public string? Metadata { get; private set; }

    public int Quantity { get; private set; }

    public int MinStock { get; private set; }

    public Product(
        System.Guid id,
        string name,
        ProductType type,
        decimal pricePerUnit,
        int quantity,
        int minStock,
        string? metadata = null)
    {
        Id = id;
        Name = name;
        Type = type;
        PricePerUnit = pricePerUnit;
        Quantity = quantity;
        MinStock = minStock;
        Metadata = metadata;
    }

    private Product()
    {
        Name = string.Empty;
    }

    public void UpdateQuantity(int newQuantity)
    {
        Quantity = newQuantity;
    }

    public void AddStock(int amount)
    {
        if (amount < 0)
        {
            throw new System.ArgumentException("Amount cannot be negative", nameof(amount));
        }

        Quantity += amount;
    }

    public bool TryDeductStock(int amount)
    {
        if (amount < 0)
        {
            throw new System.ArgumentException("Amount cannot be negative", nameof(amount));
        }

        if (Quantity < amount)
        {
            return false;
        }

        Quantity -= amount;
        return true;
    }

    public bool IsLowStock()
    {
        return Quantity <= MinStock;
    }

    public void UpdatePrice(decimal newPrice)
    {
        if (newPrice < 0)
        {
            throw new System.ArgumentException("Price cannot be negative", nameof(newPrice));
        }

        PricePerUnit = newPrice;
    }

    public void UpdateMetadata(string? metadata)
    {
        Metadata = metadata;
    }

    public void UpdateMinStock(int newMinStock)
    {
        if (newMinStock < 0)
        {
            throw new System.ArgumentException("MinStock cannot be negative", nameof(newMinStock));
        }

        MinStock = newMinStock;
    }
}
