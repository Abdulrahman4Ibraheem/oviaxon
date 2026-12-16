using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Persistence
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="secrets"></param>
    internal sealed class MyService(GoogleSecretCache secrets)
    {
        public async Task<string> GetDbPasswordAsync(CancellationToken ct)
        {
            var id = new SecretId(CloudProvider.Google, $"projects/{"oviaxon.com"}/secrets/db-pass");
            ReadOnlyMemory<byte> bytes = await secrets.GetAsync(id, ct);
            return Encoding.UTF8.GetString(bytes.Span);   // لا تعدّل bytes ولا تحتفظ بها طويلاً
        }
    }
}
