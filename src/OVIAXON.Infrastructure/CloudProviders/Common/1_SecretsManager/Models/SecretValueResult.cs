using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud
{
    /// <summary>
    /// 
    /// </summary>
    public sealed record SecretValueResult
    {
        /// <summary>
        /// 
        /// </summary>
        public required SecretId SecretId { get; init; }

        /// <summary>
        /// 
        /// </summary>
        public required SecretVersionReference Version { get; init; }

        /// <summary>
        /// 
        /// </summary>
        public required ReadOnlyMemory<byte> Value { get; init; }


        /// <summary>
        /// It is 'NULL' in Google in order to perforn an optional reading to 'METADATA'
        /// </summary>
        public string? ContentType { get; init; }

        /// <summary>
        /// It is 'NULL' in Google in order to perforn an optional reading to 'METADATA'
        /// </summary>
        public DateTimeOffset? CreatedAt { get; init; }
    }
}
