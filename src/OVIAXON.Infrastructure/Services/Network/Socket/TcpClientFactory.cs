#nullable enable
using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace OVIAXON.Infrastructure.Services.Network.Sockets
{
    /// <summary>Factory for TcpClient instances.</summary>
    internal sealed class TcpClientFactory
    {
        public TcpClient Create() => new();
        public TcpClient Create(AddressFamily family) => new(family);
        public TcpClient Create(IPEndPoint localEndPoint) => new(localEndPoint);
        public TcpClient Create(string host, int port) => new(host, port);
        public TcpClient Wrap(global::System.Net.Sockets.TcpClient client) => TcpClient.Wrap(client);
    }

}

