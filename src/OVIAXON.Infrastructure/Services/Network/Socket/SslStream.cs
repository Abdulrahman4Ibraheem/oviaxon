#nullable enable
using System;
using System.IO;
using System.Net.Security;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Threading.Tasks;

namespace OVIAXON.Infrastructure.Services.Network.Sockets
{
    /// <summary>
    /// Adapter around SslStream. TLS policy remains owned by the framework and explicit callbacks supplied by the caller.
    /// </summary>
    internal sealed class SslStream : Stream
    {
        private readonly global::System.Net.Security.SslStream _inner;

        private SslStream(global::System.Net.Security.SslStream inner)
        {
            _inner = inner ?? throw new ArgumentNullException(nameof(inner));
        }

        public SslStream(Stream innerStream)
            : this(new global::System.Net.Security.SslStream(innerStream)) { }

        public SslStream(Stream innerStream, bool leaveInnerStreamOpen)
            : this(new global::System.Net.Security.SslStream(innerStream, leaveInnerStreamOpen)) { }

        public SslStream(
            Stream innerStream,
            bool leaveInnerStreamOpen,
            RemoteCertificateValidationCallback userCertificateValidationCallback)
            : this(new global::System.Net.Security.SslStream(innerStream, leaveInnerStreamOpen, userCertificateValidationCallback)) { }

        public SslStream(
            Stream innerStream,
            bool leaveInnerStreamOpen,
            RemoteCertificateValidationCallback? userCertificateValidationCallback,
            LocalCertificateSelectionCallback? userCertificateSelectionCallback)
            : this(new global::System.Net.Security.SslStream(innerStream, leaveInnerStreamOpen, userCertificateValidationCallback, userCertificateSelectionCallback)) { }

        public SslStream(
            Stream innerStream,
            bool leaveInnerStreamOpen,
            RemoteCertificateValidationCallback? userCertificateValidationCallback,
            LocalCertificateSelectionCallback? userCertificateSelectionCallback,
            EncryptionPolicy encryptionPolicy)
            : this(new global::System.Net.Security.SslStream(innerStream, leaveInnerStreamOpen, userCertificateValidationCallback, userCertificateSelectionCallback, encryptionPolicy)) { }

        internal global::System.Net.Security.SslStream Inner => _inner;
        internal static SslStream Wrap(global::System.Net.Security.SslStream stream) => new(stream);

        public bool IsAuthenticated => _inner.IsAuthenticated;
        public bool IsEncrypted => _inner.IsEncrypted;
        public bool IsMutuallyAuthenticated => _inner.IsMutuallyAuthenticated;
        public bool IsServer => _inner.IsServer;
        public bool IsSigned => _inner.IsSigned;
        public bool CheckCertRevocationStatus => _inner.CheckCertRevocationStatus;
        public SslProtocols SslProtocol => _inner.SslProtocol;
        public X509Certificate? LocalCertificate => _inner.LocalCertificate;
        public X509Certificate? RemoteCertificate => _inner.RemoteCertificate;
        public SslApplicationProtocol NegotiatedApplicationProtocol => _inner.NegotiatedApplicationProtocol;
        public TlsCipherSuite NegotiatedCipherSuite => _inner.NegotiatedCipherSuite;
        public string TargetHostName => _inner.TargetHostName;

        public void AuthenticateAsClient(string targetHost) => _inner.AuthenticateAsClient(targetHost);

        public void AuthenticateAsClient(
            string targetHost,
            X509CertificateCollection? clientCertificates,
            bool checkCertificateRevocation)
            => _inner.AuthenticateAsClient(targetHost, clientCertificates, checkCertificateRevocation);

        public void AuthenticateAsClient(
            string targetHost,
            X509CertificateCollection? clientCertificates,
            SslProtocols enabledSslProtocols,
            bool checkCertificateRevocation)
            => _inner.AuthenticateAsClient(targetHost, clientCertificates, enabledSslProtocols, checkCertificateRevocation);

        public void AuthenticateAsClient(SslClientAuthenticationOptions options)
            => _inner.AuthenticateAsClient(options);
        public Task AuthenticateAsClientAsync(string targetHost)
            => _inner.AuthenticateAsClientAsync(targetHost);

        public Task AuthenticateAsClientAsync(
            string targetHost,
            X509CertificateCollection? clientCertificates,
            bool checkCertificateRevocation)
            => _inner.AuthenticateAsClientAsync(targetHost, clientCertificates, checkCertificateRevocation);

        public Task AuthenticateAsClientAsync(
            string targetHost,
            X509CertificateCollection? clientCertificates,
            SslProtocols enabledSslProtocols,
            bool checkCertificateRevocation)
            => _inner.AuthenticateAsClientAsync(targetHost, clientCertificates, enabledSslProtocols, checkCertificateRevocation);

        public Task AuthenticateAsClientAsync(
            SslClientAuthenticationOptions options,
            CancellationToken cancellationToken = default)
            => _inner.AuthenticateAsClientAsync(options, cancellationToken);

        public void AuthenticateAsServer(X509Certificate serverCertificate)
            => _inner.AuthenticateAsServer(serverCertificate);

        public void AuthenticateAsServer(
            X509Certificate serverCertificate,
            bool clientCertificateRequired,
            bool checkCertificateRevocation)
            => _inner.AuthenticateAsServer(serverCertificate, clientCertificateRequired, checkCertificateRevocation);

        public void AuthenticateAsServer(
            X509Certificate serverCertificate,
            bool clientCertificateRequired,
            SslProtocols enabledSslProtocols,
            bool checkCertificateRevocation)
            => _inner.AuthenticateAsServer(serverCertificate, clientCertificateRequired, enabledSslProtocols, checkCertificateRevocation);

        public void AuthenticateAsServer(SslServerAuthenticationOptions options)
            => _inner.AuthenticateAsServer(options);

        public Task AuthenticateAsServerAsync(
            X509Certificate serverCertificate,
            bool clientCertificateRequired,
            bool checkCertificateRevocation)
            => _inner.AuthenticateAsServerAsync(serverCertificate, clientCertificateRequired, checkCertificateRevocation);

        public Task AuthenticateAsServerAsync(
            X509Certificate serverCertificate,
            bool clientCertificateRequired,
            SslProtocols enabledSslProtocols,
            bool checkCertificateRevocation)
            => _inner.AuthenticateAsServerAsync(serverCertificate, clientCertificateRequired, enabledSslProtocols, checkCertificateRevocation);

        public Task AuthenticateAsServerAsync(
            SslServerAuthenticationOptions options,
            CancellationToken cancellationToken = default)
            => _inner.AuthenticateAsServerAsync(options, cancellationToken);

        public override bool CanRead => _inner.CanRead;
        public override bool CanSeek => _inner.CanSeek;
        public override bool CanWrite => _inner.CanWrite;
        public override bool CanTimeout => _inner.CanTimeout;
        public override long Length => _inner.Length;
        public override long Position { get => _inner.Position; set => _inner.Position = value; }
        public override int ReadTimeout { get => _inner.ReadTimeout; set => _inner.ReadTimeout = value; }
        public override int WriteTimeout { get => _inner.WriteTimeout; set => _inner.WriteTimeout = value; }

        public override void Flush() => _inner.Flush();
        public override Task FlushAsync(CancellationToken cancellationToken) => _inner.FlushAsync(cancellationToken);
        public override int Read(byte[] buffer, int offset, int count) => _inner.Read(buffer, offset, count);
        public override int Read(Span<byte> buffer) => _inner.Read(buffer);
        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default) => _inner.ReadAsync(buffer, cancellationToken);
        public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) => _inner.ReadAsync(buffer, offset, count, cancellationToken);
        public override void Write(byte[] buffer, int offset, int count) => _inner.Write(buffer, offset, count);
        public override void Write(ReadOnlySpan<byte> buffer) => _inner.Write(buffer);
        public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default) => _inner.WriteAsync(buffer, cancellationToken);
        public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) => _inner.WriteAsync(buffer, offset, count, cancellationToken);
        public override long Seek(long offset, SeekOrigin origin) => _inner.Seek(offset, origin);
        public override void SetLength(long value) => _inner.SetLength(value);
        public override void Close() => _inner.Close();
        protected override void Dispose(bool disposing) { if (disposing) _inner.Dispose(); base.Dispose(disposing); }
        public override ValueTask DisposeAsync() => _inner.DisposeAsync();
    }

}

