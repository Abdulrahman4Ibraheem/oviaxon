namespace OVIAXON.Infrastructure.Configurations.Options.Cloud
{
    internal class EndpointOptions
    {
        public const string SectionName = "ServiceEndpointOptions";
        public bool Enabled { get; init; }
        public string? Uri { get; init; }
        public string? Endpoint { get; init; }
        public bool ValidateHttps { get; init; } = true;
        public bool AllowHttp { get; init; }
        public bool RequireHttps { get; init; } = true;
        public bool UseCustomEndpoint { get; init; }

    }

}