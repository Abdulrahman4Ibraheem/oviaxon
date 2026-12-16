// ================================================================================
// ================================= SECRET SERVICES ==============================
// ================================================================================

namespace OVIAXON.Infrastructure.Cloud
{
    internal record CloudCertificateResult<TCertificateName>(
    TCertificateName certificateName,
    byte[] RawCertificateData,
    DateTimeOffset? ExpiresOn,
    string? SubjectName);

}
