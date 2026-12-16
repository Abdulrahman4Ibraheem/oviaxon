
namespace OVIAXON.Infrastructure.Services.Network
{


    /// <summary>
    /// Single source of truth for IP address and hostname classification
    /// against RFC-defined reserved ranges and cloud metadata endpoints.
    /// Used for SSRF protection across the entire infrastructure.
    /// </summary>
    /// <remarks>
    /// <para><b>Two classification modes:</b></para>
    /// <list type="bullet">
    ///   <item><b>Narrow</b> — see cref="IsPrivateOrLinkLocal": RFC 1918,
    ///         link-local (RFC 3927), loopback, CGNAT (RFC 6598), unspecified.</item>
    ///   <item><b>Broad</b> — see cref="IsReservedOrNonPublic": everything in
    ///         narrow, plus TEST-NET 1/2/3, benchmarking, 6to4 relay, multicast,
    ///         broadcast, IETF protocol assignments, and all other non-global
    ///         ranges. This is the correct default for SSRF protection.</item>
    /// </list>
    /// <para>
    /// Thread-safe by design: all members are <c>static</c>, pure, and operate on
    /// immutable <see cref="FrozenSet{T}"/>. Zero-allocation for IPv4 fast paths.
    /// </para>
    /// </remarks>
    internal static class ReservedIpClassifier
    {
        // ═══════════════════════════════════════════════════════════════
        //  Cloud metadata
        // ═══════════════════════════════════════════════════════════════

        private static readonly FrozenSet<string> MetadataHostnames = new[]
        {
            "metadata.google.internal",
            "metadata.goog",
            "instance-data",
            "metadata",
            "metadata.oraclecloud.com",
            "kubernetes.default.svc",
            "kubernetes.default",
        }.ToFrozenSet(StringComparer.OrdinalIgnoreCase);

        // Cached alternate lookup — avoids GetAlternateLookup() on every call
        private static readonly FrozenSet<string>.AlternateLookup<ReadOnlySpan<char>> MetadataLookup
            = MetadataHostnames.GetAlternateLookup<ReadOnlySpan<char>>();

        private static readonly string[] MetadataSuffixes =
        [
            ".metadata.google.internal",
            ".metadata.goog",
            ".metadata.oraclecloud.com",
        ];

        private static readonly FrozenSet<IPAddress> MetadataIps = new[]
        {
            IPAddress.Parse("169.254.169.254"), // AWS / Azure / GCP / OpenStack / Oracle
            IPAddress.Parse("fd00:ec2::254"),   // AWS IPv6
            IPAddress.Parse("100.100.100.200"), // Alibaba
            IPAddress.Parse("192.0.0.192"),     // Oracle Cloud
            IPAddress.Parse("169.254.0.23"),    // Tencent
            IPAddress.Parse("169.254.169.123"), // OpenStack
            IPAddress.Parse("169.254.170.2"),   // AWS ECS
            IPAddress.Parse("169.254.170.23"),  // AWS ECS (Fargate)
        }.ToFrozenSet();

        // ═══════════════════════════════════════════════════════════════
        //  Metadata API
        // ═══════════════════════════════════════════════════════════════

        public static bool IsMetadataHost(string? host)
        {
            if (string.IsNullOrWhiteSpace(host))
                return false;
            return IsMetadataHostCore(host.AsSpan());
        }

        public static bool IsMetadataHost(ReadOnlySpan<char> host)
        {
            if (host.IsEmpty || host.IsWhiteSpace())
                return false;
            return IsMetadataHostCore(host);
        }

        public static bool IsMetadataIp(IPAddress ip)
        {
            ArgumentNullException.ThrowIfNull(ip);
            if (ip.IsIPv4MappedToIPv6)
                ip = ip.MapToIPv4();
            return MetadataIps.Contains(ip);
        }

        // ═══════════════════════════════════════════════════════════════
        //  IPv4 — fastest path (single branch on first byte)
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Narrow: RFC 1918 private, link-local, loopback, CGNAT, unspecified.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsPrivateOrLinkLocal(byte b0, byte b1, byte b2, byte b3)
        {
            return b0 == 0                            // 0.0.0.0/8
                || b0 == 10                           // 10.0.0.0/8
                || b0 == 127                          // 127.0.0.0/8
                || (b0 == 100 && (b1 & 0xC0) == 64)   // 100.64.0.0/10 (CGNAT)
                || (b0 == 169 && b1 == 254)           // 169.254.0.0/16
                || (b0 == 172 && (b1 & 0xF0) == 16)   // 172.16.0.0/12
                || (b0 == 192 && b1 == 168);          // 192.168.0.0/16
        }

        /// <summary>
        /// Broad: any non-global range — correct default for SSRF protection.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsReservedOrNonPublic(byte b0, byte b1, byte b2, byte b3)
        {
            if (IsPrivateOrLinkLocal(b0, b1, b2, b3))
                return true;

            if (b0 >= 224)                                  // multicast + reserved + broadcast
                return true;                            
            if (b0 == 192 && b1 == 0 && b2 == 0)            // 192.0.0.0/24 (IETF assignments)
                return true;      
            if (b0 == 192 && b1 == 0 && b2 == 2)            // 192.0.2.0/24 (TEST-NET-1)
                return true;      
            if (b0 == 192 && b1 == 88 && b2 == 99)          // 192.88.99.0/24 (6to4 relay)
                return true;    
            if (b0 == 198 && (b1 == 18 || b1 == 19))        // 198.18.0.0/15 (benchmarking)
                return true;  
            if (b0 == 198 && b1 == 51 && b2 == 100)         // 198.51.100.0/24 (TEST-NET-2)
                return true;   
            if (b0 == 203 && b1 == 0 && b2 == 113)          // 203.0.113.0/24 (TEST-NET-3)
                return true;    

            return false;
        }

        // ═══════════════════════════════════════════════════════════════
        //  IPAddress overloads
        // ═══════════════════════════════════════════════════════════════

        public static bool IsPrivateOrLinkLocal(IPAddress ip)
        {
            ArgumentNullException.ThrowIfNull(ip);
            if (ip.IsIPv4MappedToIPv6) ip = ip.MapToIPv4();

            return ip.AddressFamily switch
            {
                AddressFamily.InterNetwork => IsPrivateOrLinkLocalV4(ip),
                AddressFamily.InterNetworkV6 => IsPrivateOrLinkLocalV6(ip),
                _ => false,
            };
        }

        public static bool IsReservedOrNonPublic(IPAddress ip)
        {
            ArgumentNullException.ThrowIfNull(ip);
            if (ip.IsIPv4MappedToIPv6)
                ip = ip.MapToIPv4();

            return ip.AddressFamily switch
            {
                AddressFamily.InterNetwork => IsReservedV4(ip),
                AddressFamily.InterNetworkV6 => IsReservedV6(ip),
                _ => true, // unknown family → conservative: treat as reserved
            };
        }

        // ═══════════════════════════════════════════════════════════════
        //  Span overloads — zero-alloc end-to-end
        // ═══════════════════════════════════════════════════════════════

        public static bool IsPrivateOrLinkLocal(ReadOnlySpan<char> hostOrIp)
        {
            if (hostOrIp.IsEmpty || hostOrIp.IsWhiteSpace())
                return false;
            ReadOnlySpan<char> normalized = NormalizeHost(hostOrIp);
            if (normalized.IsEmpty)
                return false;

            if (TryParseIPv4(normalized, out byte b0, out byte b1, out byte b2, out byte b3))
                return IsPrivateOrLinkLocal(b0, b1, b2, b3);

            return IPAddress.TryParse(normalized, out IPAddress? ip)
                && IsPrivateOrLinkLocal(ip);
        }

        public static bool IsReservedOrNonPublic(ReadOnlySpan<char> hostOrIp)
        {
            if (hostOrIp.IsEmpty || hostOrIp.IsWhiteSpace())
                return false;
            ReadOnlySpan<char> normalized = NormalizeHost(hostOrIp);
            if (normalized.IsEmpty)
                return false;

            if (TryParseIPv4(normalized, out byte b0, out byte b1, out byte b2, out byte b3))
                return IsReservedOrNonPublic(b0, b1, b2, b3);

            return IPAddress.TryParse(normalized, out IPAddress? ip)
                && IsReservedOrNonPublic(ip);
        }

        // ═══════════════════════════════════════════════════════════════
        //  String overloads
        // ═══════════════════════════════════════════════════════════════

        public static bool IsPrivateOrLinkLocal(string? hostOrIp)
            => !string.IsNullOrWhiteSpace(hostOrIp) && IsPrivateOrLinkLocal(hostOrIp.AsSpan());

        public static bool IsReservedOrNonPublic(string? hostOrIp)
            => !string.IsNullOrWhiteSpace(hostOrIp) && IsReservedOrNonPublic(hostOrIp.AsSpan());

        // ═══════════════════════════════════════════════════════════════
        //  Legacy aliases — kept for source compat, marked Obsolete
        // ═══════════════════════════════════════════════════════════════

        [Obsolete("Use IsReservedOrNonPublic (SSRF) or IsPrivateOrLinkLocal (RFC1918).")]
        public static bool IsReservedOrPrivate(string? hostOrIp) => IsReservedOrNonPublic(hostOrIp);

        [Obsolete("Use IsReservedOrNonPublic (SSRF) or IsPrivateOrLinkLocal (RFC1918).")]
        public static bool IsReservedOrPrivate(ReadOnlySpan<char> hostOrIp) => IsReservedOrNonPublic(hostOrIp);

        [Obsolete("Use IsReservedOrNonPublic (SSRF) or IsPrivateOrLinkLocal (RFC1918).")]
        public static bool IsReservedOrPrivate(IPAddress ip) => IsReservedOrNonPublic(ip);

        // ═══════════════════════════════════════════════════════════════
        //  Helpers (future policy building blocks)
        // ═══════════════════════════════════════════════════════════════

        public static bool IsLoopback(IPAddress ip)
        {
            ArgumentNullException.ThrowIfNull(ip);
            if (ip.IsIPv4MappedToIPv6) ip = ip.MapToIPv4();
            return IPAddress.IsLoopback(ip);
        }

        public static bool IsCgnat(IPAddress ip)
        {
            ArgumentNullException.ThrowIfNull(ip);
            if (ip.IsIPv4MappedToIPv6)
                ip = ip.MapToIPv4();
            if (ip.AddressFamily != AddressFamily.InterNetwork)
                return false;

            Span<byte> b = stackalloc byte[4];
            if (!ip.TryWriteBytes(b, out int written) || written != 4)
                return false;
            return b[0] == 100 && (b[1] & 0xC0) == 64;
        }

        public static bool IsCloudMetadata(IPAddress ip)
            => IsMetadataIp(ip);

        // ═══════════════════════════════════════════════════════════════
        //  Fast IPv4 parser — public for hot-path callers (evaluator)
        // ═══════════════════════════════════════════════════════════════

        public static bool TryParseIPv4(
            ReadOnlySpan<char> s,
            out byte b0, out byte b1, out byte b2, out byte b3)
        {

            b0 = b1 = b2 = b3 = 0;
            int i = 0;
            if (!TryParseOctet(s, ref i, out b0))
                return false;

            if (i >= s.Length || s[i] != '.')
                return false;

            i++;
            if (!TryParseOctet(s, ref i, out b1))
                return false;

            if (i >= s.Length || s[i] != '.')
                return false;

            i++;
            if (!TryParseOctet(s, ref i, out b2))
                return false;

            if (i >= s.Length || s[i] != '.')
                return false;

            i++;
            if (!TryParseOctet(s, ref i, out b3))
                return false;

            return i == s.Length;
        }

        // ═══════════════════════════════════════════════════════════════
        //  Internals
        // ═══════════════════════════════════════════════════════════════

        private static bool IsMetadataHostCore(ReadOnlySpan<char> host)
        {
            ReadOnlySpan<char> normalized = NormalizeHost(host);
            if (normalized.IsEmpty)
                return false;

            if (MetadataLookup.Contains(normalized))
                return true;

            foreach (string suffix in MetadataSuffixes)
            {
                if (normalized.EndsWith(suffix.AsSpan(), StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return IPAddress.TryParse(normalized, out IPAddress? ip) && IsMetadataIp(ip);
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static bool TryParseOctet(ReadOnlySpan<char> s, ref int i, out byte value)
        {
            value = 0;
            int start = i;
            while (i < s.Length)
            {
                char c = s[i];
                if ((uint)(c - '0') > 9u)
                    break;
                int v = value * 10 + (c - '0');
                if (v > 255)
                    return false;
                value = (byte)v;
                i++;
            }
            int len = i - start;
            if (len is 0 or > 3)
                return false;
            if (len > 1 && s[start] == '0')
                return false; // reject leading zeros
            return true;
        }

        private static bool IsPrivateOrLinkLocalV4(IPAddress ip)
        {
            Span<byte> b = stackalloc byte[4];
            if (!ip.TryWriteBytes(b, out int written) || written != 4)
                return false;

            return IsPrivateOrLinkLocal(b[0], b[1], b[2], b[3]);
        }

        private static bool IsReservedV4(IPAddress ip)
        {
            Span<byte> b = stackalloc byte[4];
            if (!ip.TryWriteBytes(b, out int written) || written != 4)
                return true;

            return IsReservedOrNonPublic(b[0], b[1], b[2], b[3]);
        }

        private static bool IsPrivateOrLinkLocalV6(IPAddress ip)
        {
            Span<byte> v6 = stackalloc byte[16];
            if (!ip.TryWriteBytes(v6, out int written) || written != 16)
                return false;

            // Defensive: IPv4-mapped (caller usually maps first)
            if (IsIPv4MappedV6(v6))
                return IsPrivateOrLinkLocal(v6[12], v6[13], v6[14], v6[15]);

            // ::/96 — includes ::, ::1, and deprecated IPv4-compatible ::x.x.x.x
            if (IsFirst12Zero(v6))
                return IsPrivateOrLinkLocal(v6[12], v6[13], v6[14], v6[15]);

            if ((v6[0] & 0xFE) == 0xFC)                             // fc00::/7 (ULA)
                return true;                       
            if (v6[0] == 0xFE && (v6[1] & 0xC0) == 0x80)            // fe80::/10 (link-local)
                return true;      
            if (v6[0] == 0xFE && (v6[1] & 0xC0) == 0xC0)            // fec0::/10 (site-local, deprecated)
                return true;      
            return false;
        }

        private static bool IsReservedV6(IPAddress ip)
        {
            if (ip.Equals(IPAddress.IPv6Any))
                return true;

            Span<byte> v6 = stackalloc byte[16];
            if (!ip.TryWriteBytes(v6, out int written) || written != 16)
                return true;

            if (IsIPv4MappedV6(v6))
                return IsReservedOrNonPublic(v6[12], v6[13], v6[14], v6[15]);

            if (IsFirst12Zero(v6))
                return IsReservedOrNonPublic(v6[12], v6[13], v6[14], v6[15]);

            if ((v6[0] & 0xFE) == 0xFC)                     // fc00::/7 (ULA)
                return true;                       
            if (v6[0] == 0xFE && (v6[1] & 0xC0) == 0x80)    // fe80::/10
                return true;      
            if (v6[0] == 0xFE && (v6[1] & 0xC0) == 0xC0)    // fec0::/10
                return true;      
            if (v6[0] == 0xFF)                              // ff00::/8 (multicast)
                return true;                                

            // 2002::/16 (6to4) — unwrap and reclassify
            if (v6[0] == 0x20 && v6[1] == 0x02)
                return IsReservedOrNonPublic(v6[2], v6[3], v6[4], v6[5]);

            // 2001::/23 — IETF Protocol Assignments (Teredo, ORCHID, Benchmarking, AMT, …)
            if (v6[0] == 0x20 && v6[1] == 0x01 && v6[2] <= 0x01)
                return true;

            // 2001:db8::/32 — Documentation
            if (v6[0] == 0x20 && v6[1] == 0x01 && v6[2] == 0x0D && v6[3] == 0xB8)
                return true;

            // 3fff::/20 — Documentation (RFC 9637)
            if (v6[0] == 0x3F && v6[1] == 0xFF && (v6[2] & 0xF0) == 0x00)
                return true;

            // 64:ff9b::/96 — NAT64 (well-known)
            if (v6[0] == 0x00 && v6[1] == 0x64 && v6[2] == 0xFF && v6[3] == 0x9B
                && v6[4] == 0 && v6[5] == 0 && v6[6] == 0 && v6[7] == 0
                && v6[8] == 0 && v6[9] == 0 && v6[10] == 0 && v6[11] == 0)
                return true;

            // 100::/64 — Discard-Only (RFC 6666)
            if (v6[0] == 0x01 && v6[1] == 0x00
                && v6[2] == 0 && v6[3] == 0 && v6[4] == 0 && v6[5] == 0 && v6[6] == 0 && v6[7] == 0)
                return true;
            // --------------
            // 64:ff9b:1::/48 — local-use NAT64 (RFC 8215)
            if (v6[0] == 0x00 && v6[1] == 0x64 && v6[2] == 0xFF && v6[3] == 0x9B && v6[4] == 0x00 && v6[5] == 0x01)
                return true;

            // 5f00::/16 — SRv6 SIDs
            if (v6[0] == 0x5F && v6[1] == 0x00)
                return true;

            // ::ffff:0:0:0/96 — SIIT (IPv4-translated)
            if (BinaryPrimitives.ReadUInt64BigEndian(v6) == 0
                && BinaryPrimitives.ReadUInt32BigEndian(v6.Slice(8)) == 0xFFFF0000u)
                return IsReservedOrNonPublic(v6[12], v6[13], v6[14], v6[15]);
            // --------------
            return false;
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static bool IsIPv4MappedV6(ReadOnlySpan<byte> v6)
        {
            ulong hi = BinaryPrimitives.ReadUInt64BigEndian(v6);
            uint mid = BinaryPrimitives.ReadUInt32BigEndian(v6.Slice(8));
            return hi == 0 && mid == 0x0000FFFF;
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static bool IsFirst12Zero(ReadOnlySpan<byte> v6)
        {
            ulong hi = BinaryPrimitives.ReadUInt64BigEndian(v6);
            uint mid = BinaryPrimitives.ReadUInt32BigEndian(v6.Slice(8));
            return hi == 0 && mid == 0;
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static ReadOnlySpan<char> NormalizeHost(ReadOnlySpan<char> host)
        {
            host = host.Trim();
            if (host.Length >= 2 && host[0] == '[' && host[^1] == ']')
                host = host[1..^1];
            host = host.TrimEnd('.');
            return host;
        }

    }

}


