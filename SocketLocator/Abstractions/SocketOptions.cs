
namespace SocketLocator.Abstractions;

public sealed class SocketOptions
{
    public int DiscoveryPort { get; set; } = 50000;
    public string RequestMessage { get; set; } = "POS_DISCOVER";
    public string ResponsePrefix { get; set; } = "POS_HOST";
    public int TimeoutMs { get; set; } = 3000;
    public int DefaultDbPort { get; set; } = 1433;
}
public sealed class SocketServerOptions
{
    public int ConnectionPort { get; set; } = 50000;
    public string RequestMessage { get; set; } = "POS_DISCOVER";
    public string ResponsePrefix { get; set; } = "POS_HOST";
    public int DefaultDbPort { get; set; } = 1433;
}
