using Azure.Storage.Blobs;
using EcoHaul.Application.Persistence;
using EcoHaul.Application.Photos;
using EcoHaul.Infrastructure.Persistence;
using EcoHaul.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EcoHaul.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString,
        string storageConnectionString,
        string photoContainer)
    {
        services.AddDbContext<EcoHaulDbContext>(options =>
            options.UseSqlServer(connectionString));
        services.AddScoped<IEcoHaulDbContext>(provider => provider.GetRequiredService<EcoHaulDbContext>());
        services.AddSingleton(_ => new BlobServiceClient(storageConnectionString));
        services.AddSingleton<IPhotoStore>(provider =>
            new BlobPhotoStore(provider.GetRequiredService<BlobServiceClient>(), photoContainer));
        return services;
    }
}
