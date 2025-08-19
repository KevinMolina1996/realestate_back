using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using RealEstate.Domain.Interfaces;
using RealEstate.Infrastructure.Persistence;
using RealEstate.Infrastructure.Repositories;

namespace RealEstate.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string mongoConnection, string dbName)
    {
        services.AddSingleton<IMongoClient>(_ => new MongoClient(mongoConnection));
        services.AddScoped<IMongoContext>(sp =>
        {
            var client = sp.GetRequiredService<IMongoClient>();
            return new MongoContext(client, dbName);
        });

        services.AddScoped<IPropertyRepository, PropertyRepository>();
        services.AddScoped<IOwnerRepository, OwnerRepository>();
        services.AddScoped<IPropertyImageRepository, PropertyImageRepository>();
        services.AddScoped<IPropertyTraceRepository, PropertyTraceRepository>();

        return services;
    }
}