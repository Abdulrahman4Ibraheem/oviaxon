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

    internal sealed class GoogleSamplingOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "SamplingOptions";

        public bool ParentBased { get; set; } = true;
        public GoogleSamplingType RootSamplingType { get; set; } = GoogleSamplingType.TraceIdRatio;
        public double RootSamplingRatio { get; set; } = 0.1;
    }

}
