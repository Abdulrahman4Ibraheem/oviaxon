#nullable enable
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.IO.Pipelines;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace OVIAXON.Infrastructure.Services.Network;

/// <summary>Adapter around ASP.NET Core HttpRequest. The complete framework surface is always available through Inner.</summary>
internal sealed class HttpRequest
{
    private readonly Microsoft.AspNetCore.Http.HttpRequest _inner;

    private HttpRequest(Microsoft.AspNetCore.Http.HttpRequest inner)
    {
        _inner = inner ?? throw new ArgumentNullException(nameof(inner));
    }

    internal Microsoft.AspNetCore.Http.HttpRequest Inner => _inner;
    internal static HttpRequest Wrap(Microsoft.AspNetCore.Http.HttpRequest inner) => new(inner);

    public Stream Body { get => _inner.Body; set => _inner.Body = value; }
    public PipeReader BodyReader => _inner.BodyReader;
    public long? ContentLength { get => _inner.ContentLength; set => _inner.ContentLength = value; }
    public string? ContentType { get => _inner.ContentType; set => _inner.ContentType = value; }
    public IRequestCookieCollection Cookies => _inner.Cookies;
    public IFormCollection Form { get => _inner.Form; set => _inner.Form = value; }
    public bool HasFormContentType => _inner.HasFormContentType;
    public IHeaderDictionary Headers => _inner.Headers;
    public HostString Host { get => _inner.Host; set => _inner.Host = value; }
    public Microsoft.AspNetCore.Http.HttpContext HttpContext => _inner.HttpContext;
    public bool IsHttps => _inner.IsHttps;
    public string Method { get => _inner.Method; set => _inner.Method = value; }
    public PathString Path { get => _inner.Path; set => _inner.Path = value; }
    public PathString PathBase { get => _inner.PathBase; set => _inner.PathBase = value; }
    public string Protocol { get => _inner.Protocol; set => _inner.Protocol = value; }
    public IQueryCollection Query => _inner.Query;
    public QueryString QueryString { get => _inner.QueryString; set => _inner.QueryString = value; }
    public RouteValueDictionary RouteValues => _inner.RouteValues;
    public string Scheme { get => _inner.Scheme; set => _inner.Scheme = value; }

    public Task<IFormCollection> ReadFormAsync(
        CancellationToken cancellationToken = default)
        => _inner.ReadFormAsync(cancellationToken);
    public Task<IFormCollection> ReadFormAsync(
        Microsoft.AspNetCore.Http.Features.FormOptions formOptions,
        CancellationToken cancellationToken = default)
        => _inner.ReadFormAsync(formOptions, cancellationToken);

}

/// <summary>Factory for wrapping request instances supplied by ASP.NET Core.</summary>
internal sealed class HttpRequestFactory
{
    public HttpRequest Wrap(Microsoft.AspNetCore.Http.HttpRequest request)
        => HttpRequest.Wrap(request);

    public HttpRequest Wrap(Microsoft.AspNetCore.Http.HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        return HttpRequest.Wrap(context.Request);
    }
}
