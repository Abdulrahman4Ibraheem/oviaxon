#nullable enable

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Buffers.Binary;
using System.Collections.Frozen;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Net;
using System.Net.Mail;
using System.Net.Sockets;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.GoogleOptions
{

    internal enum GoogleAlertConditionCombiner
    {
        /// <summary>
        /// No combiner is specified.
        /// Maps to Google: COMBINE_UNSPECIFIED.
        /// </summary>
        Unspecified = 0,

        /// <summary>
        /// All conditions must be satisfied simultaneously.
        /// The conditions may be satisfied on different resources.
        /// Maps to Google: AND.
        /// </summary>
        And = 1,

        /// <summary>
        /// At least one condition must be satisfied.
        /// Maps to Google: OR.
        /// </summary>
        Or = 2,

        /// <summary>
        /// All conditions must be satisfied simultaneously
        /// on at least one matching resource.
        /// Maps to Google: AND_WITH_MATCHING_RESOURCE.
        /// </summary>
        AndWithMatchingResource = 3
    }

}
