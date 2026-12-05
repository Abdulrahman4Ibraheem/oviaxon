using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Services.Security.Password
{

    public sealed record Argon2PepperKey(
        byte[] KeyId,
        byte[] Secret);

}
