using Microsoft.Extensions.Hosting;
using SocketLocator.Abstractions;

namespace Clent;

public class ClientHostedService(ISocketMap client) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // DiscoveryAsync returns the host info
        var socketHostInfo = await client.DiscoverAsync(stoppingToken);
        Console.WriteLine(socketHostInfo?.Ip);
    }
}