using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud
{
    /// <summary>
    /// 
    /// </summary>
    public sealed record SecretMetadataUpdate
    {
        /// <summary>
        /// 
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// 
        /// </summary>
        public string? ContentType { get; init; }

        /// <summary>
        /// 
        /// </summary>
        public IReadOnlyDictionary<string, string>? Tags { get; init; }

        /// <summary>
        /// 
        /// </summary>
        public DateTimeOffset? ExpiresAt { get; init; }

        /// <summary>
        /// 
        /// </summary>
        public bool RemoveExpiration { get; init; }

        /// <summary>
        /// 
        /// </summary>
        public string? ETag { get; init; }

    }

}
