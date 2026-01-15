using InventoryService.Infrastructure.Extensions;
using InventoryService.Presentation.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddGrpc();
builder.Services.AddInfrastructure(builder.Configuration);

WebApplication app = builder.Build();

app.MapGrpcService<InventoryGrpcServiceImpl>();

app.Run();
