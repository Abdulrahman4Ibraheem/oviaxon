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

    internal enum GoogleUptimeMonitoredResourceType
    {
        Unspecified = 0,

        UptimeUrl = 1,

        GceInstance = 2,

        GaeApp = 3,

        AwsEc2Instance = 4,

        AwsElbLoadBalancer = 5,

        K8sService = 6,

        ServiceDirectoryService = 7,

        CloudRunRevision = 8
    }

}
