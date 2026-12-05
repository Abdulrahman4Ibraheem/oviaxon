#nullable enable
using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace OVIAXON.Infrastructure.Services.Network.Sockets
{
    /// <summary>Factory for TcpListener instances.</summary>
    internal sealed class TcpListenerFactory
    {
        public TcpListener Create(IPEndPoint localEndPoint) => new(localEndPoint);
        public TcpListener Create(IPAddress localAddress, int port) => new(localAddress, port);
        public TcpListener Create(int port) => TcpListener.Create(port);
    }

}
