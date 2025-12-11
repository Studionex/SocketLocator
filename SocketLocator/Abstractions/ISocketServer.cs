namespace SocketLocator.Abstractions;
public interface ISocketServer{
    Task ListenAsync(CancellationToken cancellation =default);
    event NewReceiptHandler? OnSerialAdded;
}
public delegate void NewReceiptHandler(string serial);


