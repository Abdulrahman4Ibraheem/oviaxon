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

    internal sealed class GoogleSqlScheduleOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "SqlScheduleOptions";

        public GoogleSqlScheduleType Type { get; set; }
            = GoogleSqlScheduleType.Unspecified;

        public GoogleSqlMinutesScheduleOptions? SqlMinutesScheduleOptions { get; set; }

        public GoogleSqlHourlyScheduleOptions? SqlHourlyScheduleOptions { get; set; }

        public GoogleSqlDailyScheduleOptions? SqlDailyScheduleOptions { get; set; }

        protected override void InitializeChildren(string fullSectionName)
        {
            SqlMinutesScheduleOptions?.Initialize($"{fullSectionName}:{nameof(SqlMinutesScheduleOptions)}");
            SqlHourlyScheduleOptions?.Initialize($"{fullSectionName}:{nameof(SqlHourlyScheduleOptions)}");
            SqlDailyScheduleOptions?.Initialize($"{fullSectionName}:{nameof(SqlDailyScheduleOptions)}");
        }
    }

}
