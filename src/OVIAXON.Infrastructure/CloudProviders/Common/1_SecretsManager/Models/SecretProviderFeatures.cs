using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud
{

    /// <summary>
    /// 
    /// </summary>
    [Flags]
    public enum SecretProviderFeatures : ulong
    {
        /// <summary>
        /// 
        /// </summary>
        None = 0,


        /// <summary>
        /// 
        /// </summary>
        EmptySecretContainer = 1UL << 0,


        /// <summary>
        /// 
        /// </summary>
        SecretRecovery = 1UL << 1,


        /// <summary>
        /// 
        /// </summary>
        SecretPurge = 1UL << 2,


        /// <summary>
        /// 
        /// </summary>
        BackupRestore = 1UL << 3,


        /// <summary>
        /// 
        /// </summary>
        VersionEnableDisable = 1UL << 4,

        /// <summary>
        /// 
        /// </summary>
        VersionDestroy = 1UL << 5,

        /// <summary>
        /// 
        /// </summary>
        DelayedVersionDestroyRecovery = 1UL << 6,

        /// <summary>
        /// 
        /// </summary>
        VersionStages = 1UL << 7,

        /// <summary>
        /// 
        /// </summary>
        NativeBatchRead = 1UL << 8,

        /// <summary>
        /// 
        /// </summary>
        ResourcePolicy = 1UL << 9,

        /// <summary>
        /// 
        /// </summary>
        SecretLevelIam = 1UL << 10,

        /// <summary>
        /// 
        /// </summary>
        SecretRotation = 1UL << 11,

        /// <summary>
        /// 
        /// </summary>
        ManagedRotation = 1UL << 12,

        /// <summary>
        /// 
        /// </summary>
        RegionReplication = 1UL << 13,

        /// <summary>
        /// 
        /// </summary>
        CustomerManagedEncryption = 1UL << 14,

        /// <summary>
        /// 
        /// </summary>
        SecretExpiration = 1UL << 15

    }
}
