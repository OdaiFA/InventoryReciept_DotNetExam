using InventoryManagement.Application.Interfaces;
using InventoryManagement.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace InventoryManagement.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IReferenceDataService, FakeReferenceDataService>();
        services.AddSingleton<IInventoryReceiptService, FakeInventoryReceiptService>();

        return services;
    }
}
