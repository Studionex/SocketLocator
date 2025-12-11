using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Server;
using SocketLocator.DependencyInjection;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSocketServer(options =>
{
    // setting the host port that will be used for the clients
    options.ConnectionPort = 4090;
});


builder.Services.AddHostedService<SocketServerHostedService>();

var app = builder.Build();
await app.RunAsync();
