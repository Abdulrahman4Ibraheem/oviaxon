using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Security.Secrets
{
    internal interface ISecretCacheInvalidator
    {
        /// <summary>Evicts the cached value of one secret reference (e.g. after a credential rotation).</summary>
        void Invalidate(string reference);
    }

}
