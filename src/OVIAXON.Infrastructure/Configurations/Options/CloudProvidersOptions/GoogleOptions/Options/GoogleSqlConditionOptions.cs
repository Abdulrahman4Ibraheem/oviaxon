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

    internal sealed class GoogleSqlConditionOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "SqlConditionOptions";

        public string Query { get; set; } = string.Empty;

        public GoogleSqlScheduleOptions SqlScheduleOptions { get; set; } = new();

        public GoogleSqlTestOptions SqlTestOptions { get; set; } = new();

        protected override void InitializeChildren(string fullSectionName)
        {
            SqlScheduleOptions.Initialize($"{fullSectionName}:{nameof(SqlScheduleOptions)}");
            SqlTestOptions.Initialize($"{fullSectionName}:{nameof(SqlTestOptions)}");
        }
    }

}
