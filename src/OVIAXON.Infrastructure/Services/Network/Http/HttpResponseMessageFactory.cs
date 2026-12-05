#nullable enable
using System;
using System.Net;
using System.Net.Http;

namespace OVIAXON.Infrastructure.Services.Network
{
    /// <summary>Factory for creating or wrapping HttpResponseMessage instances.</summary>
    internal sealed class HttpResponseMessageFactory
    {
        public HttpResponseMessage Create() => new();
        public HttpResponseMessage Create(HttpStatusCode statusCode) => new(statusCode);
        public HttpResponseMessage Wrap(System.Net.Http.HttpResponseMessage response) => HttpResponseMessage.Wrap(response);
    }

}


