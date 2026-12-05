using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AzureOptions
{
    internal sealed class AzureAdditionalQueryParameterOptions
    {
        public string Value { get; init; } = string.Empty;
        public bool IncludeInCacheKey { get; init; }
    }

}
