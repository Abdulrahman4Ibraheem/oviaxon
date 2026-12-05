#nullable enable

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using OVIAXON.Infrastructure.Configurations.Options.Cloud;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.AzureOptions
{
    public enum AzureCredentialSource
    {
        Default,
        Environment,
        ManagedIdentity,
        WorkloadIdentity,
        ClientSecret,
        ClientCertificate,
        ClientAssertion,
        Pipelines,
        DeviceCode,
        PowerShell,
        Cli,
        DeveloperCli,
        VisualStudio,
        VisualStudioCode,
        InteractiveBrowser
    }
}
