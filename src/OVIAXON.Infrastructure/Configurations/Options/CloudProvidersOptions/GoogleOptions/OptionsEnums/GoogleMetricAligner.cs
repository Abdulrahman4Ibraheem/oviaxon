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

    internal enum GoogleMetricAligner
    {
        Unspecified = 0,

        None = 1,

        Delta = 2,

        Rate = 3,

        Interpolate = 4,

        NextOlder = 5,

        Min = 6,

        Max = 7,

        Mean = 8,

        Count = 9,

        Sum = 10,

        StandardDeviation = 11,

        CountTrue = 12,

        CountFalse = 13,

        FractionTrue = 14,

        Percentile99 = 15,

        Percentile95 = 16,

        Percentile50 = 17,

        Percentile05 = 18,

        PercentChange = 19
    }

}
