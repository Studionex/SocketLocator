using Microsoft.Extensions.Hosting;
using SocketLocator.Abstractions;
using SocketLocator.Server;

namespace Server;

public class SocketServerHostedService(ISocketServer server) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        server.OnSerialAdded += serial =>
        {
            Console.WriteLine(serial);
            foreach (var (key,value) in UdpSocketServer.ConnectedClients)
            {
                
                Console.WriteLine($"{key}: {value}");
            }
        };
        await server.ListenAsync(stoppingToken);
    }
}