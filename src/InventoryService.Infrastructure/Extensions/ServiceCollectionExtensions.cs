using InventoryService.Application.Abstractions;
using InventoryService.Application.Services;
using InventoryService.Domain.Repositories;
using InventoryService.Infrastructure.Kafka;
using InventoryService.Infrastructure.Persistence;
using InventoryService.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace InventoryService.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<InventoryDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("InventoryDb")));

        services.Configure<KafkaOptions>(configuration.GetSection(KafkaOptions.SectionName));

        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddSingleton<IEventPublisher, KafkaEventPublisher>();
        services.AddScoped<IInventoryService, InventoryServiceImpl>();

        return services;
    }
}
