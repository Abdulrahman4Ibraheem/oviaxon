#nullable enable
using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace OVIAXON.Infrastructure.Services.Network.Sockets
{
    /// <summary>Adapter around TcpClient. No global synchronization is added; concurrency follows the framework socket/stream contract.</summary>
    internal sealed class TcpClient : IDisposable
    {
        private readonly System.Net.Sockets.TcpClient _inner;

        private TcpClient(global::System.Net.Sockets.TcpClient inner)
        {
            _inner = inner ?? throw new ArgumentNullException(nameof(inner));
        }

        public TcpClient() : this(new global::System.Net.Sockets.TcpClient()) { }
        public TcpClient(AddressFamily family) : this(new global::System.Net.Sockets.TcpClient(family)) { }
        public TcpClient(IPEndPoint localEndPoint) : this(new global::System.Net.Sockets.TcpClient(localEndPoint)) { }
        public TcpClient(string hostname, int port) : this(new global::System.Net.Sockets.TcpClient(hostname, port)) { }

        internal global::System.Net.Sockets.TcpClient Inner => _inner;
        internal static TcpClient Wrap(global::System.Net.Sockets.TcpClient inner) => new(inner);

        public bool Active => _inner.Active;
        public int Available => _inner.Available;
        public bool Connected => _inner.Connected;
        public bool ExclusiveAddressUse { get => _inner.ExclusiveAddressUse; set => _inner.ExclusiveAddressUse = value; }
        public LingerOption LingerState { get => _inner.LingerState; set => _inner.LingerState = value; }
        public bool NoDelay { get => _inner.NoDelay; set => _inner.NoDelay = value; }
        public int ReceiveBufferSize { get => _inner.ReceiveBufferSize; set => _inner.ReceiveBufferSize = value; }
        public int ReceiveTimeout { get => _inner.ReceiveTimeout; set => _inner.ReceiveTimeout = value; }
        public int SendBufferSize { get => _inner.SendBufferSize; set => _inner.SendBufferSize = value; }
        public int SendTimeout { get => _inner.SendTimeout; set => _inner.SendTimeout = value; }
        public Socket Client { get => Socket.Wrap(_inner.Client); set => _inner.Client = value.Inner; }

        public void Connect(string host, int port) => _inner.Connect(host, port);
        public void Connect(IPAddress address, int port) => _inner.Connect(address, port);
        public void Connect(IPEndPoint remoteEndPoint) => _inner.Connect(remoteEndPoint);
        public ValueTask ConnectAsync(string host, int port, CancellationToken cancellationToken = default) => _inner.ConnectAsync(host, port, cancellationToken);
        public ValueTask ConnectAsync(IPAddress address, int port, CancellationToken cancellationToken = default) => _inner.ConnectAsync(address, port, cancellationToken);
        public ValueTask ConnectAsync(IPEndPoint remoteEndPoint, CancellationToken cancellationToken = default) => _inner.ConnectAsync(remoteEndPoint, cancellationToken);

        public NetworkStream GetStream() => _inner.GetStream();
        public void Close() => _inner.Close();
        public void Close(int timeout) => _inner.Close(timeout);
        public void Dispose() => _inner.Dispose();
    }

}

