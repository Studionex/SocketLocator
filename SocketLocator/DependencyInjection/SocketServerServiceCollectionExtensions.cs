using Microsoft.Extensions.DependencyInjection;
using SocketLocator.Abstractions;
using SocketLocator.Server;

namespace SocketLocator.DependencyInjection;
public static class SocketServerServiceCollectionExtensions{
     public static IServiceCollection AddSocketServer(this IServiceCollection services,Action<SocketServerOptions>? configureOptions){
            if (configureOptions != null)
            {
                services.Configure(configureOptions);
            }
            else
            {
                services.Configure<SocketServerOptions>(_ => { });
            }
            services.AddSingleton<ISocketServer, UdpSocketServer>();
            return services;
        }
    }

