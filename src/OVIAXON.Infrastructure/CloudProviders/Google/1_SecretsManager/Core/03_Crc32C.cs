// ==================================================
// FILE: Crc32C.cs
// CRC32C (Castagnoli) used to verify Google Secret Manager payload integrity.
// Hardware paths: SSE4.2 (x86/x64) and ARM CRC32. Portable table fallback otherwise.
// Self-test vector: Compute("123456789") == 0xE3069283.
// ==================================================

using System.Buffers.Binary;
using System.Runtime.Intrinsics.X86;

namespace OVIAXON.Infrastructure.Cloud.Google
{
    internal static class Crc32C
    {
        private const uint ReflectedPolynomial = 0x82F63B78;
        private static readonly uint[] Table = BuildTable();

        public static uint Compute(ReadOnlySpan<byte> data)
        {
            uint crc = uint.MaxValue;

            if (Sse42.X64.IsSupported)
            {
                ulong wide = crc;
                while (data.Length >= 8)
                {
                    wide = Sse42.X64.Crc32(wide, BinaryPrimitives.ReadUInt64LittleEndian(data));
                    data = data.Slice(8);
                }

                crc = (uint)wide;
                if (data.Length >= 4)
                {
                    crc = Sse42.Crc32(crc, BinaryPrimitives.ReadUInt32LittleEndian(data));
                    data = data.Slice(4);
                }

                foreach (var b in data)
                    crc = Sse42.Crc32(crc, b);
            }
            else if (Sse42.IsSupported)
            {
                while (data.Length >= 4)
                {
                    crc = Sse42.Crc32(crc, BinaryPrimitives.ReadUInt32LittleEndian(data));
                    data = data.Slice(4);
                }

                foreach (var b in data)
                    crc = Sse42.Crc32(crc, b);
            }
            else if (System.Runtime.Intrinsics.Arm.Crc32.Arm64.IsSupported)
            {
                while (data.Length >= 8)
                {
                    crc = System.Runtime.Intrinsics.Arm.Crc32.Arm64.ComputeCrc32C(
                        crc, BinaryPrimitives.ReadUInt64LittleEndian(data));
                    data = data.Slice(8);
                }

                foreach (var b in data)
                    crc = System.Runtime.Intrinsics.Arm.Crc32.ComputeCrc32C(crc, b);
            }
            else
            {
                var table = Table;
                foreach (var b in data)
                    crc = table[(crc ^ b) & 0xFF] ^ (crc >> 8);
            }

            return ~crc;
        }

        private static uint[] BuildTable()
        {
            var table = new uint[256];
            for (uint i = 0; i < table.Length; i++)
            {
                var c = i;
                for (var bit = 0; bit < 8; bit++)
                    c = (c & 1) != 0 ? (c >> 1) ^ ReflectedPolynomial : c >> 1;
                table[i] = c;
            }

            return table;

        }

    }

}

