using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud
{

    /// <summary>
    /// 
    /// </summary>
    public sealed record SecretCreateRequest
    {
        /// <summary>
        /// 
        /// </summary>
        public required string Name { get; init; }


        /// <summary>
        /// 
        /// </summary>

        public required ReadOnlyMemory<byte> InitialValue { get; init; }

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
        public IReadOnlyDictionary<string, string> Tags { get; init; }
            = new Dictionary<string, string>();

    }

}
