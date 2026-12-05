#nullable enable
using OVIAXON.Infrastructure.Services.Network.Http;
using System;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.Versioning;
using System.Threading;
using System.Threading.Tasks;

namespace OVIAXON.Infrastructure.Services.Network.Sockets
{
    /// <summary>Factory for Socket instances and adapters.</summary>
    internal sealed class SocketFactory
    {
        string? authorization =
                HttpContext.Request.Headers.Authorization;
        public Socket Create(AddressFamily addressFamily, SocketType socketType, ProtocolType protocolType)
            => new(addressFamily, socketType, protocolType);

        public Socket Create(SocketType socketType, ProtocolType protocolType)
            => new(socketType, protocolType);

        public Socket Create(SafeSocketHandle handle) => new(handle);

        [SupportedOSPlatform("windows")]
        public Socket Create(SocketInformation information)
            => new(information);
        public Socket Wrap(global::System.Net.Sockets.Socket socket) => Socket.Wrap(socket);
    }

}


