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

    internal sealed class GoogleBatchOverrideOptions : OptionsNodeBase
    {

        public override string SectionKeyName => "BatchOverrideOptions";

        public int? MaxBatchSize { get; set; }
        public int? MaxBatchConcurrency { get; set; }
    }

}
