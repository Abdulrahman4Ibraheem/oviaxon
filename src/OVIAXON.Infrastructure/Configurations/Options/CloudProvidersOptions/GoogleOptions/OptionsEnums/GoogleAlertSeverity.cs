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

    internal enum GoogleAlertSeverity
    {
        /// <summary>
        /// No severity is specified.
        /// Maps to Google: SEVERITY_UNSPECIFIED.
        /// </summary>
        Unspecified = 0,

        /// <summary>
        /// Highest severity level.
        /// Intended for problems that could cause significant damage or downtime.
        /// Maps to Google: CRITICAL.
        /// </summary>
        Critical = 1,

        /// <summary>
        /// Medium severity level.
        /// Intended for problems that could cause minor damage or downtime.
        /// Maps to Google: ERROR.
        /// </summary>
        Error = 2,

        /// <summary>
        /// Lowest severity level.
        /// Intended for problems that are not currently causing damage or downtime
        /// but could potentially lead to a problem in the future.
        /// Maps to Google: WARNING.
        /// </summary>
        Warning = 3
    }

}
