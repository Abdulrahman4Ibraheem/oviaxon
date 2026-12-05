

[assembly: DefaultDllImportSearchPaths(DllImportSearchPath.System32)]

namespace OVIAXON.Infrastructure.Security.Secrets
{

    /// <summary>
    /// Windows: authoritative path and file-type taken from an already-open handle
    /// (immune to path races after the open). Source-generated P/Invoke, zero heap
    /// allocations on the happy path.
    /// </summary>
    [SupportedOSPlatform("windows")]
    internal static partial class WindowsHandlePath
    {
        private const uint FileTypeUnknown = 0x0000;
        private const uint FileTypeDisk = 0x0001;
        private const uint FileNameNormalizedVolumeNameDos = 0x0;
        private const int StackChars = 512;

        [LibraryImport("kernel32.dll", EntryPoint = "GetFinalPathNameByHandleW", SetLastError = true)]
        private static partial uint GetFinalPathNameByHandle(
            SafeFileHandle hFile,
            Span<ushort> lpszFilePath,
            uint cchFilePath,
            uint dwFlags);

        [LibraryImport("kernel32.dll", SetLastError = true)]
        private static partial uint GetFileType(SafeFileHandle hFile);

        /// <summary>True only for a real disk file (not a pipe, console or device).</summary>
        public static bool IsDiskFile(SafeFileHandle handle)
        {
            var type = GetFileType(handle);

            if (type == FileTypeUnknown)
            {
                var error = Marshal.GetLastPInvokeError();
                if (error != 0)
                    throw new IOException($"GetFileType failed (error {error}).");
            }

            return type == FileTypeDisk;
        }

        /// <summary>
        /// Final, normalised DOS path of the object behind the handle, without the
        /// "\\?\" prefix. UNC paths come back as "\\server\share\...".
        /// </summary>
        public static string GetFinalPath(SafeFileHandle handle)
        {
            Span<ushort> stack = stackalloc ushort[StackChars];
            var length = GetFinalPathNameByHandle(handle, stack, (uint)stack.Length, FileNameNormalizedVolumeNameDos);

            if (length == 0)
                throw new IOException($"GetFinalPathNameByHandle failed (error {Marshal.GetLastPInvokeError()}).");

            if (length < stack.Length)
                return Decode(stack[..(int)length]);

            // 'length' is the required size including the terminating NUL.
            var rented = ArrayPool<ushort>.Shared.Rent(checked((int)length + 1));
            try
            {
                var second = GetFinalPathNameByHandle(handle, rented, (uint)rented.Length, FileNameNormalizedVolumeNameDos);

                if (second == 0 || second >= rented.Length)
                    throw new IOException("Unable to obtain the final path of the file handle.");

                return Decode(rented.AsSpan(0, (int)second));
            }
            finally
            {
                ArrayPool<ushort>.Shared.Return(rented);
            }
        }

        private static string Decode(ReadOnlySpan<ushort> utf16)
        {
            var chars = MemoryMarshal.Cast<ushort, char>(utf16);

            if (chars.StartsWith(@"\\?\UNC\", StringComparison.OrdinalIgnoreCase))
                return string.Concat(@"\\", chars[@"\\?\UNC\".Length..]);

            if (chars.StartsWith(@"\\?\", StringComparison.Ordinal))
                return new string(chars[@"\\?\".Length..]);

            return new string(chars);
        }
    }


}
