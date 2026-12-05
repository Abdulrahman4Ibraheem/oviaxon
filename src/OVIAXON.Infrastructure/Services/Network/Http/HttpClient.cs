#nullable enable

namespace OVIAXON.Infrastructure.Services.Network
{
    /// <summary>
    /// Enterprise adapter around <see cref="System.Net.Http.HttpClient"/>.
    /// The framework client owns HTTP connection pooling and lifetime. Use <see cref="Inner"/>
    /// or the Raw methods when an extra adapter allocation is undesirable on a critical path.
    /// </summary>
    internal sealed class HttpClient : IDisposable
    {
        private readonly System.Net.Http.HttpClient _inner;

        internal HttpClient(System.Net.Http.HttpClient inner)
        {
            _inner = inner ?? throw new ArgumentNullException(nameof(inner));
        }

        internal HttpClient()
            : this(new System.Net.Http.HttpClient()) { }

        internal HttpClient(HttpMessageHandler handler)
            : this(new System.Net.Http.HttpClient(handler)) { }

        internal HttpClient(HttpMessageHandler handler, bool disposeHandler)
            : this(new System.Net.Http.HttpClient(handler, disposeHandler)) { }

        internal System.Net.Http.HttpClient Inner
            => _inner;

        public static IWebProxy DefaultProxy
        {
            get => System.Net.Http.HttpClient.DefaultProxy;
            set => System.Net.Http.HttpClient.DefaultProxy = value;
        }

        public Uri? BaseAddress { get => _inner.BaseAddress; set => _inner.BaseAddress = value; }
        public HttpRequestHeaders DefaultRequestHeaders => _inner.DefaultRequestHeaders;
        public Version DefaultRequestVersion { get => _inner.DefaultRequestVersion; set => _inner.DefaultRequestVersion = value; }
        public HttpVersionPolicy DefaultVersionPolicy { get => _inner.DefaultVersionPolicy; set => _inner.DefaultVersionPolicy = value; }
        public long MaxResponseContentBufferSize { get => _inner.MaxResponseContentBufferSize; set => _inner.MaxResponseContentBufferSize = value; }
        public TimeSpan Timeout { get => _inner.Timeout; set => _inner.Timeout = value; }

        public Task<System.Net.Http.HttpResponseMessage> SendRawAsync(
            System.Net.Http.HttpRequestMessage request,
            HttpCompletionOption completionOption = HttpCompletionOption.ResponseContentRead,
            CancellationToken cancellationToken = default)
            => _inner.SendAsync(request, completionOption, cancellationToken);

        public System.Net.Http.HttpResponseMessage SendRaw(
            System.Net.Http.HttpRequestMessage request,
            HttpCompletionOption completionOption = HttpCompletionOption.ResponseContentRead,
            CancellationToken cancellationToken = default)
            => _inner.Send(request, completionOption, cancellationToken);

        public Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            HttpCompletionOption completionOption = HttpCompletionOption.ResponseContentRead,
            CancellationToken cancellationToken = default)
            => WrapAsync(_inner.SendAsync(request.Inner, completionOption, cancellationToken));

        public Task<string> GetStringAsync(string? requestUri, CancellationToken cancellationToken = default)
            => _inner.GetStringAsync(requestUri, cancellationToken);

        public Task<string> GetStringAsync(Uri? requestUri, CancellationToken cancellationToken = default)
            => _inner.GetStringAsync(requestUri, cancellationToken);

        public Task<byte[]> GetByteArrayAsync(string? requestUri, CancellationToken cancellationToken = default)
            => _inner.GetByteArrayAsync(requestUri, cancellationToken);

        public Task<byte[]> GetByteArrayAsync(Uri? requestUri, CancellationToken cancellationToken = default)
            => _inner.GetByteArrayAsync(requestUri, cancellationToken);

        public Task<Stream> GetStreamAsync(string? requestUri, CancellationToken cancellationToken = default)
            => _inner.GetStreamAsync(requestUri, cancellationToken);

        public Task<Stream> GetStreamAsync(Uri? requestUri, CancellationToken cancellationToken = default)
            => _inner.GetStreamAsync(requestUri, cancellationToken);

        public Task<HttpResponseMessage> GetAsync(
            string? requestUri,
            HttpCompletionOption completionOption = HttpCompletionOption.ResponseContentRead,
            CancellationToken cancellationToken = default)
            => WrapAsync(_inner.GetAsync(requestUri, completionOption, cancellationToken));

        public Task<System.Net.Http.HttpResponseMessage> GetRawAsync(
            string? requestUri,
            HttpCompletionOption completionOption = HttpCompletionOption.ResponseContentRead,
            CancellationToken cancellationToken = default)
            => _inner.GetAsync(requestUri, completionOption, cancellationToken);

        public Task<System.Net.Http.HttpResponseMessage> GetRawAsync(
            Uri? requestUri,
            HttpCompletionOption completionOption = HttpCompletionOption.ResponseContentRead,
            CancellationToken cancellationToken = default)
            => _inner.GetAsync(requestUri, completionOption, cancellationToken);

        public Task<HttpResponseMessage> PostAsync(string? requestUri, HttpContent? content, CancellationToken cancellationToken = default)
            => WrapAsync(_inner.PostAsync(requestUri, content, cancellationToken));

        public Task<HttpResponseMessage> PutAsync(string? requestUri, HttpContent? content, CancellationToken cancellationToken = default)
            => WrapAsync(_inner.PutAsync(requestUri, content, cancellationToken));

        public Task<HttpResponseMessage> PatchAsync(string? requestUri, HttpContent? content, CancellationToken cancellationToken = default)
            => WrapAsync(_inner.PatchAsync(requestUri, content, cancellationToken));

        public Task<HttpResponseMessage> DeleteAsync(string? requestUri, CancellationToken cancellationToken = default)
            => WrapAsync(_inner.DeleteAsync(requestUri, cancellationToken));

        public Task<HttpResponseMessage> PostAsync(Uri? requestUri, HttpContent? content, CancellationToken cancellationToken = default)
            => WrapAsync(_inner.PostAsync(requestUri, content, cancellationToken));

        public Task<HttpResponseMessage> PutAsync(Uri? requestUri, HttpContent? content, CancellationToken cancellationToken = default)
            => WrapAsync(_inner.PutAsync(requestUri, content, cancellationToken));

        public Task<HttpResponseMessage> PatchAsync(Uri? requestUri, HttpContent? content, CancellationToken cancellationToken = default)
            => WrapAsync(_inner.PatchAsync(requestUri, content, cancellationToken));

        public Task<HttpResponseMessage> DeleteAsync(Uri? requestUri, CancellationToken cancellationToken = default)
            => WrapAsync(_inner.DeleteAsync(requestUri, cancellationToken));

        internal HttpResponseMessage Send(
            HttpRequestMessage request,
            HttpCompletionOption completionOption = HttpCompletionOption.ResponseContentRead,
            CancellationToken cancellationToken = default)
            => new(_inner.Send(request.Inner, completionOption, cancellationToken));

        public void Dispose() => _inner.Dispose();

        internal static async Task<HttpResponseMessage> WrapAsync(Task<System.Net.Http.HttpResponseMessage> operation)
            => new(await operation.ConfigureAwait(false));

    }

}

