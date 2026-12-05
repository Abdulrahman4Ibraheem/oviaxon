#nullable enable
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Net.Http;


namespace OVIAXON.Infrastructure.Services.Network
{

    /// <summary>
    /// Enterprise adapter over the official <see cref="System.Net.Http.IHttpClientFactory"/>.
    /// Registration and handler pooling remain owned by Microsoft.Extensions.Http.
    /// </summary>
    internal sealed class HttpClientFactory
    {
        private readonly System.Net.Http.IHttpClientFactory _innerFactory;

        public HttpClientFactory(System.Net.Http.IHttpClientFactory innerFactory)
        {
            _innerFactory = innerFactory ?? throw new ArgumentNullException(nameof(innerFactory));
        }

        public HttpClient Create(string name) => new(_innerFactory.CreateClient(name));
        public HttpClient Create() => new(_innerFactory.CreateClient(string.Empty));
        public HttpClient Wrap(System.Net.Http.HttpClient client) => new(client);

        public System.Net.Http.HttpClient CreateRaw(string name) => _innerFactory.CreateClient(name);
        public System.Net.Http.HttpClient CreateRaw() => _innerFactory.CreateClient(string.Empty);

    }


}
