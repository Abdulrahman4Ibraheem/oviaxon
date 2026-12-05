#nullable enable

using System;
using System.Threading;
using Microsoft.Extensions.Configuration;

namespace OVIAXON.Infrastructure.Configurations.Options.Cloud
{
    
    /// <summary>Composition helper for option classes that must retain an existing shared base class.</summary>
    internal sealed class OptionsNodeState
    {
        private readonly object _gate = new();
        private readonly string _sectionKeyName;
        private string? _fullSectionName;
        private bool _initializing;
        private bool _initialized;
        private int _initializingThreadId;

        public OptionsNodeState(string sectionKeyName) =>
            _sectionKeyName = string.IsNullOrWhiteSpace(sectionKeyName)
                ? throw new ArgumentException("Section key is required.", nameof(sectionKeyName))
                : sectionKeyName;

        public string SectionKeyName => _sectionKeyName;
        public string FullSectionName
        {
            get
            {
                lock (_gate)
                {
                    if (!_initialized || _fullSectionName is null)
                        throw new InvalidOperationException("The options node has not completed initialization.");
                    return _fullSectionName;
                }
            }
        }

        public void Initialize(string fullSectionName, Action<string>? initializeChildren = null)
        {
            if (string.IsNullOrWhiteSpace(fullSectionName))
                throw new ArgumentException("A non-empty configuration section path is required.", nameof(fullSectionName));
            int threadId = Environment.CurrentManagedThreadId;
            lock (_gate)
            {
                while (_initializing && _initializingThreadId != threadId) Monitor.Wait(_gate);
                if (_initialized)
                {
                    if (!string.Equals(_fullSectionName, fullSectionName, StringComparison.Ordinal))
                        throw new InvalidOperationException($"Node '{_sectionKeyName}' is already initialized at '{_fullSectionName}'.");
                    return;
                }
                if (_initializing && _initializingThreadId == threadId)
                    throw new InvalidOperationException($"A node cycle was detected at '{fullSectionName}'.");
                if (_fullSectionName is not null && !string.Equals(_fullSectionName, fullSectionName, StringComparison.Ordinal))
                    throw new InvalidOperationException($"Node '{_sectionKeyName}' cannot be moved to a different section.");
                _fullSectionName = fullSectionName;
                _initializing = true;
                _initializingThreadId = threadId;
            }
            try
            {
                initializeChildren?.Invoke(fullSectionName);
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
                    _fullSectionName = null;
                    _initializing = false;
                    _initializingThreadId = 0;
                    Monitor.PulseAll(_gate);
                }
                throw;
            }
        }

        public static void InitializeChild(object? child, string parentPath, string childKey)
        {
            if (child is IOptionsNode node) node.Initialize($"{parentPath}:{childKey}");
        }
    
    }


}
