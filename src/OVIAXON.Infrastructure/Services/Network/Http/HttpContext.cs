#nullable enable
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using NetTopologySuite.Features;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading;

namespace OVIAXON.Infrastructure.Services.Network
{
    /// <summary>
    /// Enterprise adapter around ASP.NET Core HttpContext.
    /// The framework context is the source of truth; this type adds no locks or mutable parallel-state.
    /// </summary>
    internal sealed class HttpContext
    {
        private readonly Microsoft.AspNetCore.Http.HttpContext _inner;
        private readonly HttpRequest _request;
        private readonly HttpResponse _response;

        private HttpContext(Microsoft.AspNetCore.Http.HttpContext inner)
        {
            _inner = inner ?? throw new ArgumentNullException(nameof(inner));
            _request = HttpRequest.Wrap(inner.Request);
            _response = HttpResponse.Wrap(inner.Response);
        }

        internal Microsoft.AspNetCore.Http.HttpContext Inner => _inner;
        internal static HttpContext Wrap(Microsoft.AspNetCore.Http.HttpContext inner) => new(inner);

        public ConnectionInfo Connection => _inner.Connection;
        public IFeatureCollection Features => _inner.Features;
        public IDictionary<object, object?> Items => _inner.Items;
        public HttpRequest Request => _request;
        public CancellationToken RequestAborted => _inner.RequestAborted;
        public IServiceProvider RequestServices { get => _inner.RequestServices; set => _inner.RequestServices = value; }
        public HttpResponse Response => _response;
        public ISession Session { get => _inner.Session; set => _inner.Session = value; }
        public string TraceIdentifier { get => _inner.TraceIdentifier; set => _inner.TraceIdentifier = value; }
        public ClaimsPrincipal User { get => _inner.User; set => _inner.User = value; }
        public WebSocketManager WebSockets => _inner.WebSockets;

        public void Abort()
            => _inner.Abort();
    }

}

