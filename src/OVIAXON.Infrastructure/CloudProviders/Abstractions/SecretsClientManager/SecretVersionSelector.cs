using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud
{
    /// <summary>
    /// 
    /// </summary>
    public abstract record SecretVersionSelector
    {
        /// <summary>
        /// 
        /// </summary>
        private SecretVersionSelector()
        {

        }

        /// <summary>
        /// 
        /// </summary>
        public sealed record Current : SecretVersionSelector
        {
            /// <summary>
            /// 
            /// </summary>
            public static readonly Current Instance = new();
        }

        /// <summary>
        /// 
        /// </summary>
        public sealed record Latest : SecretVersionSelector
        {
            /// <summary>
            /// 
            /// </summary>
            public static readonly Latest Instance = new();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="VersionId"></param>
        public sealed record ById(
            string VersionId) : SecretVersionSelector;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="Stage"></param>
        public sealed record ByStage(
            string Stage) : SecretVersionSelector;

    }




}
