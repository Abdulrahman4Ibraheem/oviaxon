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

    internal sealed class GoogleSqlTestOptions : OptionsNodeBase
    {
        public override string SectionKeyName => "SqlTestOptions";

        public GoogleSqlTestType Type { get; set; }
            = GoogleSqlTestType.Unspecified;

        public GoogleSqlRowCountTestOptions? SqlRowCountTestOptions { get; set; }

        public GoogleSqlBooleanTestOptions? SqlBooleanTestOptions { get; set; }

        protected override void InitializeChildren(string fullSectionName)
        {
            SqlRowCountTestOptions?.Initialize($"{fullSectionName}:{nameof(SqlRowCountTestOptions)}");
            SqlBooleanTestOptions?.Initialize($"{fullSectionName}:{nameof(SqlBooleanTestOptions)}");
        }
    }

}
