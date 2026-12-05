#nullable enable
using System;
using System.Net;
using System.Net.Http;
using System.Net.WebSockets;
using System.Threading;
using System.Threading.Tasks;

namespace OVIAXON.Infrastructure.Services.Network.Sockets
{
    /// <summary>Factory for ClientWebSocket instances.</summary>
    internal sealed class ClientWebSocketFactory
    {
        public ClientWebSocket Create() => new();
        public ClientWebSocket Wrap(System.Net.WebSockets.ClientWebSocket socket) => ClientWebSocket.Wrap(socket);
    }
}



