using Microsoft.Extensions.DependencyInjection;
using RealEstate.Application.Interfaces;
using RealEstate.Application.Mappings;
using RealEstate.Application.Services;

namespace RealEstate.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());

        services.AddScoped<IPropertyService, PropertyService>();
        services.AddScoped<IImageService, ImageService>();
        services.AddScoped<IOwnerService, OwnerService>();

        return services;
    }
}