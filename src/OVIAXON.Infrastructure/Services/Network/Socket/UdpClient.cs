#nullable enable
using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace OVIAXON.Infrastructure.Services.Network.Sockets
{
    /// <summary>Adapter around UdpClient with modern Memory/ValueTask send/receive paths.</summary>
    internal sealed class UdpClient : IDisposable
    {
        private readonly global::System.Net.Sockets.UdpClient _inner;

        private UdpClient(global::System.Net.Sockets.UdpClient inner)
        {
            _inner = inner ?? throw new ArgumentNullException(nameof(inner));
        }

        public UdpClient() : this(new global::System.Net.Sockets.UdpClient()) { }
        public UdpClient(AddressFamily family) : this(new global::System.Net.Sockets.UdpClient(family)) { }
        public UdpClient(int port) : this(new global::System.Net.Sockets.UdpClient(port)) { }
        public UdpClient(int port, AddressFamily family) : this(new global::System.Net.Sockets.UdpClient(port, family)) { }
        public UdpClient(IPEndPoint localEndPoint) : this(new global::System.Net.Sockets.UdpClient(localEndPoint)) { }
        public UdpClient(string hostname, int port) : this(new global::System.Net.Sockets.UdpClient(hostname, port)) { }

        internal global::System.Net.Sockets.UdpClient Inner => _inner;

        public bool Active => _inner.Client is not null && _inner.Active;
        public int Available => _inner.Available;
        public global::System.Net.Sockets.Socket Client { get => _inner.Client; set => _inner.Client = value; }
        public bool DontFragment { get => _inner.DontFragment; set => _inner.DontFragment = value; }
        public bool EnableBroadcast { get => _inner.EnableBroadcast; set => _inner.EnableBroadcast = value; }
        public bool ExclusiveAddressUse { get => _inner.ExclusiveAddressUse; set => _inner.ExclusiveAddressUse = value; }
        public bool MulticastLoopback { get => _inner.MulticastLoopback; set => _inner.MulticastLoopback = value; }
        public short Ttl { get => _inner.Ttl; set => _inner.Ttl = value; }

        public void Connect(string host, int port) => _inner.Connect(host, port);
        public void Connect(IPAddress address, int port) => _inner.Connect(address, port);
        public void Connect(IPEndPoint remoteEp) => _inner.Connect(remoteEp);
        public void AllowNatTraversal(bool allowed) => _inner.AllowNatTraversal(allowed);

        public int Send(ReadOnlySpan<byte> data, EndPoint remoteEndPoint) => _inner.Send(data, remoteEndPoint);
        public int Send(ReadOnlySpan<byte> data) => _inner.Send(data);
        public int Send(byte[] datagram, int bytes) => _inner.Send(datagram, bytes);
        public int Send(byte[] datagram, int bytes, IPEndPoint? remoteEndPoint) => _inner.Send(datagram, bytes, remoteEndPoint);
        public int Send(byte[] datagram, int bytes, string? hostname, int port) => _inner.Send(datagram, bytes, hostname, port);
        public ValueTask<int> SendAsync(ReadOnlyMemory<byte> data, CancellationToken cancellationToken = default) => _inner.SendAsync(data, cancellationToken);
        public Task<int> SendAsync(byte[] datagram, int bytes) => _inner.SendAsync(datagram, bytes);
        public Task<int> SendAsync(byte[] datagram, int bytes, IPEndPoint? remoteEndPoint) => _inner.SendAsync(datagram, bytes, remoteEndPoint);
        public Task<int> SendAsync(byte[] datagram, int bytes, string? hostname, int port) => _inner.SendAsync(datagram, bytes, hostname, port);
        public ValueTask<int> SendAsync(ReadOnlyMemory<byte> data, IPEndPoint remoteEndPoint, CancellationToken cancellationToken = default) => _inner.SendAsync(data, remoteEndPoint, cancellationToken);
        public ValueTask<int> SendAsync(ReadOnlyMemory<byte> data, string hostname, int port, CancellationToken cancellationToken = default) => _inner.SendAsync(data, hostname, port, cancellationToken);

        public UdpReceiveResult Receive() => _inner.Receive();
        public ValueTask<UdpReceiveResult> ReceiveAsync(CancellationToken cancellationToken = default) => _inner.ReceiveAsync(cancellationToken);

        public void JoinMulticastGroup(IPAddress multicastAddr) => _inner.JoinMulticastGroup(multicastAddr);
        public void JoinMulticastGroup(IPAddress multicastAddr, int localPort) => _inner.JoinMulticastGroup(multicastAddr, localPort);
        public void DropMulticastGroup(IPAddress multicastAddr) => _inner.DropMulticastGroup(multicastAddr);
        public void Close() => _inner.Close();
        public void Dispose() => _inner.Dispose();

        internal static UdpClient Wrap(global::System.Net.Sockets.UdpClient client) => new(client);
    }

}

