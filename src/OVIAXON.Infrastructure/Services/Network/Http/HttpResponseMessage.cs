#nullable enable
using System;
using System.Net;
using System.Net.Http;

namespace OVIAXON.Infrastructure.Services.Network
{
    /// <summary>Adapter around HttpResponseMessage. Use Inner for the full version-specific framework API.</summary>
    internal sealed class HttpResponseMessage : IDisposable
    {
        private readonly System.Net.Http.HttpResponseMessage _inner;

        private HttpResponseMessage(System.Net.Http.HttpResponseMessage inner)
        {
            _inner = inner ?? throw new ArgumentNullException(nameof(inner));
        }

        public HttpResponseMessage() : this(new System.Net.Http.HttpResponseMessage()) { }
        public HttpResponseMessage(HttpStatusCode statusCode) : this(new System.Net.Http.HttpResponseMessage(statusCode)) { }

        internal System.Net.Http.HttpResponseMessage Inner => _inner;
        internal static HttpResponseMessage Wrap(System.Net.Http.HttpResponseMessage inner) => new(inner);

        public HttpContent? Content { get => _inner.Content; set => _inner.Content = value; }
        public HttpResponseHeaders Headers => _inner.Headers;
        public bool IsSuccessStatusCode => _inner.IsSuccessStatusCode;
        public string? ReasonPhrase { get => _inner.ReasonPhrase; set => _inner.ReasonPhrase = value; }
        public HttpRequestMessage? RequestMessage
        {
            get
            {
                System.Net.Http.HttpRequestMessage? request = _inner.RequestMessage;
                return request is null ? null : HttpRequestMessage.Wrap(request);
            }
            set => _inner.RequestMessage = value?.Inner;
        }
        public HttpStatusCode StatusCode { get => _inner.StatusCode; set => _inner.StatusCode = value; }
        public HttpResponseHeaders TrailingHeaders => _inner.TrailingHeaders;
        public Version Version { get => _inner.Version; set => _inner.Version = value; }

        public HttpResponseMessage EnsureSuccessStatusCode()
        {
            _inner.EnsureSuccessStatusCode();
            return this;
        }

        public void Dispose() => _inner.Dispose();
        public override string ToString() => _inner.ToString();
    }

}

