
namespace OVIAXON.Infrastructure.Cloud.Google
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class SecretsConfigurationException : InvalidOperationException
    {
        /// <summary>
        /// 
        /// </summary>
        public IReadOnlyList<string> Errors { get; }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="error"></param>
        public SecretsConfigurationException(string error) : base(error) => Errors = [error];
        /// <summary>
        /// 
        /// </summary>
        /// <param name="errors"></param>
        public SecretsConfigurationException(IReadOnlyList<string> errors)
            : base($"Google Secrets Manager configuration is invalid ({errors.Count} error(s)):\n- " +
                   string.Join("\n- ", errors))
            => Errors = errors;
    }
}
