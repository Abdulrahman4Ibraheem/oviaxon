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

    internal sealed class GoogleSecurityCommandCenterManagerOptions : GoogleServiceOptionsBase
    {
        public const string SectionName = GoogleConfigurationPaths.SecurityCommandCenterManager;

        public override string SectionKeyName => "SecurityCommandCenterManagerOptions";

        public string? OrganizationId { get; set; }
        public string? FolderId { get; set; }
        public GoogleSccContinuousExportOptions SccContinuousExportOptions { get; set; } = new();
        public GoogleSccModuleOptions SccModuleOptions { get; set; } = new();

        protected override void InitializeChildren(string fullSectionName)
        {
            base.InitializeChildren(fullSectionName);
            SccContinuousExportOptions.Initialize($"{fullSectionName}:{nameof(SccContinuousExportOptions)}");
            SccModuleOptions.Initialize($"{fullSectionName}:{nameof(SccModuleOptions)}");
        }
    }

}
