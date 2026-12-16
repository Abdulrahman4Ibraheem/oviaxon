using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud
{

    /// <summary>
    /// 
    /// </summary>
    public sealed record SecretVersionMetadata
    {
        /// <summary>
        /// 
        /// </summary>
        public required SecretVersionReference Reference { get; init; }

        /// <summary>
        /// 
        /// </summary>
        public SecretVersionState State { get; init; }

        /// <summary>
        /// 
        /// </summary>
        public DateTimeOffset? CreatedAt { get; init; }

        /// <summary>
        /// 
        /// </summary>
        public DateTimeOffset? ScheduledDestroyAt { get; init; }

        /// <summary>
        /// 
        /// </summary>
        public string? ETag { get; init; }
    }

}
