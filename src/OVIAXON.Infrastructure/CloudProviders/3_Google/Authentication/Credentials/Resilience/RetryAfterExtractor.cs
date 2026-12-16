// ==================================================================================================
// File: GoogleCredentialFactory.cs
// Description: Enterprise-grade credential factory for GoogleCloud Cloud.
//              Converts validated domain options into GoogleCredential instances.
//              Uses protocol constants, enforces security policies, and handles all credential types.
// VersionId: 3.0.0
// ==================================================================================================


// =================================================================================================
// OVIAXON.Domain.Secrets.Credentials.Google — Enterprise Edition
// GoogleCredentialFactory — Production-Grade, Zero-Trust, Defense-in-Depth
//
// Design Principles:
//   • Single Responsibility — each collaborator has one job
//   • Fail-Fast — misconfiguration throws immediately, never silently degrades
//   • Defense-in-Depth — multiple layers of validation
//   • Timeout Hierarchy — Root → Authentication → Service override
//   • Cancellation-Aware — every async path honors CancellationToken
//   • Observability — structured logging with no secrets leaked
//   • Testability — injectable collaborators (no external I/O)
//   • Zero-Trust — validate every input, never trust configuration
// =================================================================================================


namespace OVIAXON.Infrastructure.Cloud.Google
{

    
    /// <summary>
    /// Best-effort extraction of a server-advised Retry-After delay from an exception.
    /// Thread-safe, allocation-light, and defensive against hostile inputs.
    /// </summary>
    internal static class RetryAfterExtractor
    {
        private static readonly string[] HeaderKeys = { "Retry-After", "retry-after", "RetryAfter" };
        private static readonly string[] Markers = { "Retry-After:", "retryAfter:", "retry_after=", "retryDelay:" };

        public static bool TryGet(Exception ex, out TimeSpan retryAfter, TimeProvider? timeProvider = null)
        {
            retryAfter = default;
            if (ex is null) 
                return false;

            timeProvider ??= TimeProvider.System;

            // 1) HttpRequestException.Data (SDK-provided).
            if (TryFromData(ex, out retryAfter))
                return true;

            // 2) Reflection surface: HttpResponseMessage.Headers.RetryAfter (rare but cheap).
            if (TryFromHttpResponse(ex, timeProvider, out retryAfter))
                return true;

            // 3) Text parsing (Google SDK sometimes surfaces it only in message).
            if (TryFromMessage(ex, out retryAfter))
                return true;

            return false;
        }

        private static bool TryFromData(Exception ex, out TimeSpan retryAfter)
        {
            retryAfter = default;
            var data = ex.Data;
            if (data.Count == 0)
                return false;

            foreach (var key in HeaderKeys)
            {
                if (!data.Contains(key))
                    continue;
                var value = data[key];

                switch (value)
                {
                    case int i when i > 0:
                        retryAfter = TimeSpan.FromSeconds(i); 
                        return true;
                    case long l when l > 0L:
                        retryAfter = TimeSpan.FromSeconds(l);
                        return true;
                    case double d when d > 0d:
                        retryAfter = TimeSpan.FromSeconds(d); 
                        return true;
                    case TimeSpan ts when ts > TimeSpan.Zero: 
                        retryAfter = ts;
                        return true;
                    case string s when TryParseSeconds(s, out retryAfter): 
                        return true;
                }
            }
            return false;
        }

        private static bool TryFromHttpResponse(Exception ex, TimeProvider timeProvider, out TimeSpan retryAfter)
        {
            retryAfter = default;
            // HttpClient wrappers occasionally stash the response; only inspect public, cheap surface.
            var respProp = ex.GetType().GetProperty("Response", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            if (respProp?.GetValue(ex) is not HttpResponseMessage resp)
                return false;
            if (resp.Headers.RetryAfter is not { } ra) 
                return false;

            if (ra.Delta is { } delta && delta > TimeSpan.Zero) { retryAfter = delta; 
                return true; }
            
            if (ra.Date is { } date)
            {
                var diff = date - timeProvider.GetUtcNow();
                if (diff > TimeSpan.Zero) { retryAfter = diff;
                    return true; }
            }
            return false;
        }

        private static bool TryFromMessage(Exception ex, out TimeSpan retryAfter)
        {
            retryAfter = default;
            var msg = ex.Message;
            if (string.IsNullOrEmpty(msg))
                return false;

            foreach (var marker in Markers)
            {
                var idx = msg.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
                if (idx < 0) continue;

                var start = idx + marker.Length;
                var end = msg.IndexOfAny(Delimiters, start);
                var slice = (end < 0 ? msg[start..] : msg[start..end]).Trim();

                if (TryParseSeconds(slice, out retryAfter))
                    return true;
            }
            return false;
        }

        private static readonly char[] Delimiters = { '\r', '\n', ';', ',', ' ', '}' };

        private static bool TryParseSeconds(string value, out TimeSpan retryAfter)
        {
            retryAfter = default;
            if (string.IsNullOrWhiteSpace(value))
                return false;

            // Try integer seconds first, then floating-point.
            if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var secs) && secs > 0)
            {
                retryAfter = TimeSpan.FromSeconds(secs);
                return true;
            }
            if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var dsecs) && dsecs > 0)
            {
                retryAfter = TimeSpan.FromSeconds(dsecs);
                return true;
            }
            return false;
        }
    
    }

}
