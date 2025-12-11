namespace SocketLocator.Abstractions;

    public interface ISocketMap{
        Task<SocketHostInfo?> DiscoverAsync(CancellationToken cancellationToken = default);
    }

