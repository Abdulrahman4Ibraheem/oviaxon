namespace OVIAXON.Infrastructure.Security.Secrets
{

    /// <summary>
    /// مزود أسرار متغيرات البيئة (Enterprise-Grade).
    /// </summary>
    internal sealed class EnvironmentSecretReferenceProvider : ISecretReferenceProvider
    {
        private readonly IEnvironmentVariableProvider _environmentProvider;
        private readonly ILogger<EnvironmentSecretReferenceProvider> _logger;

        // قائمة حظر (Blocklist) لمنع تسريب متغيرات النظام الحساسة بالخطأ
        private static readonly HashSet<string> SystemBlocklist = new(StringComparer.OrdinalIgnoreCase)
        {
            "PATH", "HOME", "USERPROFILE", "USERNAME", "USER", "HOSTNAME",
            "COMPUTERNAME", "OS", "PROCESSOR_ARCHITECTURE", "TEMP", "TMP",
            "WINDIR", "SYSTEMROOT", "COMSPEC", "SHELL"
        };

        public EnvironmentSecretReferenceProvider(
            IEnvironmentVariableProvider environment,
            ILogger<EnvironmentSecretReferenceProvider> logger)
        {
            ArgumentNullException.ThrowIfNull(environment);
            ArgumentNullException.ThrowIfNull(logger);

            _environmentProvider = environment;
            _logger = logger;
        }

        public string Scheme => SecretReferenceSchemes.Environment;

        public ValueTask<string?> ResolveAsync(
            SecretReference reference,
            CancellationToken cancellationToken = default)
        {

            cancellationToken.ThrowIfCancellationRequested();

            var variableName = reference.Resource?.Trim();

            // 1. التحقق من صحة الاسم
            if (string.IsNullOrWhiteSpace(variableName))
            {
                _logger.LogWarning("Attempted to resolve an environment secret with an empty or whitespace name.");
                throw new SecretReferenceFormatException("Environment variable name cannot be empty or whitespace.");
            }

            // 2. الحماية الأمنية: منع قراءة متغيرات النظام
            if (SystemBlocklist.Contains(variableName))
            {
                _logger.LogError("Security Block: Attempted to resolve a blocked system environment variable '{VariableName}' as a secret.", variableName);
                throw new SecretReferenceFormatException($"The environment variable '{variableName}' is blocked from being used as a secret for security reasons.");
            }

            // 3. التحقق من اصطلاحات التسمية (اختياري: يفضل استخدام بادئة ثابتة للأسرار)
            const string RequiredPrefix = "SECRET_";
            if (!variableName.StartsWith(RequiredPrefix, StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogWarning("Environment secret '{VariableName}' does not follow the required prefix convention '{RequiredPrefix}'.", variableName, RequiredPrefix);
                // يمكنك تحويل هذا التحذير إلى استثناء إذا كنت تريد فرض القاعدة بصرامة.
            }

            _logger.LogDebug("Resolving secret from environment variable '{VariableName}'.", variableName);

            string? value;
            try
            {
                value = _environmentProvider.GetVariable(variableName);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Unexpected error while reading environment variable '{VariableName}'.", variableName);
                throw new SecretProviderException($"Failed to read environment variable '{variableName}'.", ex);
            }

            // 4. التعامل مع الحالات المختلفة للقيمة
            if (value is null)
            {
                _logger.LogWarning("Environment variable '{VariableName}' was not found.", variableName);
                return ValueTask.FromResult<string?>(null);
            }

            if (string.IsNullOrWhiteSpace(value))
            {
                _logger.LogError("Environment variable '{VariableName}' is set but contains only whitespace. This is likely a configuration error.", variableName);

                throw new SecretReferenceFormatException(
                    $"Environment variable '{variableName}' contains only whitespace and is invalid as a secret.");

            }

            // 5. نجاح العملية (لا تقم أبداً بتسجيل قيمة السر نفسها في الـ Logs!)
            _logger.LogTrace("Successfully resolved secret from environment variable '{VariableName}'.", variableName);

            return ValueTask.FromResult<string?>(value);
        }

    }

}

