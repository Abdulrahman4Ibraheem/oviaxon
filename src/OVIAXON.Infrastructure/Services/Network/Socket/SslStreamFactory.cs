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
    /// <summary>Factory for TLS streams. Certificate validation is never replaced with an insecure default.</summary>
    internal sealed class SslStreamFactory
    {
        public SslStream Create(Stream innerStream)
            => new(innerStream);

        public SslStream Create(Stream innerStream, bool leaveInnerStreamOpen)
            => new(innerStream, leaveInnerStreamOpen);

        public SslStream Create(Stream innerStream, bool leaveInnerStreamOpen, RemoteCertificateValidationCallback validationCallback)
            => new(innerStream, leaveInnerStreamOpen, validationCallback);

        public SslStream Create(
            Stream innerStream,
            bool leaveInnerStreamOpen,
            RemoteCertificateValidationCallback? validationCallback,
            LocalCertificateSelectionCallback? selectionCallback)
            => new(innerStream, leaveInnerStreamOpen, validationCallback, selectionCallback);

        public SslStream Create(
            Stream innerStream,
            bool leaveInnerStreamOpen,
            RemoteCertificateValidationCallback? validationCallback,
            LocalCertificateSelectionCallback? selectionCallback,
            EncryptionPolicy encryptionPolicy)
            => new(innerStream, leaveInnerStreamOpen, validationCallback, selectionCallback, encryptionPolicy);

        public SslStream Wrap(global::System.Net.Security.SslStream stream) => SslStream.Wrap(stream);
    }

}


