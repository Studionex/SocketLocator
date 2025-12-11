using SocketLocator.Abstractions;
using Microsoft.Extensions.Options;
using System.Net.Sockets;
using System.Text;
using System.Net;
using System.Management;
namespace SocketLocator.Client;

public class UdpSocketMap : ISocketMap{
    private readonly SocketOptions _options;
    private SocketHostInfo? _info;
    public UdpSocketMap(IOptions<SocketOptions> options)
    {
        _options = options.Value;
    }
    public async Task<SocketHostInfo?> DiscoverAsync(CancellationToken cancellationToken = default)
    {
        if(_info is not null)
            return _info;
        using var udp = new UdpClient();
        udp.EnableBroadcast=true;
        var serialNumber=GetHardDriveSerialNumber("C");
        serialNumber ??= "UNKNOWN";
        var reqBytes = Encoding.UTF8.GetBytes($"{_options.RequestMessage}|{serialNumber}");
        var broadcastEndpoint = new IPEndPoint(IPAddress.Broadcast, _options.DiscoveryPort);

        await udp.SendAsync(reqBytes, reqBytes.Length, broadcastEndpoint);
        var receiveTask = udp.ReceiveAsync(cancellationToken).AsTask();
        var timeoutTask = Task.Delay(_options.TimeoutMs, cancellationToken);
        
        var completedTask = await Task.WhenAny(receiveTask, timeoutTask);

        if(completedTask != receiveTask)
            return null;

        var result = receiveTask.Result;
        var responseMessage = Encoding.UTF8.GetString(result.Buffer);

        if (!responseMessage.StartsWith(_options.ResponsePrefix, StringComparison.OrdinalIgnoreCase))
            return null;

        var parts = responseMessage.Split('|', StringSplitOptions.RemoveEmptyEntries);

        var ip = "";
        var dbPort = 0;
        var hostName = "";

        if (parts.Length >= 4)
        {
            ip = parts[1];
            dbPort = int.TryParse(parts[2] ,out var p)?p:_options.DefaultDbPort;
            hostName = parts[3];
        }
        var hostInfo = new SocketHostInfo
        {
            Ip = ip,
            DbPort = dbPort,
            HostName = hostName
        };

        _info ??= hostInfo;
        return hostInfo;
    }
    private  string? GetHardDriveSerialNumber(string driveLetter)
    {
        try
        {
            if (string.IsNullOrEmpty(driveLetter))
            {
                driveLetter = "C";
            }

#pragma warning disable CA1416
            ManagementObject disk = new ManagementObject($"Win32_LogicalDisk.DeviceID=\"{driveLetter}:\"");
            disk.Get();

            return disk["VolumeSerialNumber"].ToString();
#pragma warning restore CA1416
        }
        catch (Exception ex)
        {
            return null;
        }
    }
}

