using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Services.Security.Password
{

    public interface IArgon2PepperProvider
    {
        ValueTask<Argon2PepperKey> GetCurrentKeyAsync(
            CancellationToken cancellationToken);

        ValueTask<byte[]?> GetSecretCopyAsync(
            ReadOnlyMemory<byte> keyId,
            CancellationToken cancellationToken);

    }

}
