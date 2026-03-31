using DocumentAPI.Application.Interfaces;
using DocumentAPI.Domain.Interfaces;
using DocumentAPI.Infrastructure.Exceptions;
using DocumentAPI.Infrastructure.Persistence;
using DocumentAPI.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DocumentAPI.Infrastructure.Extensions;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection") 
            ?? throw new ConnectionStringNotFoundException("DefaultConnection");

        services.AddDbContext<DocumentDbContext>(options =>
            options.UseSqlite(connectionString));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IDocumentRepository, DocumentRepository>();

        return services;
    }
}
