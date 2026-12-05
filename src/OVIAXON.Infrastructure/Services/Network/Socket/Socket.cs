#nullable enable
using System;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.Versioning;
using System.Threading;
using System.Threading.Tasks;

namespace OVIAXON.Infrastructure.Services.Network.Sockets
{
    /// <summary>
    /// High-performance composition adapter over <see cref="System.Net.Sockets.Socket"/>.
    /// The framework socket remains the source of truth. Span/Memory APIs are exposed for hot paths.
    /// </summary>
    internal sealed class Socket : IDisposable
    {
        private readonly System.Net.Sockets.Socket _inner;

        private Socket(System.Net.Sockets.Socket inner)
        {
            _inner = inner ?? throw new ArgumentNullException(nameof(inner));
        }

        public Socket(AddressFamily addressFamily, SocketType socketType, ProtocolType protocolType)
            : this(new System.Net.Sockets.Socket(addressFamily, socketType, protocolType)) { }

        public Socket(SocketType socketType, ProtocolType protocolType)
            : this(new System.Net.Sockets.Socket(socketType, protocolType)) { }

        public Socket(SafeSocketHandle handle) : this(new System.Net.Sockets.Socket(handle))
        {

        }

        [SupportedOSPlatform("windows")]
        public Socket(SocketInformation socketInformation)
        {
            _inner = new System.Net.Sockets.Socket(socketInformation);
        }
        internal System.Net.Sockets.Socket Inner => _inner;

        internal static Socket Wrap(System.Net.Sockets.Socket inner) => new(inner);

        public AddressFamily AddressFamily => _inner.AddressFamily;
        public bool Blocking { get => _inner.Blocking; set => _inner.Blocking = value; }
        public bool Connected => _inner.Connected;
        public bool IsBound => _inner.IsBound;
        public bool DualMode { get => _inner.DualMode; set => _inner.DualMode = value; }
        public bool DontFragment { get => _inner.DontFragment; set => _inner.DontFragment = value; }
        public bool EnableBroadcast { get => _inner.EnableBroadcast; set => _inner.EnableBroadcast = value; }
        public bool ExclusiveAddressUse { get => _inner.ExclusiveAddressUse; set => _inner.ExclusiveAddressUse = value; }
        public LingerOption? LingerState
        {
            get => _inner.LingerState; set
            {
                if (value is null)
                {
                    // تعطيل الـ LingerState عند تمرير null
                    _inner.LingerState = new LingerOption(false, 0);
                }
                else
                {
                    _inner.LingerState = value;
                }
            }
        }
        public bool MulticastLoopback { get => _inner.MulticastLoopback; set => _inner.MulticastLoopback = value; }
        public bool NoDelay { get => _inner.NoDelay; set => _inner.NoDelay = value; }
        public short Ttl { get => _inner.Ttl; set => _inner.Ttl = value; }

        [Obsolete("'true' on .NET Framework if the System.Net.Sockets.Sockets uses only overlapped I/O, otherwise the default is 'false'")]
        public bool UseOnlyOverlappedIO { get => _inner.UseOnlyOverlappedIO; set => _inner.UseOnlyOverlappedIO = value; }
        public EndPoint? LocalEndPoint => _inner.LocalEndPoint;
        public EndPoint? RemoteEndPoint => _inner.RemoteEndPoint;
        public ProtocolType ProtocolType => _inner.ProtocolType;
        public SocketType SocketType => _inner.SocketType;
        public int Available => _inner.Available;
        public int ReceiveBufferSize { get => _inner.ReceiveBufferSize; set => _inner.ReceiveBufferSize = value; }
        public int ReceiveTimeout { get => _inner.ReceiveTimeout; set => _inner.ReceiveTimeout = value; }
        public int SendBufferSize { get => _inner.SendBufferSize; set => _inner.SendBufferSize = value; }
        public int SendTimeout { get => _inner.SendTimeout; set => _inner.SendTimeout = value; }
        public SafeSocketHandle SafeHandle => _inner.SafeHandle;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Bind(EndPoint localEndPoint) => _inner.Bind(localEndPoint);

        public void Listen(int backlog) => _inner.Listen(backlog);
        public void Disconnect(bool reuseSocket) => _inner.Disconnect(reuseSocket);
        public void Connect(EndPoint remoteEndPoint) => _inner.Connect(remoteEndPoint);
        public void Connect(string host, int port) => _inner.Connect(host, port);
        public void Connect(IPAddress address, int port) => _inner.Connect(address, port);

        public ValueTask ConnectAsync(string host, int port, CancellationToken cancellationToken = default)
            => _inner.ConnectAsync(host, port, cancellationToken);

        public ValueTask ConnectAsync(IPAddress address, int port, CancellationToken cancellationToken = default)
            => _inner.ConnectAsync(address, port, cancellationToken);

        public ValueTask ConnectAsync(EndPoint remoteEndPoint, CancellationToken cancellationToken = default)
            => _inner.ConnectAsync(remoteEndPoint, cancellationToken);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Send(ReadOnlySpan<byte> buffer, SocketFlags socketFlags = SocketFlags.None)
            => _inner.Send(buffer, socketFlags);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Receive(Span<byte> buffer, SocketFlags socketFlags = SocketFlags.None)
            => _inner.Receive(buffer, socketFlags);

        public ValueTask<int> SendAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default)
            => _inner.SendAsync(buffer, cancellationToken);

        public ValueTask<int> SendAsync(ReadOnlyMemory<byte> buffer, SocketFlags socketFlags, CancellationToken cancellationToken = default)
            => _inner.SendAsync(buffer, socketFlags, cancellationToken);

        public ValueTask<int> ReceiveAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
            => _inner.ReceiveAsync(buffer, cancellationToken);

        public ValueTask<int> ReceiveAsync(Memory<byte> buffer, SocketFlags socketFlags, CancellationToken cancellationToken = default)
            => _inner.ReceiveAsync(buffer, socketFlags, cancellationToken);

        public int SendTo(ReadOnlySpan<byte> buffer, EndPoint remoteEndPoint)
            => _inner.SendTo(buffer, remoteEndPoint);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int SendTo(ReadOnlySpan<byte> buffer, SocketFlags socketFlags, EndPoint remoteEndPoint)
            => _inner.SendTo(buffer, socketFlags, remoteEndPoint);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ReceiveFrom(Span<byte> buffer, ref EndPoint remoteEndPoint)
            => _inner.ReceiveFrom(buffer, ref remoteEndPoint);

        public bool SendAsync(SocketAsyncEventArgs e)
            => _inner.SendAsync(e);

        public bool ReceiveAsync(SocketAsyncEventArgs e)
            => _inner.ReceiveAsync(e);

        public bool AcceptAsync(SocketAsyncEventArgs e)
            => _inner.AcceptAsync(e);

        public bool ConnectAsync(SocketAsyncEventArgs e)
            => _inner.ConnectAsync(e);

        public bool SendToAsync(SocketAsyncEventArgs e)
            => _inner.SendToAsync(e);

        public bool ReceiveFromAsync(SocketAsyncEventArgs e)
            => _inner.ReceiveFromAsync(e);

        public ValueTask<int> SendToAsync(ReadOnlyMemory<byte> buffer, EndPoint remoteEndPoint, CancellationToken cancellationToken = default)
            => _inner.SendToAsync(buffer, remoteEndPoint, cancellationToken);

        public ValueTask<int> SendToAsync(
            ReadOnlyMemory<byte> buffer,
            SocketFlags socketFlags,
            EndPoint remoteEndPoint,
            CancellationToken cancellationToken = default)
            => _inner.SendToAsync(buffer, socketFlags, remoteEndPoint, cancellationToken);

        public ValueTask<SocketReceiveFromResult> ReceiveFromAsync(
            Memory<byte> buffer,
            EndPoint remoteEndPoint,
            CancellationToken cancellationToken = default)
            => _inner.ReceiveFromAsync(buffer, remoteEndPoint, cancellationToken);

        public Socket Accept() => new(_inner.Accept());

        public ValueTask<Socket> AcceptAsync(CancellationToken cancellationToken = default)
            => WrapAsync(_inner.AcceptAsync(cancellationToken));


        public void Shutdown(SocketShutdown how) => _inner.Shutdown(how);
        public void Close() => _inner.Close();
        public void Close(int timeout) => _inner.Close(timeout);

        public void SetSocketOption(SocketOptionLevel optionLevel, SocketOptionName optionName, bool optionValue)
            => _inner.SetSocketOption(optionLevel, optionName, optionValue);

        public void SetSocketOption(SocketOptionLevel optionLevel, SocketOptionName optionName, int optionValue)
            => _inner.SetSocketOption(optionLevel, optionName, optionValue);

        public void SetSocketOption(SocketOptionLevel optionLevel, SocketOptionName optionName, byte[] optionValue)
            => _inner.SetSocketOption(optionLevel, optionName, optionValue);

        public object? GetSocketOption(SocketOptionLevel optionLevel, SocketOptionName optionName)
            => _inner.GetSocketOption(optionLevel, optionName);

        [SupportedOSPlatform("windows")]
        public SocketInformation DuplicateAndClose(int targetProcessId)
        {
            return _inner.DuplicateAndClose(targetProcessId);
        }
        public bool Poll(int microSeconds, SelectMode mode) => _inner.Poll(microSeconds, mode);
        public int IOControl(IOControlCode ioControlCode, byte[]? optionInValue, byte[]? optionOutValue)
            => _inner.IOControl(ioControlCode, optionInValue, optionOutValue);

        public void Dispose() => _inner.Dispose();

        private static async ValueTask<Socket> WrapAsync(ValueTask<global::System.Net.Sockets.Socket> operation)
            => new(await operation.ConfigureAwait(false));
    }

}

