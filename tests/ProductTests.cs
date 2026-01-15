using System;
using InventoryService.Domain.Entities;
using InventoryService.Domain.Enums;
using Xunit;

namespace InventoryService.Tests;

public class ProductTests
{
    [Fact]
    public void Constructor_ShouldCreateProduct_WithCorrectProperties()
    {
        var id = Guid.NewGuid();
        var product = new Product(id, "Test Tobacco", ProductType.Tobacco, 100.50m, 50, 10, "{\"flavor\":\"mint\"}");

        Assert.Equal(id, product.Id);
        Assert.Equal("Test Tobacco", product.Name);
        Assert.Equal(ProductType.Tobacco, product.Type);
        Assert.Equal(100.50m, product.PricePerUnit);
        Assert.Equal(50, product.Quantity);
        Assert.Equal(10, product.MinStock);
        Assert.Equal("{\"flavor\":\"mint\"}", product.Metadata);
    }

    [Fact]
    public void AddStock_ShouldIncreaseQuantity()
    {
        var product = new Product(Guid.NewGuid(), "Coal", ProductType.Coal, 50m, 100, 20);

        product.AddStock(50);

        Assert.Equal(150, product.Quantity);
    }

    [Fact]
    public void AddStock_WithNegativeAmount_ShouldThrowException()
    {
        var product = new Product(Guid.NewGuid(), "Coal", ProductType.Coal, 50m, 100, 20);

        Assert.Throws<ArgumentException>(() => product.AddStock(-10));
    }

    [Fact]
    public void TryDeductStock_WithSufficientQuantity_ShouldReturnTrueAndDeduct()
    {
        var product = new Product(Guid.NewGuid(), "Mouthpiece", ProductType.Mouthpiece, 10m, 100, 10);

        bool result = product.TryDeductStock(30);

        Assert.True(result);
        Assert.Equal(70, product.Quantity);
    }

    [Fact]
    public void TryDeductStock_WithInsufficientQuantity_ShouldReturnFalseAndNotDeduct()
    {
        var product = new Product(Guid.NewGuid(), "Mouthpiece", ProductType.Mouthpiece, 10m, 20, 10);

        bool result = product.TryDeductStock(30);

        Assert.False(result);
        Assert.Equal(20, product.Quantity);
    }

    [Fact]
    public void IsLowStock_WhenQuantityBelowMinStock_ShouldReturnTrue()
    {
        var product = new Product(Guid.NewGuid(), "Beverage", ProductType.Beverage, 150m, 5, 10);

        Assert.True(product.IsLowStock());
    }

    [Fact]
    public void IsLowStock_WhenQuantityAboveMinStock_ShouldReturnFalse()
    {
        var product = new Product(Guid.NewGuid(), "Beverage", ProductType.Beverage, 150m, 50, 10);

        Assert.False(product.IsLowStock());
    }

    [Fact]
    public void IsLowStock_WhenQuantityEqualsMinStock_ShouldReturnTrue()
    {
        var product = new Product(Guid.NewGuid(), "Beverage", ProductType.Beverage, 150m, 10, 10);

        Assert.True(product.IsLowStock());
    }

    [Fact]
    public void UpdatePrice_ShouldChangePrice()
    {
        var product = new Product(Guid.NewGuid(), "Tobacco", ProductType.Tobacco, 100m, 50, 10);

        product.UpdatePrice(120m);

        Assert.Equal(120m, product.PricePerUnit);
    }

    [Fact]
    public void UpdatePrice_WithNegativePrice_ShouldThrowException()
    {
        var product = new Product(Guid.NewGuid(), "Tobacco", ProductType.Tobacco, 100m, 50, 10);

        Assert.Throws<ArgumentException>(() => product.UpdatePrice(-50m));
    }

    [Fact]
    public void UpdateMinStock_ShouldChangeMinStock()
    {
        var product = new Product(Guid.NewGuid(), "Coal", ProductType.Coal, 50m, 100, 20);

        product.UpdateMinStock(30);

        Assert.Equal(30, product.MinStock);
    }

    [Fact]
    public void UpdateMetadata_ShouldChangeMetadata()
    {
        var product = new Product(Guid.NewGuid(), "Tobacco", ProductType.Tobacco, 100m, 50, 10, "{\"old\":true}");

        product.UpdateMetadata("{\"new\":true}");

        Assert.Equal("{\"new\":true}", product.Metadata);
    }

    [Theory]
    [InlineData(ProductType.Mouthpiece)]
    [InlineData(ProductType.Tobacco)]
    [InlineData(ProductType.Coal)]
    [InlineData(ProductType.Beverage)]
    public void ProductType_AllTypes_ShouldBeValid(ProductType type)
    {
        var product = new Product(Guid.NewGuid(), "Test", type, 10m, 10, 5);

        Assert.Equal(type, product.Type);
    }
}
