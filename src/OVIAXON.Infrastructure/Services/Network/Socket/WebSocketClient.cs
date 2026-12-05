#nullable enable
using System;
using System.Net;
using System.Net.Http;
using System.Net.WebSockets;
using System.Threading;
using System.Threading.Tasks;

namespace OVIAXON.Infrastructure.Services.Network.Sockets
{
    /// <summary>Adapter around ClientWebSocket with modern Memory/ValueTask operations.</summary>
    internal sealed class ClientWebSocket : IDisposable
    {
        private readonly System.Net.WebSockets.ClientWebSocket _inner;

        private ClientWebSocket(System.Net.WebSockets.ClientWebSocket inner)
        {
            _inner = inner ?? throw new ArgumentNullException(nameof(inner));
        }

        public ClientWebSocket() : this(new System.Net.WebSockets.ClientWebSocket()) { }

        internal System.Net.WebSockets.ClientWebSocket Inner => _inner;
        internal static ClientWebSocket Wrap(System.Net.WebSockets.ClientWebSocket socket) => new(socket);

        public WebSocketState State => _inner.State;
        public string? SubProtocol => _inner.SubProtocol;
        public WebSocketCloseStatus? CloseStatus => _inner.CloseStatus;
        public string? CloseStatusDescription => _inner.CloseStatusDescription;
        public HttpStatusCode? HttpStatusCode => _inner.HttpStatusCode;
        public IReadOnlyDictionary<string, IEnumerable<string>>? HttpResponseHeaders => _inner.HttpResponseHeaders;
        public ClientWebSocketOptions Options => _inner.Options;

        public Task ConnectAsync(Uri uri, CancellationToken cancellationToken = default)
            => _inner.ConnectAsync(uri, cancellationToken);

        public Task ConnectAsync(Uri uri, HttpMessageInvoker invoker, CancellationToken cancellationToken = default)
            => _inner.ConnectAsync(uri, invoker, cancellationToken);

        public Task<WebSocketReceiveResult> ReceiveAsync(ArraySegment<byte> buffer, CancellationToken cancellationToken = default)
            => _inner.ReceiveAsync(buffer, cancellationToken);

        public ValueTask<ValueWebSocketReceiveResult> ReceiveAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
            => _inner.ReceiveAsync(buffer, cancellationToken);

        public Task SendAsync(ArraySegment<byte> buffer, WebSocketMessageType messageType, bool endOfMessage, CancellationToken cancellationToken = default)
            => _inner.SendAsync(buffer, messageType, endOfMessage, cancellationToken);

        public ValueTask SendAsync(ReadOnlyMemory<byte> buffer, WebSocketMessageType messageType, bool endOfMessage, CancellationToken cancellationToken = default)
            => _inner.SendAsync(buffer, messageType, endOfMessage, cancellationToken);

        public ValueTask SendAsync(ReadOnlyMemory<byte> buffer, WebSocketMessageType messageType, WebSocketMessageFlags messageFlags, CancellationToken cancellationToken = default)
            => _inner.SendAsync(buffer, messageType, messageFlags, cancellationToken);

        public Task CloseAsync(WebSocketCloseStatus closeStatus, string? statusDescription, CancellationToken cancellationToken = default)
            => _inner.CloseAsync(closeStatus, statusDescription, cancellationToken);

        public Task CloseOutputAsync(WebSocketCloseStatus closeStatus, string? statusDescription, CancellationToken cancellationToken = default)
            => _inner.CloseOutputAsync(closeStatus, statusDescription, cancellationToken);

        public void Abort() => _inner.Abort();
        public void Dispose() => _inner.Dispose();
    }

}


