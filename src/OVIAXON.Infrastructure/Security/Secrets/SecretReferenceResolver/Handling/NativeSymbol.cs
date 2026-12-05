using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Security.Secrets
{
    /// <summary>
    /// Resolves exported symbols from the already-loaded C runtime of the current process.
    /// No library *name* is ever probed, so this works identically on glibc and musl
    /// (Alpine) and cannot be hijacked by a planted "libc.so" in a probing path.
    /// </summary>
    internal static class NativeSymbol
    {
        public static nint Resolve(string name) =>
            NativeLibrary.TryGetExport(NativeLibrary.GetMainProgramHandle(), name, out var address)
                ? address
                : nint.Zero;
    }

}
