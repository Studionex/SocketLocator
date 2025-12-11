using Microsoft.Extensions.Options;
using SocketLocator.Abstractions;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;

namespace SocketLocator.Server;
public class UdpSocketServer : ISocketServer{

    public event NewReceiptHandler? OnSerialAdded;
    private readonly SocketServerOptions _options;
    public static ConcurrentDictionary<string, string> ConnectedClients = new(); // Key: Client IP, Value: Client Serial
    private readonly string _ipAddress;
    private readonly string _hostName;
    public UdpSocketServer(IOptions<SocketServerOptions> options)
    {
        _options = options.Value;
        string hostname = Dns.GetHostName();
        var host = Dns.GetHostEntry(hostname);
        var ipv4 = host.AddressList.SingleOrDefault(ip => ip.AddressFamily == AddressFamily.InterNetwork);
        var ipAddress = ipv4 != null ? ipv4.ToString() : "Failed_extract_Ip";
        _ipAddress = ipAddress;
        _hostName = hostname;
    }

    public async Task ListenAsync(CancellationToken cancellation =default)
    {
        UdpClient listener = new UdpClient(_options.ConnectionPort);

        try
        {
            while(!cancellation.IsCancellationRequested)
            {
                UdpReceiveResult result = await listener.ReceiveAsync(cancellation);
                string Message = System.Text.Encoding.UTF8.GetString(result.Buffer);
                var parts = Message.Split('|', StringSplitOptions.RemoveEmptyEntries);
                if(parts.Length==2 && parts[0]==_options.RequestMessage)
                {
                    var clientSerial = parts[1];
                    var clientIp = result.RemoteEndPoint.Address.ToString();
                    if (!ConnectedClients.ContainsKey(clientIp))
                    {
                        ConnectedClients.TryAdd(clientIp, clientSerial);
                        OnSerialAdded?.Invoke(clientSerial);
                    }
                    var responseMessage = $"{_options.ResponsePrefix}|{_ipAddress}|{_options.DefaultDbPort}|{_hostName}";
                    var responseBytes = System.Text.Encoding.UTF8.GetBytes(responseMessage);
                    await listener.SendAsync(responseBytes, responseBytes.Length, result.RemoteEndPoint);
                }
            }
            
           
        }
        catch(SocketException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch(Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
        finally
        {
            listener.Close();
        }

    }
}

