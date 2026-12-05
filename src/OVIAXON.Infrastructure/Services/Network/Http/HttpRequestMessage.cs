#nullable enable
#nullable enable
using System;
using System.Net.Http;

namespace OVIAXON.Infrastructure.Services.Network
{
    /// <summary>Adapter around HttpRequestMessage. Use Inner for the full version-specific framework API.</summary>
    internal sealed class HttpRequestMessage : IDisposable
    {
        private readonly System.Net.Http.HttpRequestMessage _inner;

        private HttpRequestMessage(System.Net.Http.HttpRequestMessage inner)
        {
            _inner = inner ?? throw new ArgumentNullException(nameof(inner));
        }

        public HttpRequestMessage() : this(new System.Net.Http.HttpRequestMessage()) { }
        public HttpRequestMessage(HttpMethod method, Uri? requestUri = null) : this(new System.Net.Http.HttpRequestMessage(method, requestUri)) { }
        public HttpRequestMessage(HttpMethod method, string? requestUri) : this(new System.Net.Http.HttpRequestMessage(method, requestUri)) { }

        internal System.Net.Http.HttpRequestMessage Inner => _inner;
        internal static HttpRequestMessage Wrap(System.Net.Http.HttpRequestMessage inner) => new(inner);

        public HttpContent? Content { get => _inner.Content; set => _inner.Content = value; }
        public HttpMethod Method { get => _inner.Method; set => _inner.Method = value; }
        public HttpRequestHeaders Headers => _inner.Headers;
        public Uri? RequestUri { get => _inner.RequestUri; set => _inner.RequestUri = value; }
        public Version Version { get => _inner.Version; set => _inner.Version = value; }
        public HttpVersionPolicy VersionPolicy { get => _inner.VersionPolicy; set => _inner.VersionPolicy = value; }
        public HttpRequestOptions Options => _inner.Options;

        public void Dispose() => _inner.Dispose();
        public override string ToString() => _inner.ToString();

    }

}
