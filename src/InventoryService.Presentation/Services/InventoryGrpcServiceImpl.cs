using System;
using System.Threading.Tasks;
using Grpc.Core;
using InventoryService.Application.Services;
using InventoryService.Presentation.Grpc;
using AppModels = InventoryService.Application.Models;

namespace InventoryService.Presentation.Services;

public class InventoryGrpcServiceImpl : InventoryGrpcService.InventoryGrpcServiceBase
{
    private readonly IInventoryService _inventoryService;

    public InventoryGrpcServiceImpl(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    public override async Task<ProductResponse> GetProduct(GetProductRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.Id, out Guid id))
        {
            return new ProductResponse { Success = false, ErrorMessage = "Invalid product ID format" };
        }

        AppModels.ProductDto? product = await _inventoryService.GetProductByIdAsync(id, context.CancellationToken);
        if (product is null)
        {
            return new ProductResponse { Success = false, ErrorMessage = "Product not found" };
        }

        return new ProductResponse { Product = ToProto(product), Success = true };
    }

    public override async Task<ProductResponse> GetProductByName(GetProductByNameRequest request, ServerCallContext context)
    {
        AppModels.ProductDto? product = await _inventoryService.GetProductByNameAsync(request.Name, context.CancellationToken);
        if (product is null)
        {
            return new ProductResponse { Success = false, ErrorMessage = "Product not found" };
        }

        return new ProductResponse { Product = ToProto(product), Success = true };
    }

    public override async Task<GetAllProductsResponse> GetAllProducts(GetAllProductsRequest request, ServerCallContext context)
    {
        System.Collections.Generic.IReadOnlyList<AppModels.ProductDto> products = await _inventoryService.GetAllProductsAsync(context.CancellationToken);
        GetAllProductsResponse response = new GetAllProductsResponse();
        foreach (AppModels.ProductDto product in products)
        {
            response.Products.Add(ToProto(product));
        }

        return response;
    }

    public override async Task<GetAllProductsResponse> GetProductsByType(GetProductsByTypeRequest request, ServerCallContext context)
    {
        Domain.Enums.ProductType domainType = FromProtoType(request.Type);
        System.Collections.Generic.IReadOnlyList<AppModels.ProductDto> products = await _inventoryService.GetProductsByTypeAsync(domainType, context.CancellationToken);
        GetAllProductsResponse response = new GetAllProductsResponse();
        foreach (AppModels.ProductDto product in products)
        {
            response.Products.Add(ToProto(product));
        }

        return response;
    }

    public override async Task<ProductResponse> CreateProduct(CreateProductRequest request, ServerCallContext context)
    {
        try
        {
            AppModels.CreateProductRequest appRequest = new AppModels.CreateProductRequest(
                request.Name,
                FromProtoType(request.Type),
                decimal.Parse(request.PricePerUnit),
                request.Quantity,
                request.MinStock,
                request.HasMetadata ? request.Metadata : null);

            AppModels.ProductDto product = await _inventoryService.CreateProductAsync(appRequest, context.CancellationToken);
            return new ProductResponse { Product = ToProto(product), Success = true };
        }
        catch (InvalidOperationException ex)
        {
            return new ProductResponse { Success = false, ErrorMessage = ex.Message };
        }
    }

    public override async Task<ProductResponse> UpdateProduct(UpdateProductRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.Id, out Guid id))
        {
            return new ProductResponse { Success = false, ErrorMessage = "Invalid product ID format" };
        }

        AppModels.UpdateProductRequest appRequest = new AppModels.UpdateProductRequest(
            request.HasPricePerUnit ? decimal.Parse(request.PricePerUnit) : null,
            request.HasMinStock ? request.MinStock : null,
            request.HasMetadata ? request.Metadata : null);

        AppModels.ProductDto? product = await _inventoryService.UpdateProductAsync(id, appRequest, context.CancellationToken);
        if (product is null)
        {
            return new ProductResponse { Success = false, ErrorMessage = "Product not found" };
        }

        return new ProductResponse { Product = ToProto(product), Success = true };
    }

    public override async Task<DeleteProductResponse> DeleteProduct(DeleteProductRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.Id, out Guid id))
        {
            return new DeleteProductResponse { Success = false };
        }

        bool result = await _inventoryService.DeleteProductAsync(id, context.CancellationToken);
        return new DeleteProductResponse { Success = result };
    }

    public override async Task<ProductResponse> AddStock(AddStockRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.Id, out Guid id))
        {
            return new ProductResponse { Success = false, ErrorMessage = "Invalid product ID format" };
        }

        AppModels.ProductDto? product = await _inventoryService.AddStockAsync(id, request.Amount, context.CancellationToken);
        if (product is null)
        {
            return new ProductResponse { Success = false, ErrorMessage = "Product not found" };
        }

        return new ProductResponse { Product = ToProto(product), Success = true };
    }

    public override async Task<DeductStockResponse> DeductStock(DeductStockRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.Id, out Guid id))
        {
            return new DeductStockResponse { Success = false, ErrorMessage = "Invalid product ID format", RemainingQuantity = 0 };
        }

        AppModels.DeductResult result = await _inventoryService.DeductStockAsync(id, request.Amount, context.CancellationToken);
        return new DeductStockResponse
        {
            Success = result.Success,
            ErrorMessage = result.ErrorMessage,
            RemainingQuantity = result.RemainingQuantity,
        };
    }

    public override async Task<CheckAvailabilityResponse> CheckAvailability(CheckAvailabilityRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.Id, out Guid id))
        {
            return new CheckAvailabilityResponse { Available = false };
        }

        bool available = await _inventoryService.CheckAvailabilityAsync(id, request.Amount, context.CancellationToken);
        return new CheckAvailabilityResponse { Available = available };
    }

    public override async Task<GetAllProductsResponse> GetLowStockProducts(GetLowStockProductsRequest request, ServerCallContext context)
    {
        System.Collections.Generic.IReadOnlyList<AppModels.ProductDto> products = await _inventoryService.GetLowStockProductsAsync(context.CancellationToken);
        GetAllProductsResponse response = new GetAllProductsResponse();
        foreach (AppModels.ProductDto product in products)
        {
            response.Products.Add(ToProto(product));
        }

        return response;
    }

    private static Product ToProto(AppModels.ProductDto dto)
    {
        Product product = new Product
        {
            Id = dto.Id.ToString(),
            Name = dto.Name,
            Type = ToProtoType(dto.Type),
            PricePerUnit = dto.PricePerUnit.ToString(),
            Quantity = dto.Quantity,
            MinStock = dto.MinStock,
        };

        if (dto.Metadata is not null)
        {
            product.Metadata = dto.Metadata;
        }

        return product;
    }

    private static ProductType ToProtoType(Domain.Enums.ProductType type)
    {
        return type switch
        {
            Domain.Enums.ProductType.Mouthpiece => ProductType.Mouthpiece,
            Domain.Enums.ProductType.Tobacco => ProductType.Tobacco,
            Domain.Enums.ProductType.Coal => ProductType.Coal,
            Domain.Enums.ProductType.Beverage => ProductType.Beverage,
            _ => ProductType.Unspecified,
        };
    }

    private static Domain.Enums.ProductType FromProtoType(ProductType type)
    {
        return type switch
        {
            ProductType.Mouthpiece => Domain.Enums.ProductType.Mouthpiece,
            ProductType.Tobacco => Domain.Enums.ProductType.Tobacco,
            ProductType.Coal => Domain.Enums.ProductType.Coal,
            ProductType.Beverage => Domain.Enums.ProductType.Beverage,
            _ => Domain.Enums.ProductType.Mouthpiece,
        };
    }
}
