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

    internal sealed class GoogleVpcFlowLogOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "VpcFlowLogOptions";

        public bool Enabled { get; set; }
        /// <summary>Fraction, not percentage. Valid range is 0.0 through 1.0.</summary>
        public double SamplingRate { get; set; } = 0.5;
        public GoogleVpcFlowLogAggregationInterval AggregationInterval { get; set; } =
            GoogleVpcFlowLogAggregationInterval.Interval5Seconds;
    }

}
