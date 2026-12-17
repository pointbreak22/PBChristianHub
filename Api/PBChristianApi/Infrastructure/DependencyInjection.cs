using Domain.Repositories;
using Infrastructure.Persistence.Context;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // SQLite in a Docker volume, same as pointcraftaws — swap to Npgsql if the site outgrows a
        // single file; only this line and the connection string need to change.
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlite(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<ICategoryRepository, EfCategoryRepository>();
        services.AddScoped<IArticleRepository, EfArticleRepository>();

        return services;
    }
}
