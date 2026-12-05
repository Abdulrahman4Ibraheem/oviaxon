
namespace OVIAXON.Infrastructure.Cloud
{
    // ------------------------------------ RESOURCE KEY VERSION NAME HELPERS -----------------------------------


    /// <summary>
    /// Ultra-minimal shared helpers. Nothing provider-specific here.
    /// </summary>
    internal static class CommonResourceNamesValidators
    {
        /// <summary>Trims and rejects null/whitespace.</summary>
        public static string RequireNonBlank(ReadOnlySpan<char> value, string parameterName)
        {
            value = value.Trim();
            if (value.IsEmpty)
                throw new ArgumentException(
                    $"{parameterName} cannot be null, empty, or whitespace.",
                    parameterName);
            return value.ToString();
        }

        /// <summary>
        /// Requires an absolute HTTPS URI. Enforces https scheme and rejects
        /// userinfo, query, and fragment components.
        /// </summary>
        public static Uri RequireHttpsUri(string? value, string parameterName)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException($"{parameterName} cannot be null or empty.", parameterName);

            if (!Uri.TryCreate(value, UriKind.Absolute, out var uri))
                throw new ArgumentException($"{parameterName} '{value}' is not a valid absolute URI.", parameterName);

            if (!string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException($"{parameterName} must use the https scheme.", parameterName);

            if (uri.UserInfo.Length != 0 || uri.Query.Length != 0 || (uri.Fragment.Length != 0))
                throw new ArgumentException($"{parameterName} must not contain user info," +
                    $" query, or fragment.", parameterName);

            if (!uri.IsDefaultPort)
                throw new ArgumentException($"{parameterName} must not specify a port.", parameterName);

            if (!uri.AbsolutePath.Equals("/", StringComparison.Ordinal))
                throw new ArgumentException($"{parameterName} must not contain a path.", parameterName);

            return new UriBuilder(uri) { Path = string.Empty }.Query.Length == 0 ? uri : uri;

        }
        

    }

}
