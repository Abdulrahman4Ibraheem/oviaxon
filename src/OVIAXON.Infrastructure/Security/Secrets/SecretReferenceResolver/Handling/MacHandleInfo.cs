using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Security.Secrets
{
    

    /// <summary>
    /// macOS: path and file type from a single proc_pidfdinfo(PROC_PIDFDVNODEPATHINFO) call.
    /// Deliberately NOT fcntl(F_GETPATH) (variadic: broken through P/Invoke on Apple arm64)
    /// and NOT fstat (x64 binds to the legacy 32-bit-inode layout). UNVERIFIED on real
    /// hardware: run the handle self-tests on macOS before relying on it.
    /// </summary>
    [SupportedOSPlatform("macos")]
    internal static unsafe class MacHandleInfo
    {
        private const int ProcPidFdVnodePathInfo = 2;
        private const int InfoSize = 1200;     // sizeof(struct vnode_fdinfowithpath)
        private const int ModeOffset = 28;     // pfi(24) + vinfo_stat.vst_dev(4) -> vst_mode (u16)
        private const int PathOffset = 176;    // pfi(24) + vnode_info(152)
        private const int PathLength = 1024;   // MAXPATHLEN
        private const ushort FileTypeMask = 0xF000;
        private const ushort RegularFile = 0x8000;

        private static readonly delegate* unmanaged[Cdecl]<int, int, int, byte*, int, int> s_procPidFdInfo =
            (delegate* unmanaged[Cdecl]<int, int, int, byte*, int, int>)NativeSymbol.Resolve("proc_pidfdinfo");

        public static bool IsRegularFile(SafeFileHandle handle)
        {
            byte* buffer = stackalloc byte[InfoSize];
            Query(handle, buffer);

            var mode = MemoryMarshal.Read<ushort>(new ReadOnlySpan<byte>(buffer, InfoSize)[ModeOffset..]);
            return (mode & FileTypeMask) == RegularFile;
        }

        public static string GetFinalPath(SafeFileHandle handle)
        {
            byte* buffer = stackalloc byte[InfoSize];
            Query(handle, buffer);

            var pathBytes = new ReadOnlySpan<byte>(buffer + PathOffset, PathLength);
            var end = pathBytes.IndexOf((byte)0);

            if (end <= 0)
                throw new IOException("proc_pidfdinfo returned no path.");

            var path = Encoding.UTF8.GetString(pathBytes[..end]);

            if (path[0] != '/')
                throw new IOException("The descriptor does not refer to a filesystem path.");

            return path;
        }

        private static void Query(SafeFileHandle handle, byte* buffer)
        {
            ArgumentNullException.ThrowIfNull(handle);

            if (s_procPidFdInfo == null)
                throw new PlatformNotSupportedException("proc_pidfdinfo is unavailable on this system.");

            new Span<byte>(buffer, InfoSize).Clear();

            var added = false;
            try
            {
                handle.DangerousAddRef(ref added);
                var fd = (int)handle.DangerousGetHandle();

                var written = s_procPidFdInfo(Environment.ProcessId, fd, ProcPidFdVnodePathInfo, buffer, InfoSize);

                // Anything other than the exact structure size means the layout is not what we expect: fail closed.
                if (written != InfoSize)
                    throw new IOException($"proc_pidfdinfo returned {written} bytes (expected {InfoSize}).");
            }
            finally
            {
                if (added)
                    handle.DangerousRelease();
            }
        }

        // MacHandleInfo
        public static void EnsureAvailable()
        {
            if (s_procPidFdInfo == null)
                throw new PlatformNotSupportedException("proc_pidfdinfo is not available on this system.");
        }

    }


}
