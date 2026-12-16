// ================================================================================
// ================================= SECRET SERVICES ==============================
// ================================================================================

namespace OVIAXON.Infrastructure.Cloud
{

    internal readonly record struct CertificateResult
    {
        public bool IsSuccess { get; }
        public X509Certificate2? Certificate { get; }
        public Exception? Error { get; }
        public DateTimeOffset RetrievedAt { get; }

        private CertificateResult(bool ok, X509Certificate2? cert, Exception? error)
        { IsSuccess = ok; Certificate = cert; Error = error; RetrievedAt = DateTimeOffset.UtcNow; }

        public CertificateResult(X509Certificate2? cert) : this(true, cert, null) { }
        public CertificateResult(Exception error) : this(false, null, error) { }
    }

}
