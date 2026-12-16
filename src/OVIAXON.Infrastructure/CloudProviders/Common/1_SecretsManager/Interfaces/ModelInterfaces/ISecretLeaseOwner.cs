using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Cloud
{

    /// <summary>Owner of a leased secret buffer. Implemented by providers; not for application code.</summary>
    public interface ISecretLeaseOwner
    {
        /// <summary>
        /// 
        /// </summary>
        ReadOnlySpan<byte> Span { get; }

        /// <summary>
        /// 
        /// </summary>
        void Release();
    }

}
