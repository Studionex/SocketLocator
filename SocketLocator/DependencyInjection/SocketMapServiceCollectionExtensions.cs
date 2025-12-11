using Microsoft.Extensions.DependencyInjection;
using SocketLocator.Abstractions;
using SocketLocator.Client;

namespace SocketLocator.DependencyInjection;
 public static class SocketMapServiceCollectionExtensions {

    public static IServiceCollection AddClientSocketMap(this IServiceCollection services, Action<SocketOptions>? configureOptions = null)
    {
        if (configureOptions != null)
        {
            services.Configure(configureOptions);
        }
        else
        {
            services.Configure<SocketOptions>(_ => { });
        }
        services.AddSingleton<ISocketMap, UdpSocketMap>();
        return services;
    }
}

