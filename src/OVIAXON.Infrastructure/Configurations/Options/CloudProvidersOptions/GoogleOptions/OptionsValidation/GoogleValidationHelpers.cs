using System.Net.Mail;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.GoogleOptions
{

    internal static partial class GoogleValidationHelpers
    {

        // C# Source Generator للـ Regex
        [GeneratedRegex("^[a-z][a-z0-9-]{4,28}[a-z0-9]$", RegexOptions.CultureInvariant)]
        private static partial Regex ProjectIdRegex();


        [GeneratedRegex("^[a-z]+(?:-[a-z0-9]+){1,3}$", RegexOptions.CultureInvariant)]
        private static partial Regex RegionRegex();


        [GeneratedRegex("^[a-z]+(?:-[a-z0-9]+){2,4}$", RegexOptions.CultureInvariant)]
        private static partial Regex ZoneRegex();


        [GeneratedRegex("^[a-z0-9][a-z0-9-]{4,28}[a-z0-9]@(?:[a-z0-9-]+\\.)*gserviceaccount\\.com$", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase)]
        private static partial Regex ServiceAccountRegex();


        [GeneratedRegex("^[a-z][a-z0-9_-]{0,62}$", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase)]
        private static partial Regex LabelKeyRegex();


        [GeneratedRegex("^[A-Za-z0-9._-]+$", RegexOptions.CultureInvariant)]
        private static partial Regex IdentifierRegex();




        public static void Require(string? value, string path, GoogleValidationCollector report)
        {
            if (string.IsNullOrWhiteSpace(value))
                report.Error(path, $"{path} is required.");
        }

        public static void ValidateEnum<T>(T value, string path, GoogleValidationCollector report)
        where T : struct, System.Enum
        {
            if (!System.Enum.IsDefined(value))
                report.Error(path, $"Unsupported enum result '{value}'.");
        }

        public static void ValidateEnum<T>(T? value, string path, GoogleValidationCollector report, bool allowNull = false)
            where T : struct, System.Enum
        {
            if (value is null)
            {
                if (!allowNull)
                    report.Error(path, "Value cannot be null.");
                return;
            }

            if (!System.Enum.IsDefined(value.Value))
                report.Error(path, $"Unsupported enum result '{value}'.");
        }

        public static void ValidateRequiredLength(string? value, int min, int max, string path, GoogleValidationCollector report)
        {
            if (string.IsNullOrWhiteSpace(value))
                return;
            if (value.Length < min || value.Length > max)
                report.Error(path, $"Value length must be between {min} and {max} characters.");
        }

        public static void ValidateNonEmpty(string? value, string path, GoogleValidationCollector report)
        {
            if (string.IsNullOrWhiteSpace(value))
                report.Error(path, "Value is required.");
        }

        public static void ValidateProjectReference(string? value, string path, GoogleValidationCollector report, bool required = false)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                if (required)
                    report.Error(path, "Project ID is required.");
                return;
            }
            if (!ProjectIdRegex().IsMatch(value))
                report.Error(path, "Invalid Google Cloud project ID format.");
        }

        public static void ValidateRegion(string? value, string path, GoogleValidationCollector report, bool required = false)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                if (required)
                    report.Error(path, "Region is required.");
                return;
            }
            if (!RegionRegex().IsMatch(value))
                report.Error(path, "Invalid region identifier format.");
        }

        public static void ValidateZone(string? value, string path, GoogleValidationCollector report, bool required)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                if (required)
                    report.Error(path, "Zone is required.");
                return;
            }
            if (!ZoneRegex().IsMatch(value))
                report.Error(path, "Invalid zone identifier format.");
        }

        public static void ValidateRegions(IEnumerable<string> values, string path, GoogleValidationCollector report)
        {
            foreach (string value in values)
                ValidateRegion(value, path, report, required: true);
        }

        public static void ValidateLocation(string? value, string path, GoogleValidationCollector report)
        {
            if (!string.IsNullOrWhiteSpace(value) && (value.Length > 100 || value.Any(char.IsWhiteSpace)))
                report.Error(path, "Invalid location identifier.");
        }

        public static void ValidateUniverseDomain(string? value, string path, GoogleValidationCollector report)
        {
            if (!string.IsNullOrWhiteSpace(value) && !GoogleHostMatcher.IsValidHostname(value))
                report.Error(path, "Universe domain must be a valid hostname.");
        }

        public static void ValidateScopes(IEnumerable<string> values, string path, GoogleValidationCollector report, bool required = false)
        {
            string[] scopes = values.Where(static s => !string.IsNullOrWhiteSpace(s)).Select(static s => s.Trim()).Distinct(StringComparer.Ordinal).ToArray();
            if (required && scopes.Length == 0)
                report.Error(path, "At least one scope is required.");
            for (int index = 0; index < scopes.Length; index++)
                if (scopes[index].Length > 2048)
                    report.Error($"{path}[{index}]", "Scope is too long.");
        }

        public static void ValidateServiceAccountEmail(string? value, string path, GoogleValidationCollector report, bool required)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                if (required)
                    report.Error(path, "Service-account email is required.");
                return;
            }
            if (!ServiceAccountRegex().IsMatch(value))
                report.Error(path, "Invalid Google service-account email.");
        }

        public static void ValidateServiceAccountEmails(IEnumerable<string> values, string path, GoogleValidationCollector report)
        {
            foreach (string value in values)
                ValidateServiceAccountEmail(value, path, report, required: true);
        }

        public static void ValidateEmail(string? value, string path, GoogleValidationCollector report, bool required)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                if (required)
                    report.Error(path, "Email is required.");
                return;
            }
            try
            {
                MailAddress address = new(value);
                if (!string.Equals(address.Address, value, StringComparison.OrdinalIgnoreCase))
                    report.Error(path, "Invalid email address.");
            }
            catch (FormatException)
            {
                report.Error(path, "Invalid email address.");
            }
        }

        public static void ValidateDigits(string? value, string path, GoogleValidationCollector report, bool required)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                if (required)
                    report.Error(path, "Numeric resource ID is required.");
                return;
            }
            if (value.Any(static c => !char.IsDigit(c)))
                report.Error(path, "Value must contain digits only.");
        }

        public static void ValidateTimeout(TimeSpan? value, string path, GoogleValidationCollector report, bool allowNull = false)
        {
            if (value is null)
            {
                if (!allowNull)
                    report.Error(path, "Value is required.");
                return;
            }

            if (value <= TimeSpan.Zero)
                report.Error(path, "Timeout must be positive.");
        }

        public static void ValidatePositive(TimeSpan? value, string path, GoogleValidationCollector report, bool allowNull = false)
        {
            if (value is null)
            {
                if (!allowNull)
                    report.Error(path, "Value is required.");
                return;
            }

            if (value.Value <= TimeSpan.Zero)
                report.Error(path, "Value must be positive.");

        }

        public static void ValidatePositive(int value, string path, GoogleValidationCollector report)
        {
            if (value <= 0)
                report.Error(path, "Value must be positive.");
        }

        public static void ValidatePositive(long value, string path, GoogleValidationCollector report)
        {
            if (value <= 0L)
                report.Error(path, "Value must be positive.");
        }

        public static void ValidatePositive(double value, string path, GoogleValidationCollector report)
        {
            if (value <= 0D)
                report.Error(path, "Value must be positive.");
        }

        public static void ValidateRange<T>(T? value, T min, T max, string path, GoogleValidationCollector report, bool allowNull = false)
            where T : struct, IComparable<T>
        {
            if (!value.HasValue && allowNull)
                return;
            if (!value.HasValue)
            {
                report.Error(path, "Value is required.");
                return;
            }
            if (value.Value.CompareTo(min) < 0 || value.Value.CompareTo(max) > 0)
                report.Error(path, $"Value must be between {min} and {max}.");
        }

        public static void ValidateCaching(GoogleCachingOptions? o, string path, GoogleValidationCollector report)
        {
            if (o is null)
                return;
            ValidatePositive(o.DefaultTtl, path + ":DefaultTtl", report, allowNull: true);
            ValidateRange(o.MaxEntries, 1, 100000000, path + ":MaxEntries", report, allowNull: true);
            ValidatePositive(o.AbsoluteExpiration, path + ":AbsoluteExpiration", report, allowNull: true);
        }

        public static void ValidateHostOnly(string? value, string path, GoogleValidationCollector report)
        {
            if (string.IsNullOrWhiteSpace(value)) return;
            if (value.Contains("://", StringComparison.Ordinal) ||
                value.Contains('/', StringComparison.Ordinal) ||
                value.Contains('?', StringComparison.Ordinal) ||
                value.Contains('#', StringComparison.Ordinal))
                report.Error(path, $"{path} must be a host only (no scheme, path, or query).");
        }

        public static void ValidateLabels(Dictionary<string, string> labels, string path, GoogleValidationCollector report)
        {
            foreach (KeyValuePair<string, string> pair in labels)
            {
                if (!LabelKeyRegex().IsMatch(pair.Key))
                    report.Error(path, $"Invalid label/attribute key '{pair.Key}'.");
                if (pair.Value is null || pair.Value.Length > 256)
                    report.Error(path, $"Label/attribute result for '{pair.Key}' is invalid.");
            }
        }

        public static void ValidateStrings(IEnumerable<string> values, string path, GoogleValidationCollector report, bool allowEmpty)
        {
            foreach (string value in values)
                if (!allowEmpty && string.IsNullOrWhiteSpace(value))
                    report.Error(path, "Collection contains an empty result.");
        }

        public static bool IsHttpHeaderName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;
            foreach (char c in name)
            {
                if (!(char.IsLetterOrDigit(c) || "!#$%&'*+-.^_`|~".Contains(c)))
                    return false;
            }
            return true;
        }

        public static void ValidateCredentialFilePolicy(GoogleCredentialFileSecurityOptions policy, string path, GoogleValidationCollector report)
        {
            if (policy.MaxFileSizeBytes is <= 0)
                report.Error(path + ":MaxFileSizeBytes", "MaxFileSizeBytes must be positive when specified.", true);
            foreach (string directory in policy.AllowedDirectories)
            {
                if (string.IsNullOrWhiteSpace(directory) || !Path.IsPathRooted(directory))
                    report.Error(path + ":AllowedDirectories", "Allowed directory paths must be absolute.", true);
            }
        }

        public static bool IsPathWithinDirectory(string fullPath, string directory)
        {
            if (string.IsNullOrWhiteSpace(fullPath) || string.IsNullOrWhiteSpace(directory))
                return false;

            try
            {
                string full = Path.GetFullPath(fullPath);
                string root = Path.GetFullPath(directory);

                // حساب المسار النسبي بين الجذر والملف
                string relative = Path.GetRelativePath(root, full);

                // إذا كان المسار لا يبدأ بـ ".." ولا يساوي ".." ولا يحتوي على مسار جذري مختلف
                return relative != ".."
                    && !relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal)
                    && !relative.StartsWith(".." + Path.AltDirectorySeparatorChar, StringComparison.Ordinal)
                    && !Path.IsPathRooted(relative);
            }
            catch
            {
                return false;
            }
        }

        public static bool HasReparsePointInPath(string fullPath)
        {
            try
            {
                string? current = Path.GetPathRoot(fullPath);
                if (string.IsNullOrWhiteSpace(current))
                    return true;

                string relative = fullPath[current.Length..];
                foreach (string segment in relative.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar, StringSplitOptions.RemoveEmptyEntries))
                {
                    current = Path.Combine(current, segment);
                    if (File.Exists(current) || System.IO.Directory.Exists(current))
                    {
                        FileAttributes attributes = File.GetAttributes(current);
                        if ((attributes & FileAttributes.ReparsePoint) != 0)
                            return true;
                    }
                    else
                    {
                        break;
                    }
                }
                return false;
            }
            catch
            {
                return true; // SecurityOptions-sensitive path evaluation fails closed.
            }
        }

        public static bool HasOwnerOnlyUnixPermissions(string path)
        {
            if (OperatingSystem.IsWindows())
                return false;
            UnixFileMode mode = File.GetUnixFileMode(path);
            UnixFileMode groupOrOtherWrite = UnixFileMode.GroupWrite | UnixFileMode.OtherWrite;
            return (mode & groupOrOtherWrite) == 0;
        }

        public static void ValidateRequiredIdentifier(string? value, string path, GoogleValidationCollector report)
        {
            if (string.IsNullOrWhiteSpace(value))
                return;
            if (value.Length > 255 || !IdentifierRegex().IsMatch(value))
                report.Error(path, "Identifier contains unsupported characters.");
        }

        public static void ValidateHttpsUri(string? value, string path, GoogleValidationCollector report)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                report.Error(path, $"{path} is required.");
                return;
            }
            if (!Uri.TryCreate(value, UriKind.Absolute, out var uri))
            {
                report.Error(path, $"{path} must be an absolute URI.");
                return;
            }
            if (!string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
                report.Error(path, $"{path} must use HTTPS.");
        }

        public static bool IsAudienceShapeValid(string audience, GoogleExternalAccountKind kind)
        {
            return kind switch
            {
                GoogleExternalAccountKind.Workload => audience.Contains("workloadIdentityPools", StringComparison.Ordinal),
                GoogleExternalAccountKind.Workforce => audience.Contains("workforcePools", StringComparison.Ordinal),
                _ => false
            };
        }

        public static void RequireConfiguredReference(SecretReferenceOptions? reference, string path, GoogleValidationCollector report)
        {
            if (reference is null || (reference.Required && string.IsNullOrWhiteSpace(reference.Reference)))
                report.Error(path, $"{path}:Reference is required.");
        }

        public static void RequireOptionalReference(SecretReferenceOptions? reference, string path, GoogleValidationCollector report)
        {
            if (reference is null)
                return;
            if (reference.Required && string.IsNullOrWhiteSpace(reference.Reference))
                report.Error(path, $"{path}:Reference is required when Required = true.");
        }

        public static void ValidateNonNegative(TimeSpan? value, string path, GoogleValidationCollector report, bool allowNull = false)
        {

            if (value is null)
            {
                if (!allowNull)
                    report.Error(path, "Value is required.");
                return;
            }

            if (value < TimeSpan.Zero)
                report.Error(path, $"{path} cannot be negative.");
        }

        public static bool IsServiceAccountEmail(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;
            if (!value.Contains('@', StringComparison.Ordinal))
                return false;
            return MailAddress.TryCreate(value, out _);
        }

        public static bool IsSafeHeaderName(string name, IReadOnlySet<string> sensitive)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;
            if (name.StartsWith(':'))
                return false; // HTTP/2 pseudo-headers
            return !sensitive.Contains(name);
        }

    }

}
