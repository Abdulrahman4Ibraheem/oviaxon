#nullable enable
using System;
using System.IO;
using System.IO.Pipelines;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace OVIAXON.Infrastructure.Services.Network
{
    /// <summary>Adapter around ASP.NET Core HttpResponse. The complete framework surface is always available through Inner.</summary>
    internal sealed class HttpResponse
    {
        private readonly Microsoft.AspNetCore.Http.HttpResponse _inner;

        private HttpResponse(Microsoft.AspNetCore.Http.HttpResponse inner)
        {
            _inner = inner ?? throw new ArgumentNullException(nameof(inner));
        }

        internal Microsoft.AspNetCore.Http.HttpResponse Inner => _inner;
        internal static HttpResponse Wrap(Microsoft.AspNetCore.Http.HttpResponse inner) => new(inner);

        public Stream Body { get => _inner.Body; set => _inner.Body = value; }
        public PipeWriter BodyWriter => _inner.BodyWriter;
        public long? ContentLength { get => _inner.ContentLength; set => _inner.ContentLength = value; }
        public string? ContentType { get => _inner.ContentType; set => _inner.ContentType = value; }
        public IResponseCookies Cookies => _inner.Cookies;
        public bool HasStarted => _inner.HasStarted;
        public IHeaderDictionary Headers => _inner.Headers;
        public Microsoft.AspNetCore.Http.HttpContext HttpContext => _inner.HttpContext;
        public int StatusCode { get => _inner.StatusCode; set => _inner.StatusCode = value; }

        public Task CompleteAsync() => _inner.CompleteAsync();
        public void OnCompleted(Func<object, Task> callback, object state) => _inner.OnCompleted(callback, state);
        public void OnCompleted(Func<Task> callback) => _inner.OnCompleted(callback);
        public void OnStarting(Func<object, Task> callback, object state) => _inner.OnStarting(callback, state);
        public void OnStarting(Func<Task> callback) => _inner.OnStarting(callback);
        public void Redirect(string location) => _inner.Redirect(location);
        public void Redirect(string location, bool permanent) => _inner.Redirect(location, permanent);
        public void RegisterForDispose(IDisposable resource) => _inner.RegisterForDispose(resource);
        public void RegisterForDisposeAsync(IAsyncDisposable resource) => _inner.RegisterForDisposeAsync(resource);
        public Task StartAsync(CancellationToken cancellationToken = default) => _inner.StartAsync(cancellationToken);
    }

}



