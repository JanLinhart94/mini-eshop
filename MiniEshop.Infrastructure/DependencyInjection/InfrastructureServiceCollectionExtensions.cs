using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MiniEshop.Application.Interfaces.Persistence;
using MiniEshop.Infrastructure.Persistence;
using MiniEshop.Infrastructure.Persistence.Repositories;

namespace MiniEshop.Infrastructure.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        // DbContext
        services.AddDbContext<MiniEshopDbContext>(options =>
            options.UseSqlServer(config.GetConnectionString("DefaultConnection")));

        // --------------------
        // REPOSITORIES
        // --------------------

        // Category
        services.AddScoped<ICategoryRepository, CategoryRepository>();

        // Product (CHYBĚLO!)
        services.AddScoped<IProductRepository, ProductRepository>();

        return services;
    }
}