using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Options;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions
{

    internal sealed class AwsResourceGroupsTaggingManagerOptions : OptionsNodeBase
    {
        public const string SectionName = AwsConfigurationPaths.Root + ":ResourceGroupsTaggingManagerOptions";

        public bool Enabled { get; init; }
        public string? Region { get; init; }
        public string? Endpoint { get; init; }
        public bool AllowCustomEndpoint { get; init; }
        public IReadOnlySet<string> AllowedHosts { get; init; } =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            { "tagging.amazonaws.com", "resource-groups.amazonaws.com" };

        public IReadOnlyDictionary<string, string> RequiredTags { get; init; } =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        public bool EnforceTagsOnCreate { get; init; } = true;
        public IReadOnlyList<string> EnforcedResourceTypes { get; init; } = Array.Empty<string>();
        public AwsHealthCheckOptions HealthCheckOptions { get; init; } = new();
    }
}