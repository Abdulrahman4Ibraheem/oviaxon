using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Services.Security.Password
{

    internal sealed record ParsedArgon2Phc(
        byte Version,
        int MemoryCostKiB,
        int TimeCost,
        int Parallelism,
        byte[] Salt,
        byte[] Hash,
        byte[]? KeyId,
        byte[]? AssociatedData);

}
