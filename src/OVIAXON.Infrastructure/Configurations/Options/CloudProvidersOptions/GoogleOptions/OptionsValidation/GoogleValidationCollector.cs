namespace OVIAXON.Infrastructure.Configurations.Options.Cloud.GoogleOptions
{
    internal sealed class GoogleValidationCollector
    {
        private readonly GoogleValidationMode _mode;
        private readonly List<GoogleValidationError> _errors = [];
        private readonly List<GoogleValidationError> _warnings = [];

        public GoogleValidationCollector(GoogleValidationMode mode)
            => _mode = mode;

        public void Error(string path, string message, bool securityCritical = false)
        {
            if (_mode == GoogleValidationMode.Disabled)
                return;

            GoogleValidationError error = new(path, message, securityCritical);
            if (_mode == GoogleValidationMode.Warning && !securityCritical)
                _warnings.Add(error);
            else
                _errors.Add(error);
        }

        public void Warning(string path, string message) =>
            _warnings.Add(new GoogleValidationError(path, message));

        public GoogleValidationReport Build()
            => new(_errors, _warnings);

    }

}