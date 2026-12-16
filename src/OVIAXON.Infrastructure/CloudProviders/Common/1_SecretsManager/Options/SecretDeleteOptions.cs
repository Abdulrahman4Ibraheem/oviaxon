using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="Mode"></param>
    /// <param name="RecoveryWindow"></param>
    /// <param name="ETag"></param>
    public sealed record SecretDeleteOptions(
        SecretDeletionMode Mode,
        TimeSpan? RecoveryWindow = null,
        string? ETag = null);

}
