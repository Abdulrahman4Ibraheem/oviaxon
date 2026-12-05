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

    internal enum GoogleAlertConditionType
    {
        Unspecified = 0,

        MetricThreshold = 1,

        MetricAbsence = 2,

        LogMatch = 3,

        MonitoringQueryLanguage = 4,

        PrometheusQueryLanguage = 5,

        Sql = 6
    }

}
