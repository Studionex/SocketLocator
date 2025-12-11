
namespace SocketLocator.Abstractions;
    public class SocketHostInfo
    {
        public string Ip { get; init; } = default;
        public int DbPort { get; init; }
        public string HostName { get; init; } = default;
    }
