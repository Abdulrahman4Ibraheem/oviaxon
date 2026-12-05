using Google.Apis.Http;
using System;
using System.Collections.Generic;

namespace OVIAXON.Domain.Services.Network
{
    using Google.Apis.Http;
    using StackExchange.Redis;
    using StackExchange.Redis.Configuration;

    /// <summary>
    /// 
    /// </summary>
    internal sealed class TimeoutHttpClientFactory : IHttpClientFactory
    {
        private readonly TimeSpan _timeout;
        private readonly SocketsHttpHandler _sharedHandler;
        private static readonly ConcurrentDictionary<string, SocketsHttpHandler> HandlerCache
            = new();


        
        public TimeoutHttpClientFactory(GoogleHttpTransportOptions httpTransportOptions, TimeSpan timeout)
        {
            ArgumentNullException.ThrowIfNull(httpTransportOptions);

            ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(timeout, TimeSpan.Zero);

            _timeout = timeout;
            _sharedHandler = new SocketsHttpHandler
            {
                PooledConnectionLifetime = httpTransportOptions.PooledConnectionLifetime,
                PooledConnectionIdleTimeout = httpTransportOptions.PooledConnectionIdleTimeout,
                MaxConnectionsPerServer = httpTransportOptions.MaxConnectionsPerServer,
                EnableMultipleHttp2Connections = httpTransportOptions.EnableHttp2MultipleConnections,
            };

        }

        public ConfigurableHttpClient CreateHttpClient(CreateHttpClientArgs args)
        {
            var client = new ConfigurableHttpClient(
                new ConfigurableMessageHandler(_sharedHandler));

            client.Timeout = _timeout;
            return client;
        }

        public static SocketsHttpHandler CreateSocketsHttpHandler(GoogleHttpTransportOptions o)
        {
            return new SocketsHttpHandler()
            {
                PooledConnectionLifetime = o.PooledConnectionLifetime,
                PooledConnectionIdleTimeout = o.PooledConnectionIdleTimeout,
                MaxConnectionsPerServer = o.MaxConnectionsPerServer,
                EnableMultipleHttp2Connections = o.EnableHttp2MultipleConnections,
            };
        }
            
        public void Dispose()
        {
            _sharedHandler.Dispose();
        }
    }

    
}
