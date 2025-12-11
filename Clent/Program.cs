using Clent;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SocketLocator.DependencyInjection;

var builder = Host.CreateApplicationBuilder(args);

// registering the client , note that you can't start the client before the hose 
builder.Services.AddClientSocketMap(options =>
{
    // the socket host port 
    options.DiscoveryPort = 4090;
    // timeout with 5s 
    options.TimeoutMs = 5000;
});

// registering the background service
builder.Services.AddHostedService<ClientHostedService>();

var app = builder.Build();
await app.RunAsync();

