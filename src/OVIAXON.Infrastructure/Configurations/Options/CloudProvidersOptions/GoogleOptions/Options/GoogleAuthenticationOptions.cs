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

    internal sealed class GoogleAuthenticationOptions : OptionsNodeBase
    {
        
        public const string SectionName = GoogleConfigurationPaths.Authentication;
        public override string SectionKeyName => "AuthenticationOptions";

        public GoogleCredentialSource Source { get; set; } = GoogleCredentialSource.ApplicationDefault;

        /// <summary>Credential acquisition timeout. null = Defaults.AcquisitionTimeout.</summary>
        public TimeSpan? AcquisitionTimeout { get; set; }   // كان AcquisitionTimeout

        public List<string> Scopes { get; set; } = [];
        public bool CreateScopedCredentialsWhenRequired { get; set; } = true;
        public GoogleRetryOptions CredentialRetryOptions { get; set; } = new();
        public bool CacheCredentialInstance { get; set; } = true;

        /// <summary>Refresh the token this long before expiry. null = library default.</summary>
        public TimeSpan? RefreshAhead { get; set; } = TimeSpan.FromMinutes(5);

        /// <summary>Last-resort universe domain (after ClientOptions and Defaults). Must match the credential's universe.</summary>
        public string? UniverseDomainOverride { get; set; }

        public GoogleServiceAccountOptions ServiceAccountOptions { get; set; } = new();
        public GoogleExternalAccountOptions ExternalAccountOptions { get; set; } = new();
        public GoogleExternalAccountAuthorizedUserOptions ExternalAccountAuthorizedUserOptions { get; set; } = new();
        public GoogleImpersonatedServiceAccountOptions ImpersonatedServiceAccountOptions { get; set; } = new();
        public GoogleAuthorizedUserOptions AuthorizedUserOptions { get; set; } = new();
        public GoogleComputeEngineOptions ComputeEngineOptions { get; set; } = new();
        public GoogleAccessTokenOptions AccessTokenOptions { get; set; } = new();
        public GoogleDomainWideDelegationOptions DomainWideDelegationOptions { get; set; } = new();

        protected override void InitializeChildren(string fullSectionName)
        {
            CredentialRetryOptions.Initialize($"{fullSectionName}:{nameof(CredentialRetryOptions)}");
            ServiceAccountOptions.Initialize($"{fullSectionName}:{nameof(ServiceAccountOptions)}");
            ExternalAccountOptions.Initialize($"{fullSectionName}:{nameof(ExternalAccountOptions)}");
            ExternalAccountAuthorizedUserOptions.Initialize($"{fullSectionName}:{nameof(ExternalAccountAuthorizedUserOptions)}");
            ImpersonatedServiceAccountOptions.Initialize($"{fullSectionName}:{nameof(ImpersonatedServiceAccountOptions)}");
            AuthorizedUserOptions.Initialize($"{fullSectionName}:{nameof(AuthorizedUserOptions)}");
            ComputeEngineOptions.Initialize($"{fullSectionName}:{nameof(ComputeEngineOptions)}");
            AccessTokenOptions.Initialize($"{fullSectionName}:{nameof(AccessTokenOptions)}");
            DomainWideDelegationOptions.Initialize($"{fullSectionName}:{nameof(DomainWideDelegationOptions)}");
        }

    }

}
