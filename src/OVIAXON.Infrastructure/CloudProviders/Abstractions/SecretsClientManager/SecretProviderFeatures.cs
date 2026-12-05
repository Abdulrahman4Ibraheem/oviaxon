using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud
{

    [Flags]
    public enum SecretProviderFeatures : ulong
    {
        None = 0,

        EmptySecretContainer = 1UL << 0,

        SecretRecovery = 1UL << 1,

        SecretPurge = 1UL << 2,

        BackupRestore = 1UL << 3,

        VersionEnableDisable = 1UL << 4,

        VersionDestroy = 1UL << 5,

        DelayedVersionDestroyRecovery = 1UL << 6,

        VersionStages = 1UL << 7,

        NativeBatchRead = 1UL << 8,

        ResourcePolicy = 1UL << 9,

        SecretLevelIam = 1UL << 10,

        SecretRotation = 1UL << 11,

        ManagedRotation = 1UL << 12,

        RegionReplication = 1UL << 13,

        CustomerManagedEncryption = 1UL << 14,

        SecretExpiration = 1UL << 15

    }
}
