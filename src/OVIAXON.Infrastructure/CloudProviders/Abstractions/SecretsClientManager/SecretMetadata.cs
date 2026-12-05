using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud
{

    /// <summary>
    /// 
    /// </summary>
    public sealed record SecretMetadata
    {
        /// <summary>
        /// 
        /// </summary>
        public required SecretId Id { get; init; }

        /// <summary>
        /// 
        /// </summary>
        public required string Name { get; init; }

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
        public DateTimeOffset? CreatedAt { get; init; }

        /// <summary>
        /// 
        /// </summary>
        public DateTimeOffset? UpdatedAt { get; init; }

        /// <summary>
        /// 
        /// </summary>
        public DateTimeOffset? ExpiresAt { get; init; }

        /// <summary>
        /// 
        /// </summary>
        public string? ETag { get; init; }

        // 🚀 إصلاح تخصيص الذاكرة: استخدام FrozenDictionary.Empty بدلاً من new Dictionary

        /// <summary>
        /// 
        /// </summary>
        public IReadOnlyDictionary<string, string> Tags { get; init; }
            = FrozenDictionary<string, string>.Empty;
    }


}
