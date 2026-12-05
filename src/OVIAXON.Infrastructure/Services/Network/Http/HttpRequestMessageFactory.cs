#nullable enable
using System;
using System.Net.Http;

namespace OVIAXON.Infrastructure.Services.Network
{

    /// <summary>Factory for creating or wrapping HttpRequestMessage instances.</summary>
    internal sealed class HttpRequestMessageFactory
    {
        public HttpRequestMessage Create()
            => new();
        public HttpRequestMessage Create(HttpMethod method, Uri? requestUri = null)
            => new(method, requestUri);
        public HttpRequestMessage Create(HttpMethod method, string? requestUri)
            => new(method, requestUri);
        public HttpRequestMessage Wrap(System.Net.Http.HttpRequestMessage request)
            => HttpRequestMessage.Wrap(request);
    }

}
