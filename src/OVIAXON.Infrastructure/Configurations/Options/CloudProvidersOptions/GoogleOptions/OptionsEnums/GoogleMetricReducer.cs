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

    internal enum GoogleMetricReducer
    {
        Unspecified = 0,

        None = 1,

        Mean = 2,

        Min = 3,

        Max = 4,

        Sum = 5,

        StandardDeviation = 6,

        Count = 7,

        CountTrue = 8,

        CountFalse = 9,

        FractionTrue = 10,

        Percentile99 = 11,

        Percentile95 = 12,

        Percentile50 = 13,

        Percentile05 = 14
    }

}
