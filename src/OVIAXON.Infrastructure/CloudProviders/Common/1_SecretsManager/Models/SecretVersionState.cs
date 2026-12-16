using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud
{
    /// <summary>
    /// 
    /// </summary>
    public enum SecretVersionState
    {
        /// <summary>
        /// 
        /// </summary>
        Unknown = 0,

        /// <summary>
        /// 
        /// </summary>
        Active,

        /// <summary>
        /// 
        /// </summary>
        Enabled,

        /// <summary>
        /// 
        /// </summary>
        Disabled,

        /// <summary>
        /// 
        /// </summary>
        ScheduledForDestruction,

        /// <summary>
        /// 
        /// </summary>
        Destroyed

    }
}
