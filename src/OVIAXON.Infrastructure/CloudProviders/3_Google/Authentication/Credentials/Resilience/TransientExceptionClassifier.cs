
namespace OVIAXON.Infrastructure.Cloud.Google
{

    /// <summary>
    /// High-performance, thread-safe classifier that determines whether an
    /// <see cref="Exception"/> represents a transient (retryable) failure.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Design goals:
    /// <list type="bullet">
    ///   <item>Zero allocations on the hot path (type cache + fast-path type checks).</item>
    ///   <item>Thread-safe, lock-free caching via <see cref="ConcurrentDictionary{TKey,TValue}"/>.</item>
    ///   <item>Handles AggregateException, wrapped inner exceptions, and Google SDK wrappers.</item>
    ///   <item>Bounded recursion depth to prevent stack exhaustion on pathological exception graphs.</item>
    ///   <item>Reflection surface is minimised and cached; property lookup failures are swallowed safely.</item>
    /// </list>
    /// </para>
    /// </remarks>
    internal static class TransientExceptionClassifier
    {
        /// <summary>Maximum depth when unwrapping inner exceptions.</summary>
        private const int MaxInnerDepth = 8;

        /// <summary>HTTP status codes considered transient (safe to retry).</summary>
        private static readonly HashSet<int> TransientHttpStatusCodes = new()
        {
            408, // Request Timeout
            425, // Too Early
            429, // Too Many Requests
            500, // Internal Server Error
            502, // Bad Gateway
            503, // Service Unavailable
            504, // Gateway Timeout
        };

        /// <summary>Fully-qualified names of Google SDK exceptions we know how to introspect.</summary>
        private static readonly string[] GoogleExceptionTypeNames =
        {
            "Google.Apis.Auth.OAuth2.TokenResponseException",
            "Google.GoogleApiException",
        };

        // ---------------------------------------------------------------------
        // Caches (lock-free, process-wide)
        // ---------------------------------------------------------------------

        private static readonly ConcurrentDictionary<System.Type, bool> KnownTransientTypeCache = new();
        private static readonly ConcurrentDictionary<System.Type, bool> GoogleExceptionTypeCache = new();
        private static readonly ConcurrentDictionary<System.Type, PropertyInfo?> HttpStatusPropertyCache = new();
        private static readonly ConcurrentDictionary<System.Type, string> FullNameCache = new();

        // ---------------------------------------------------------------------
        // Public API
        // ---------------------------------------------------------------------

        /// <summary>
        /// Returns <see langword="true"/> if <paramref name="ex"/> (or any of its
        /// inner exceptions) represents a transient, retryable failure.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsTransient(Exception? ex)
        {
            if (ex is null) 
                return false;
            return IsTransientCore(ex, depth: 0);
        }

        // ---------------------------------------------------------------------
        // Core recursion
        // ---------------------------------------------------------------------

        private static bool IsTransientCore(Exception ex, int depth)
        {
            if (depth > MaxInnerDepth) 
                return false;

            var type = ex.GetType();

            // 1) Fast path: known transient CLR exception types.
            if (IsKnownTransientType(type))
                return true;

            // 2) Aggregate: any transient child makes the whole aggregate transient.
            if (ex is AggregateException aggregate)
            {
                var inners = aggregate.InnerExceptions;
                for (int i = 0; i < inners.Count; i++)
                {
                    if (IsTransientCore(inners[i], depth + 1))
                        return true;
                }
                return false;
            }

            // 3) Google SDK wrappers: inspect underlying HTTP status code.
            if (IsGoogleExceptionType(type))
            {
                var status = TryGetHttpStatusCode(ex);
                if (status is int code && TransientHttpStatusCodes.Contains(code))
                    return true;
            }

            // 4) Recurse into inner exception (if any).
            var inner = ex.InnerException;
            return inner is not null && IsTransientCore(inner, depth + 1);
        }

        // ---------------------------------------------------------------------
        // Type classification (cached)
        // ---------------------------------------------------------------------

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static bool IsKnownTransientType(System.Type type) =>
            KnownTransientTypeCache.GetOrAdd(type, static t =>
                typeof(HttpRequestException).IsAssignableFrom(t) ||
                typeof(TimeoutException).IsAssignableFrom(t) ||
                typeof(IOException).IsAssignableFrom(t) ||
                typeof(SocketException).IsAssignableFrom(t));


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static bool IsGoogleExceptionType(System.Type type) =>
            GoogleExceptionTypeCache.GetOrAdd(type, static t =>
            {
                var fullName = FullNameCache.GetOrAdd(t, static x => x.FullName ?? string.Empty);
                for (int i = 0; i < GoogleExceptionTypeNames.Length; i++)
                {
                    if (string.Equals(fullName, GoogleExceptionTypeNames[i], StringComparison.Ordinal))
                        return true;
                }
                return false;
            });

        // ---------------------------------------------------------------------
        // HTTP status extraction (cached reflection, defensive)
        // ---------------------------------------------------------------------

        private static int? TryGetHttpStatusCode(Exception ex)
        {
            var prop = HttpStatusPropertyCache.GetOrAdd(ex.GetType(), static t =>
                t.GetProperty("HttpStatusCode", BindingFlags.Public | BindingFlags.Instance));

            if (prop is null) 
                return null;

            try
            {
                var value = prop.GetValue(ex);
                return value switch
                {
                    int i => i,
                    System.Net.HttpStatusCode h => (int)h,
                    _ => null,
                };
            }
            catch
            {
                // Reflection on third-party types can throw; classification must never fail.
                return null;
            }
        }
    
    }

}
