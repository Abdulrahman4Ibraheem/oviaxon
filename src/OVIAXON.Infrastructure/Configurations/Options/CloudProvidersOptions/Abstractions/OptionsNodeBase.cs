#nullable enable


namespace OVIAXON.Infrastructure.Configurations.Options.Cloud
{

    /// <summary>
    /// Base for one configuration node. Initialization is idempotent for the same path,
    /// rejects a second path, and is safe when multiple startup threads race to initialize it.
    /// </summary>
    public abstract class OptionsNodeBase : IOptionsNode
    {
        private readonly object _gate = new();
        private string? _fullSectionName;
        private bool _initializing;
        private bool _initialized;
        private int _initializingThreadId;

        public abstract string SectionKeyName { get; }

        public string FullSectionName
        {
            get
            {
                lock (_gate)
                {
                    if (!_initialized || _fullSectionName is null)
                        throw new InvalidOperationException(
                            $"'{GetType().Name}' has not completed initialization. Call Initialize() during startup.");
                    return _fullSectionName;
                }
            }
        }

        public void Initialize(string fullSectionName)
        {
            if (string.IsNullOrWhiteSpace(fullSectionName))
                throw new ArgumentException("A non-empty configuration section path is required.", nameof(fullSectionName));
            if (string.IsNullOrWhiteSpace(SectionKeyName) || SectionKeyName.IndexOf(':') >= 0)
                throw new InvalidOperationException($"'{GetType().Name}' has an invalid SectionKeyName.");

            int currentThreadId = Environment.CurrentManagedThreadId;
            lock (_gate)
            {
                while (_initializing && _initializingThreadId != currentThreadId)
                    Monitor.Wait(_gate);

                if (_initialized)
                {
                    if (!string.Equals(_fullSectionName, fullSectionName, StringComparison.Ordinal))
                        throw new InvalidOperationException(
                            $"'{GetType().Name}' is already initialized at '{_fullSectionName}' and cannot be moved to '{fullSectionName}'.");
                    return;
                }

                if (_initializing && _initializingThreadId == currentThreadId)
                    throw new InvalidOperationException($"A configuration-node cycle was detected at '{fullSectionName}'.");

                if (_fullSectionName is not null &&
                    !string.Equals(_fullSectionName, fullSectionName, StringComparison.Ordinal))
                    throw new InvalidOperationException(
                        $"'{GetType().Name}' was previously assigned '{_fullSectionName}' and cannot be assigned '{fullSectionName}'.");

                _fullSectionName = fullSectionName;
                _initializing = true;
                _initializingThreadId = currentThreadId;
            }

            try
            {
                InitializeChildren(fullSectionName);
                lock (_gate)
                {
                    _initialized = true;
                    _initializing = false;
                    _initializingThreadId = 0;
                    Monitor.PulseAll(_gate);
                }
            }
            catch
            {
                lock (_gate)
                {
                    // Reset only this node. Already initialized children accept an identical path,
                    // so retrying the same root path after a transient child failure is safe.
                    _fullSectionName = null;
                    _initializing = false;
                    _initializingThreadId = 0;
                    Monitor.PulseAll(_gate);
                }
                throw;
            }
        }

        protected virtual void InitializeChildren(string fullSectionName) { }

        protected static void InitializeChild(object? child, string parentPath, string childKey)
        {
            if (child is null) return;
            string childPath = $"{parentPath}:{childKey}";
            if (child is IOptionsNode node)
            {
                node.Initialize(childPath);
                return;
            }
            // Common shared options types (for example SecretReferenceOptions) may opt into
            // IOptionsNode later without forcing this Azure assembly to depend on their type.
        }

        /// <summary>Bind the section after Initialize(); then initialize any child instances recreated by the binder.</summary>
        public void Bind(IConfiguration configuration)
        {
            ArgumentNullException.ThrowIfNull(configuration);
            string path = FullSectionName;
            configuration.GetSection(path).Bind(this);
            InitializeChildren(path);
        }
    }

}
