#nullable enable
using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace OVIAXON.Infrastructure.Services.Network.Sockets
{
    /// <summary>Factory for UdpClient instances.</summary>
    internal sealed class UdpClientFactory
    {
        public UdpClient Create() => new();
        public UdpClient Create(AddressFamily family) => new(family);
        public UdpClient Create(int port) => new(port);
        public UdpClient Create(int port, AddressFamily family) => new(port, family);
        public UdpClient Create(IPEndPoint localEndPoint) => new(localEndPoint);
        public UdpClient Create(string hostname, int port) => new(hostname, port);
    }

}


