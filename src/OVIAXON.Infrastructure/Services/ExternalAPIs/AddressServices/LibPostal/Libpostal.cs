namespace OVIAXON.Infrastructure.Services.ExternalDll.AddressServices
{

    // ============================================================================
    // P/Invoke layer with LibraryImport (source-generated, AOT-friendly).
    // ============================================================================
    internal static partial class LibPostalNative
    {
        private const string LIB = "libpostal-1.dll";

        // C99 bool is 1 byte. U1 is the correct explicit marshal.
        [LibraryImport(LIB)]
        [return: MarshalAs(UnmanagedType.U1)]
        public static partial bool libpostal_setup();

        [LibraryImport(LIB)]
        [return: MarshalAs(UnmanagedType.U1)]
        public static partial bool libpostal_setup_parser();

        [LibraryImport(LIB)]
        public static partial void libpostal_teardown();

        [LibraryImport(LIB)]
        public static partial void libpostal_teardown_parser();

        // Returns a blittable struct containing only IntPtrs.
        [LibraryImport(LIB)]
        public static partial LibPostalParserOptionsNative libpostal_get_address_parser_default_options();

        // String parameter requires explicit StringMarshalling.Utf8.
        // The options struct is now blittable, so no marshalling is needed for it.
        [LibraryImport(LIB, StringMarshalling = StringMarshalling.Utf8)]
        public static partial IntPtr libpostal_parse_address(
            string address,
            LibPostalParserOptionsNative options);

        [LibraryImport(LIB)]
        public static partial void libpostal_address_parser_response_destroy(IntPtr response);
    }

    // ============================================================================
    // Native struct layouts (internal only)
    // ============================================================================

    [StructLayout(LayoutKind.Sequential)]
    internal struct LibPostalAddressParserResponse
    {
        public UIntPtr num_components;
        public IntPtr components;
        public IntPtr labels;
    }

    // Blittable version of libpostal_address_parser_options_t.
    // The native struct contains char* language; char* country;
    [StructLayout(LayoutKind.Sequential)]
    internal struct LibPostalParserOptionsNative
    {
        public IntPtr Language;
        public IntPtr Country;
    }

    // ============================================================================
    // Public friendly types (unchanged)
    // ============================================================================

    public sealed class ParsedAddress
    {
        public string RawInput { get; init; } = "";
        public List<AddressComponent> Components { get; init; } = new();

        public string this[string label] =>
            Components.Find(c => string.Equals(c.Label, label, StringComparison.OrdinalIgnoreCase))?.Value ?? "";
    }

    public sealed class AddressComponent
    {
        public string Label { get; init; } = "";
        public string Value { get; init; } = "";
    }

    // ============================================================================
    // Service
    // ============================================================================

    public sealed class LibPostalService : IDisposable
    {
        private static readonly Lazy<LibPostalService> _instance = new(() => new LibPostalService());
        public static LibPostalService Instance => _instance.Value;

        private readonly object _lock = new();
        private LibPostalParserOptionsNative _defaultOptions;
        private bool _initialized;

        public LibPostalService()
        {
            Initialize();
        }

        private void Initialize()
        {
            lock (_lock)
            {
                if (_initialized) return;

                if (!LibPostalNative.libpostal_setup())
                    throw new InvalidOperationException(
                        "libpostal_setup() failed. Verify the libpostal data directory is present and readable.");

                if (!LibPostalNative.libpostal_setup_parser())
                    throw new InvalidOperationException(
                        "libpostal_setup_parser() failed. Verify the address parser model files are present.");

                _defaultOptions = LibPostalNative.libpostal_get_address_parser_default_options();

                _initialized = true;
            }
        }

        public ParsedAddress Parse(string input, string? language = null, string? country = null)
        {
            if (string.IsNullOrWhiteSpace(input))
                throw new ArgumentException("Address text must not be null or empty.", nameof(input));

            if (!_initialized)
                throw new ObjectDisposedException(nameof(LibPostalService));

            // Allocate native UTF-8 strings only when overrides are provided.
            IntPtr langPtr = IntPtr.Zero;
            IntPtr countryPtr = IntPtr.Zero;
            try
            {
                var options = _defaultOptions; // copy blittable struct

                if (language != null)
                {
                    langPtr = Marshal.StringToCoTaskMemUTF8(language);
                    options.Language = langPtr;
                }

                if (country != null)
                {
                    countryPtr = Marshal.StringToCoTaskMemUTF8(country);
                    options.Country = countryPtr;
                }

                var result = new ParsedAddress { RawInput = input };

                IntPtr responsePtr = LibPostalNative.libpostal_parse_address(input, options);
                if (responsePtr == IntPtr.Zero)
                    return result;

                try
                {
                    var response = Marshal.PtrToStructure<LibPostalAddressParserResponse>(responsePtr);
                    int count = (int)response.num_components;

                    for (int i = 0; i < count; i++)
                    {
                        IntPtr compPtr = Marshal.ReadIntPtr(response.components, i * IntPtr.Size);
                        IntPtr labelPtr = Marshal.ReadIntPtr(response.labels, i * IntPtr.Size);

                        result.Components.Add(new AddressComponent
                        {
                            Value = Marshal.PtrToStringUTF8(compPtr) ?? "",
                            Label = Marshal.PtrToStringUTF8(labelPtr) ?? ""
                        });
                    }
                }
                finally
                {
                    LibPostalNative.libpostal_address_parser_response_destroy(responsePtr);
                }

                return result;
            }
            finally
            {
                // Free any strings we allocated for this call.
                if (langPtr != IntPtr.Zero) Marshal.FreeCoTaskMem(langPtr);
                if (countryPtr != IntPtr.Zero) Marshal.FreeCoTaskMem(countryPtr);
            }
        }

        public void Dispose()
        {
            lock (_lock)
            {
                if (!_initialized) return;

                LibPostalNative.libpostal_teardown_parser();
                LibPostalNative.libpostal_teardown();

                _initialized = false;
            }
        }
    }

    public static class AddressParser
    {
        public static ParsedAddress Parse(string address) =>
            LibPostalService.Instance.Parse(address);

        public static ParsedAddress Parse(string address, string? language, string? country) =>
            LibPostalService.Instance.Parse(address, language, country);
    }
}