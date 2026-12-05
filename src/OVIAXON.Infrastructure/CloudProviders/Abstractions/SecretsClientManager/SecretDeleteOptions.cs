using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud
{
    public sealed record SecretDeleteOptions(
        SecretDeletionMode Mode,
        TimeSpan? RecoveryWindow = null,
        string? ETag = null);
}
