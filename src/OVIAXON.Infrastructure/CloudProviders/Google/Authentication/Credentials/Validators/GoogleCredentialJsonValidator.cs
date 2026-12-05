
namespace OVIAXON.Infrastructure.Cloud.Google
{

    internal sealed class GoogleCredentialJsonValidator : IGoogleCredentialJsonValidator
    {
        private const int MaxIdLength = 512;

        /// <summary>
        /// Optional shape validators for well-known JSON fields.
        /// Applied only when <c>GoogleValidationOptions.ValidateFieldShapes = true</c>.
        /// </summary>
        /// <remarks>
        /// Each validator receives the extracted string value and returns true if it
        /// matches the expected shape. Validators MUST be deterministic and side-effect free.
        /// </remarks>
        private static readonly FrozenDictionary<string, Func<string, bool>> FieldShapeValidators =
            new Dictionary<string, Func<string, bool>>(StringComparer.Ordinal)
            {
                [GoogleServiceAccountJsonFields.ClientEmail] =
                    static v => v.Contains('@', StringComparison.Ordinal)
                                && v.IndexOf('@') > 0
                                && v.IndexOf('@') < v.Length - 1,

                [GoogleServiceAccountJsonFields.PrivateKey] =
                    static v => v.StartsWith("-----BEGIN", StringComparison.Ordinal)
                                && v.Contains("PRIVATE KEY-----", StringComparison.Ordinal)
                                && v.Contains("-----END", StringComparison.Ordinal),

                [GoogleServiceAccountJsonFields.PrivateKeyId] =
                    static v => v.Length >= 32,

                [GoogleServiceAccountJsonFields.ClientId] =
                    static v => v.Length >= 8,

                [GoogleServiceAccountJsonFields.RefreshToken] =
                    static v => v.Length >= 20,

                [GoogleServiceAccountJsonFields.ClientSecret] =
                    static v => v.Length >= 8,
            }.ToFrozenDictionary(StringComparer.Ordinal);

        private readonly IOptionsMonitor<GoogleValidationOptions> _validationOptions;
        private readonly ILogger<GoogleCredentialJsonValidator> _logger;

        public GoogleCredentialJsonValidator(
            IOptionsMonitor<GoogleValidationOptions> validationOptions,
            ILogger<GoogleCredentialJsonValidator> logger)
        {
            ArgumentNullException.ThrowIfNull(validationOptions);
            ArgumentNullException.ThrowIfNull(logger);

            _validationOptions = validationOptions;
            _logger = logger;

            // Cache flag, update on change.
            _validateShapes = validationOptions.CurrentValue.ValidateFieldShapes;
            validationOptions.OnChange((o, _) 
                => _validateShapes = o.ValidateFieldShapes);
        }

        private volatile bool _validateShapes;

        public void Validate(
            string json,
            string expectedType,
            IReadOnlyList<string> requiredFields,
            GoogleCredentialKind credentialKind)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(json);
            ArgumentException.ThrowIfNullOrWhiteSpace(expectedType);
            ArgumentNullException.ThrowIfNull(requiredFields);

            if (credentialKind == GoogleCredentialKind.Unknown)
                throw new ArgumentOutOfRangeException(
                    nameof(credentialKind), "Credential kind must not be Unknown.");

            var kindName = credentialKind.ToString();

            JsonDocument document;
            try
            {
                document = JsonDocument.Parse(json);
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException(
                    $"{kindName} credential is not valid JSON.", ex);
            }

            using (document)
            {
                var root = document.RootElement;

                if (root.ValueKind != JsonValueKind.Object)
                {
                    throw new InvalidOperationException(
                        $"{kindName} credential JSON root must be an object; " +
                        $"got {root.ValueKind}.");
                }

                var validateShapes = _validateShapes;

                foreach (var field in requiredFields)
                {
                    var value = RequireStringProperty(root, field, kindName);
                    ApplyShapeValidation(field, value, kindName, validateShapes);
                }

                // 2. `type` matches expected.
                if (!root.TryGetProperty(GoogleServiceAccountJsonFields.Type, out var typeElement)
                    || typeElement.ValueKind != JsonValueKind.String)
                {
                    throw new InvalidOperationException(
                        $"{kindName} credential JSON is missing required property 'type'.");
                }

                var actualType = typeElement.GetString();
                if (!string.Equals(actualType, expectedType, StringComparison.Ordinal))
                {
                    throw new InvalidOperationException(
                        $"{kindName} JSON type '{actualType}' does not match expected '{expectedType}'.");
                }

                GoogleCredentialFactoryLog.JsonValidated(_logger, credentialKind);
            }
        }


        internal void ApplyShapeValidation(
            string fieldName,
            string value,
            string kindName,
            bool enabled)
        {
            if (!enabled) 
                return;

            if (!FieldShapeValidators.TryGetValue(fieldName, out var validator))
                return; // No shape rule for this field — pass silently.

            if (validator(value))
                return;

            // Do NOT leak the actual value in the exception — it may be a secret.
            throw new InvalidOperationException(
                $"{kindName} credential JSON property '{fieldName}' " +
                "does not match the expected shape.");
        }


        /// <summary>
        /// Ensures the property exists and is a non-empty string-like value.
        /// Returns the canonical string form (numeric values are stringified).
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the property is missing, null, empty, or of an unsupported kind.
        /// </exception>
        internal static string RequireStringProperty(
            JsonElement root,
            string propertyName,
            string kindName)
        {

            if (!root.TryGetProperty(propertyName, out var property))
            {
                throw new InvalidOperationException(
                    $"{kindName} credential JSON is missing required property '{propertyName}'.");
            }

            return property.ValueKind switch
            {
                JsonValueKind.String => ExtractStringValue(property, propertyName, kindName),
                JsonValueKind.Number => ExtractNumberAsString(property, propertyName, kindName),
                JsonValueKind.Null or JsonValueKind.Undefined =>
                    throw new InvalidOperationException(
                        $"{kindName} credential JSON property '{propertyName}' is null."),
                JsonValueKind.True or JsonValueKind.False =>
                    throw new InvalidOperationException(
                        $"{kindName} credential JSON property '{propertyName}' " +
                        "must be a string or number, not a boolean."),
                JsonValueKind.Array =>
                    throw new InvalidOperationException(
                        $"{kindName} credential JSON property '{propertyName}' " +
                        "must be a string or number, not an array."),
                JsonValueKind.Object =>
                    throw new InvalidOperationException(
                        $"{kindName} credential JSON property '{propertyName}' " +
                        "must be a string or number, not an object."),
                _ => throw new InvalidOperationException(
                    $"{kindName} credential JSON property '{propertyName}' " +
                    $"has unexpected kind {property.ValueKind}.")
            };

        }

        private static string ExtractStringValue(
            JsonElement property,
            string propertyName,
            string kindName)
        {
            var value = property.GetString();
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidOperationException(
                    $"{kindName} credential JSON property '{propertyName}' " +
                    "must be a non-empty string.");
            }

            return value;
        }

        /// <summary>
        /// Extracts a JSON number as its canonical string form.
        /// Handles the full numeric domain: Int64, UInt64, Decimal, and arbitrarily
        /// large integers via raw text — with strict validation.
        /// </summary>
        private static string ExtractNumberAsString(
            JsonElement property,
            string propertyName,
            string kindName)
        {
            // Reject negative values — Google IDs are always non-negative.
            // (A negative `client_id` is a strong sign of a corrupted/tampered file.)
            if (property.TryGetInt64(out var signed))
            {
                if (signed < 0)
                {
                    throw new InvalidOperationException(
                        $"{kindName} credential JSON property '{propertyName}' " +
                        $"must not be negative; got {signed}.");
                }

                return signed.ToString(CultureInfo.InvariantCulture);
            }

            // Handle the [Int64.MaxValue+1, UInt64.MaxValue] range.
            if (property.TryGetUInt64(out var unsigned))
            {
                return unsigned.ToString(CultureInfo.InvariantCulture);
            }

            // Handle decimals and very large integers (up to ~28 digits).
            if (property.TryGetDecimal(out var decimalValue))
            {
                if (decimalValue < 0)
                {
                    throw new InvalidOperationException(
                        $"{kindName} credential JSON property '{propertyName}' " +
                        $"must not be negative; got {decimalValue}.");
                }

                // Fractional IDs are almost certainly a configuration error.
                if (decimalValue != Math.Truncate(decimalValue))
                {
                    throw new InvalidOperationException(
                        $"{kindName} credential JSON property '{propertyName}' " +
                        $"must be an integer; got {decimalValue}.");
                }

                return decimalValue.ToString(CultureInfo.InvariantCulture);
            }

            // Beyond decimal's precision — accept as raw text with strict guards.
            // This path handles pathological but theoretically possible cases.
            var raw = property.GetRawText();

            if (string.IsNullOrWhiteSpace(raw))
            {
                throw new InvalidOperationException(
                    $"{kindName} credential JSON property '{propertyName}' " +
                    "is an empty numeric token.");
            }

            if (raw.Length > MaxIdLength)
            {
                throw new InvalidOperationException(
                    $"{kindName} credential JSON property '{propertyName}' " +
                    $"exceeds the maximum allowed length of {MaxIdLength} characters. " +
                    "This is likely a corrupted or malicious credential file.");
            }

            // Reject scientific notation and any non-canonical numeric form.
            // A canonical ID is digits only.
            foreach (var ch in raw)
            {
                if (ch is < '0' or > '9')
                {
                    throw new InvalidOperationException(
                        $"{kindName} credential JSON property '{propertyName}' " +
                        $"is not a canonical integer: '{raw}'.");
                }
            }

            return raw;
        }

    }

}
