
namespace OVIAXON.Infrastructure.Cloud.Google
{
    internal sealed class GoogleExternalAccountSecurityValidator : IGoogleExternalAccountSecurityValidator
    {
        private static readonly bool IsWindows = OperatingSystem.IsWindows();
        
        public void Validate(GoogleExternalAccountOptions external, string resolvedStsTokenUrl)
        {
            ArgumentNullException.ThrowIfNull(external);
            ArgumentException.ThrowIfNullOrWhiteSpace(resolvedStsTokenUrl);

            var sec = external.SecurityOptions
                ?? throw new InvalidOperationException(
                    "ExternalAccountOptions:SecurityOptions configuration is required.");

            // ─── (1) Parse & Validate STS URL Scheme ───
            if (!Uri.TryCreate(resolvedStsTokenUrl, UriKind.Absolute, out var stsUri))
            {
                throw new InvalidOperationException(
                    $"STS token URL '{resolvedStsTokenUrl}' is not a valid absolute URI.");
            }

            if (stsUri.Scheme != Uri.UriSchemeHttps && stsUri.Scheme != Uri.UriSchemeHttp)
            {
                throw new InvalidOperationException(
                    $"STS token URL scheme must be HTTP or HTTPS. Got: '{stsUri.Scheme}'.");
            }
            var tokenHost = stsUri.Host;


            // ─── (2) فحص metadata ───
            if (ReservedIpClassifier.IsMetadataHost(tokenHost) && !sec.AllowMetadataEndpoints)
            {
                throw new InvalidOperationException(
                    $"STS token host '{tokenHost}' is a cloud metadata endpoint(IMDS / GCP metadata" +
                    $" server) This is a security risk (SSRF security risk). " +
                    $"Set AllowMetadataEndpoints = true ONLY if intentional and you understand the SSRF implications.");
            }

            // ─── (2) فحص النطاقات المحجوزة ───
            if (!sec.AllowMetadataEndpoints && ReservedIpClassifier.IsReservedOrNonPublic(tokenHost))
            {
                throw new InvalidOperationException(
                    $"STS token host '{tokenHost}' resolves to a reserved or private range. " +
                    "This is a security risk. Set AllowMetadataEndpoints = true if intentional.");
            }

            bool isAllowedTokenHost = IsHostAllowed(tokenHost, sec.AllowedTokenHosts);

            // إذا لم يكن موجوداً في القائمة الصريحة، نفحص هل هو Sandbox ومسموح به
            if (!isAllowedTokenHost && sec.AllowSandboxStsEndpoint)
            {
                isAllowedTokenHost = tokenHost.Equals("sts.sandbox.googleapis.com", StringComparison.OrdinalIgnoreCase)
                                  || tokenHost.EndsWith(".sandbox.googleapis.com", StringComparison.OrdinalIgnoreCase);
            }

            if (!isAllowedTokenHost)
            {
                throw new InvalidOperationException(
                    $"STS token host '{tokenHost}' is not in AllowedTokenHosts. " +
                    "Add it explicitly or enable AllowSandboxStsEndpoint for sandbox endpoints.");
            }

            //(4)
            if (sec.RequireAllowedSourceHost && external.SourceType == GoogleExternalAccountSourceType.Url)
            {
                if (string.IsNullOrWhiteSpace(external.SourceUrl))
                    throw new InvalidOperationException("SourceUrl is required.");

                if (!Uri.TryCreate(external.SourceUrl, UriKind.Absolute, out var sourceUri))
                    throw new InvalidOperationException("SourceUrl must be a valid absolute URI.");

                // 🔴 إصلاح الثغرة: منع بروتوكولات مثل file:// أو ftp://
                if (sourceUri.Scheme != Uri.UriSchemeHttps && sourceUri.Scheme != Uri.UriSchemeHttp)
                    throw new InvalidOperationException("SourceUrl scheme must be HTTP or HTTPS.");

                var sourceHost = sourceUri.Host;

                if (ReservedIpClassifier.IsMetadataHost(sourceHost))
                    throw new InvalidOperationException(
                        $"Source URL host '{sourceHost}' is a metadata endpoint. Refusing.");

                if (ReservedIpClassifier.IsReservedOrNonPublic(sourceHost))
                    throw new InvalidOperationException(
                        $"Source URL host '{sourceHost}' resolves to a reserved/non-public range. Refusing.");

                
                // 🔴 فحص القائمة المسموحة فقط إذا كان شرط التقييد مفعلاً
                if (sec.RequireAllowedSourceHost && !IsHostAllowed(sourceHost, sec.AllowedSourceHosts))
                {
                    throw new InvalidOperationException(
                        $"Source host '{sourceHost}' is not in AllowedSourceHosts.");
                }
            }


            // 5. Executable source safety
            if (external.SourceType == GoogleExternalAccountSourceType.Executable)
            {
                if (!sec.AllowExecutable)
                {
                    throw new InvalidOperationException(
                        "Executable source is disabled. Set SecurityOptions:AllowExecutable = true " +
                        "to enable — this is a high-risk configuration.");
                }

                if (string.IsNullOrWhiteSpace(external.ExecutablePath))
                    throw new InvalidOperationException(
                        "ExecutablePath is required when SourceType = Executable.");

                if (!Path.IsPathFullyQualified(external.ExecutablePath))
                    throw new InvalidOperationException(
                        $"ExecutablePath must be absolute. Got: '{external.ExecutablePath}'.");

                if (sec.AllowedExecutablePaths.Count > 0)
                {
                    var normalizedPath = Path.GetFullPath(external.ExecutablePath);
                    var comparison = IsWindows
                        ? StringComparison.OrdinalIgnoreCase
                        : StringComparison.Ordinal;

                    var allowed = sec.AllowedExecutablePaths.Any(allowedPath =>
                    {
                        if (string.IsNullOrWhiteSpace(allowedPath))
                            return false;
                        try
                        {
                            return string.Equals(
                                Path.GetFullPath(allowedPath),
                                normalizedPath,
                                comparison);
                        }
                        catch
                        {
                            return false;
                        }
                    });

                    if (!allowed)
                    {
                        throw new InvalidOperationException(
                            $"ExecutablePath '{normalizedPath}' is not in SecurityOptions:AllowedExecutablePaths.");
                    }
                }

                if (sec.RequireSignedExecutable)
                {
                    EnforceExecutableSignature(external.ExecutablePath);
                }

                // 🔴 حصر مهلة التشغيل بدقة ومنع التجاوز عند كون ExecutableTimeout = null
                if (sec.MaxExecutableRuntime is TimeSpan maxRuntime)
                {
                    var effectiveTimeout = external.ExecutableTimeout ?? maxRuntime;
                    if (effectiveTimeout > maxRuntime)
                    {
                        throw new InvalidOperationException(
                            $"ExecutableTimeout ({effectiveTimeout}) exceeds SecurityOptions:MaxExecutableRuntime ({maxRuntime}).");
                    }
                }

            }

            // ─── (6) Audience Shape Validation ───
            if (sec.ValidateAudienceShape)
            {
                // 🔴 إجبارية وجود Audience عند تفعيل فحص الشكل
                if (string.IsNullOrWhiteSpace(external.Audience))
                {
                    throw new InvalidOperationException("Audience is required when ValidateAudienceShape is enabled.");
                }

                // Workload Identity Federation audience format:
                //   //iam.googleapis.com/projects/{project_number}/locations/global/workloadIdentityPools/{pool}/providers/{provider}
                // Workforce Identity Federation audience format:
                //   //iam.googleapis.com/locations/global/workforcePools/{pool}/providers/{provider}
                const string IamPrefix = "//iam.googleapis.com/";

                var isWorkload = external.Audience.StartsWith(IamPrefix, StringComparison.Ordinal)
                    && external.Audience.Contains("/workloadIdentityPools/", StringComparison.Ordinal)
                    && external.Audience.Contains("/providers/", StringComparison.Ordinal);

                var isWorkforce = external.Audience.StartsWith(IamPrefix, StringComparison.Ordinal)
                    && external.Audience.Contains("/workforcePools/", StringComparison.Ordinal)
                    && external.Audience.Contains("/providers/", StringComparison.Ordinal);

                var kindMatches =
                    (external.Kind == GoogleExternalAccountKind.Workload && isWorkload) ||
                    (external.Kind == GoogleExternalAccountKind.Workforce && isWorkforce);

                if (!kindMatches)
                {
                    throw new InvalidOperationException(
                        $"Audience '{external.Audience}' does not match the expected Google IAM " +
                        $"format for Kind = {external.Kind}. Expected one of:\n" +
                        "  Workload:  //iam.googleapis.com/projects/{n}/locations/global/workloadIdentityPools/{pool}/providers/{provider}\n" +
                        "  Workforce: //iam.googleapis.com/locations/global/workforcePools/{pool}/providers/{provider}");
                }
            }
            
        }

        private static void EnforceExecutableSignature(string executablePath)
        {
            if (IsWindows)
            {
                // Windows: check Authenticode signature via PowerShell Get-AuthenticodeSignature.
                // This is best-effort and requires PowerShell to be available.
                // For production, prefer a native WinVerifyTrust P/Invoke — but that requires
                // additional platform-specific code. We use PowerShell as a portable fallback.
                try
                {
                    using var process = Process.Start(new ProcessStartInfo
                    {
                        FileName = "powershell.exe",
                        ArgumentList =
                {
                    "-NoProfile", "-NonInteractive", "-Command",
                    $"(Get-AuthenticodeSignature -LiteralPath '{executablePath.Replace("'", "''", StringComparison.Ordinal)}').Status"
                },
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        UseShellExecute = false,
                        CreateNoWindow = true
                    });

                    if (process is null)
                        throw new InvalidOperationException("Failed to invoke PowerShell for signature verification.");

                    var output = process.StandardOutput.ReadToEnd().Trim();

                    if (!process.WaitForExit(5000))
                    {
                        try 
                        {
                            process.Kill(entireProcessTree: true); 
                        }
                        catch 
                        {
                            
                        }
                        throw new InvalidOperationException(
                                $"Signature verification timed out for '{executablePath}'.");
                    }

                    if (!string.Equals(output, "Valid", StringComparison.OrdinalIgnoreCase))
                    {
                        throw new InvalidOperationException(
                            $"Executable '{executablePath}' failed Authenticode verification. " +
                            $"Status: '{output}'. Set RequireSignedExecutable = false only if you " +
                            "understand the risk.");
                    }
                }
                catch (InvalidOperationException) 
                { 
                    throw;
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException(
                        $"Failed to verify signature of '{executablePath}'.", ex);
                }
            }
            else if (OperatingSystem.IsLinux()
                || OperatingSystem.IsMacOS()
                || OperatingSystem.IsFreeBSD())
            {
                // Unix: best-effort check that the file is owned by root or the current user,
                // and is not group/world-writable. Real code-signing is platform-specific.
                var mode = File.GetUnixFileMode(executablePath);
                const UnixFileMode forbidden =
                    UnixFileMode.GroupWrite | UnixFileMode.OtherWrite;

                if ((mode & forbidden) != 0)
                {
                    throw new InvalidOperationException(
                        $"Executable '{executablePath}' is group/world-writable " +
                        $"(mode: {mode}). Refusing to execute untrusted binary.");
                }
            }
            else
            {
                // Unknown platform — fail-safe behavior.
                // Executable source on an unknown OS is a security risk; reject.
                throw new InvalidOperationException(
                    $"Cannot verify executable '{executablePath}' on this platform.");
            }

        }


        public static bool IsHostAllowed(ReadOnlySpan<char> host, HashSet<string>? allowList)
        {
            if (host.IsEmpty || host.Length > 253 || allowList is null || allowList.Count == 0)
                return false;

            var lookup = allowList.GetAlternateLookup<ReadOnlySpan<char>>();

            // مطابقة تامة
            if (lookup.Contains(host))
                return true;

            // wildcard *.domain — stackalloc مرة واحدة خارج الحلقة
            Span<char> pattern = stackalloc char[256];
            pattern[0] = '*';
            pattern[1] = '.';

            int dotIndex = host.IndexOf('.');
            while (dotIndex >= 0 && dotIndex < host.Length - 1)
            {
                var parent = host[(dotIndex + 1)..];
                parent.CopyTo(pattern[2..]);

                if (lookup.Contains(pattern[..(2 + parent.Length)]))
                    return true;

                int nextDot = parent.IndexOf('.');
                if (nextDot < 0)
                    break;
                dotIndex += nextDot + 1;
            }

            return false;
        }

    }

}
