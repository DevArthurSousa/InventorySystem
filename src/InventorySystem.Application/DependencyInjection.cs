using InventorySystem.Application.Services;
using Microsoft.Extensions.DependencyInjection;
namespace InventorySystem.Application;
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddTransient<SetorAppService>();
        services.AddTransient<EquipamentoAppService>();
        return services;
    }
}
