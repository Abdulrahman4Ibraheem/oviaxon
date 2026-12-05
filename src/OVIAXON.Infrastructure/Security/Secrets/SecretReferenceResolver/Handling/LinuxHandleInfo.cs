
namespace OVIAXON.Infrastructure.Security.Secrets
{

    /// <summary>
    /// Linux: authoritative path (readlink on /proc/self/fd) and file type (statx)
    /// of an already-open descriptor. statx has an architecture-independent layout.
    /// </summary>
    [SupportedOSPlatform("linux")]
    internal static unsafe class LinuxHandleInfo
    {
        private const int AtEmptyPath = 0x1000;
        private const uint StatxType = 0x1;
        private const int StatxSize = 256;     // sizeof(struct statx)
        private const int MaskOffset = 0;      // __u32 stx_mask
        private const int ModeOffset = 28;     // __u16 stx_mode
        private const ushort FileTypeMask = 0xF000;
        private const ushort RegularFile = 0x8000;
        private const int PathMax = 4096;
        private const int LinkBufferSize = 64;

        private static readonly delegate* unmanaged[Cdecl]<int, byte*, int, uint, byte*, int> s_statx =
            (delegate* unmanaged[Cdecl]<int, byte*, int, uint, byte*, int>)NativeSymbol.Resolve("statx");

        private static readonly delegate* unmanaged[Cdecl]<byte*, byte*, nuint, nint> s_readlink =
            (delegate* unmanaged[Cdecl]<byte*, byte*, nuint, nint>)NativeSymbol.Resolve("readlink");

        /// <summary>True only when the descriptor refers to a regular file (S_IFREG).</summary>
        public static bool IsRegularFile(SafeFileHandle handle)
        {
            ArgumentNullException.ThrowIfNull(handle);

            if (s_statx == null)
                throw new PlatformNotSupportedException("statx is not exported by the C runtime of this system.");

            var added = false;
            try
            {
                handle.DangerousAddRef(ref added);
                var fd = (int)handle.DangerousGetHandle();

                byte* buffer = stackalloc byte[StatxSize];
                new Span<byte>(buffer, StatxSize).Clear();
                byte emptyPath = 0;

                if (s_statx(fd, &emptyPath, AtEmptyPath, StatxType, buffer) != 0)
                    throw new IOException($"statx failed (errno {Marshal.GetLastSystemError()}).");

                var raw = new ReadOnlySpan<byte>(buffer, StatxSize);
                var mask = MemoryMarshal.Read<uint>(raw[MaskOffset..]);

                if ((mask & StatxType) == 0)
                    throw new IOException("statx did not report the file type.");

                var mode = MemoryMarshal.Read<ushort>(raw[ModeOffset..]);
                return (mode & FileTypeMask) == RegularFile;
            }
            finally
            {
                if (added)
                    handle.DangerousRelease();
            }
        }

        /// <summary>The kernel's current path for the open descriptor (may end in " (deleted)").</summary>
        public static string GetFinalPath(SafeFileHandle handle)
        {
            ArgumentNullException.ThrowIfNull(handle);

            if (s_readlink == null)
                throw new PlatformNotSupportedException("readlink is not exported by the C runtime of this system.");

            var added = false;
            try
            {
                handle.DangerousAddRef(ref added);
                var fd = (int)handle.DangerousGetHandle();

                byte* link = stackalloc byte[LinkBufferSize];
                var linkSpan = new Span<byte>(link, LinkBufferSize);
                linkSpan.Clear();

                var prefix = "/proc/self/fd/"u8;
                prefix.CopyTo(linkSpan);

                if (!fd.TryFormat(linkSpan[prefix.Length..^1], out _, default, CultureInfo.InvariantCulture))
                    throw new IOException("Invalid file descriptor.");

                byte* target = stackalloc byte[PathMax];
                var length = s_readlink(link, target, PathMax);

                if (length <= 0)
                    throw new IOException(
                        $"readlink on the descriptor failed (errno {Marshal.GetLastSystemError()}); is /proc mounted?");

                if (length >= PathMax)
                    throw new IOException("The descriptor path is too long.");

                var path = Encoding.UTF8.GetString(target, (int)length);

                if (path.Length == 0 || path[0] != '/')
                    throw new IOException("The descriptor does not refer to a filesystem path.");

                return path;
            }
            finally
            {
                if (added)
                    handle.DangerousRelease();
            }
        }

        public static void EnsureAvailable()
        {
            if (s_statx == null || s_readlink == null)
                throw new PlatformNotSupportedException("statx/readlink are not available on this system.");
        }


    }


}
