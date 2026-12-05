#nullable enable
using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace OVIAXON.Infrastructure.Services.Network.Sockets
{
    /// <summary>Adapter around TcpListener.</summary>
    internal sealed class TcpListener : IDisposable
    {
        private readonly global::System.Net.Sockets.TcpListener _inner;

        private TcpListener(global::System.Net.Sockets.TcpListener inner)
        {
            _inner = inner ?? throw new ArgumentNullException(nameof(inner));
        }

        public TcpListener(IPEndPoint localEndPoint) : this(new global::System.Net.Sockets.TcpListener(localEndPoint)) { }
        public TcpListener(IPAddress localAddress, int port) : this(new global::System.Net.Sockets.TcpListener(localAddress, port)) { }

        internal global::System.Net.Sockets.TcpListener Inner => _inner;

        public bool Active => _inner.Active;
        public EndPoint? LocalEndpoint => _inner.LocalEndpoint;
        public Socket Server => Socket.Wrap(_inner.Server);
        internal global::System.Net.Sockets.Socket ServerRaw => _inner.Server;

        public static TcpListener Create(int port)
            => new(global::System.Net.Sockets.TcpListener.Create(port));

        public void AllowNatTraversal(bool allowed) => _inner.AllowNatTraversal(allowed);
        public bool Pending() => _inner.Pending();

        public void Start() => _inner.Start();
        public void Start(int backlog) => _inner.Start(backlog);
        public void Stop() => _inner.Stop();
        public Socket AcceptSocket() => Socket.Wrap(_inner.AcceptSocket());
        public TcpClient AcceptTcpClient() => TcpClient.Wrap(_inner.AcceptTcpClient());

        public async ValueTask<Socket> AcceptSocketAsync(CancellationToken cancellationToken = default)
            => Socket.Wrap(await _inner.AcceptSocketAsync(cancellationToken).ConfigureAwait(false));

        public async ValueTask<TcpClient> AcceptTcpClientAsync(CancellationToken cancellationToken = default)
            => TcpClient.Wrap(await _inner.AcceptTcpClientAsync(cancellationToken).ConfigureAwait(false));

        public void Dispose() => _inner.Stop();
    }

}


