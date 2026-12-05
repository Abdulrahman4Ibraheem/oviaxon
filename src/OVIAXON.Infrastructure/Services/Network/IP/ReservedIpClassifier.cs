using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace OVIAXON.Infrastructure.Services.Network
{

    /// <summary>
    /// Classifies IP addresses and hostnames against RFC-defined reserved ranges
    /// and known cloud metadata endpoints. Used for SSRF protection in credential
    /// acquisition flows.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This classifier is <b>conservative by default</b>: when in doubt, it reports
    /// an address as reserved. Callers should require an explicit opt-in to allow
    /// any address classified as reserved.
    /// </para>
    /// <para>
    /// Coverage:
    /// <list type="bullet">
    ///   <item>IPv4: loopback, private (RFC 1918), link-local (RFC 3927),
    ///         CGNAT (RFC 6598), TEST-NET 1/2/3, benchmarking, multicast,
    ///         broadcast, unspecified, and reserved (RFC 1112) blocks.</item>
    ///   <item>IPv6: loopback, link-local, site-local, unique-local (RFC 4193),
    ///         multicast, unspecified, and IPv4-mapped/6to4/Teredo tunnels
    ///         (unwrapped and re-classified).</item>
    ///   <item>Cloud metadata: AWS, GCP, Azure, Alibaba, Oracle, DigitalOcean,
    ///         IBM, Tencent, OpenStack.</item>
    /// </list>
    /// </para>
    /// </remarks>
    
    internal static class ReservedIpClassifier
    {
        // بناء FrozenSet مباشرة (لا HashSet وسيط)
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

        // Suffixes بدون نطاق كامل — لفحص subdomain
        private static readonly string[] MetadataSuffixes =
        [
            ".metadata.google.internal",
        
            ".metadata.goog",
        
            ".metadata.oraclecloud.com",
        ];

        private static readonly FrozenSet<IPAddress> MetadataIps = new[]
        {
            IPAddress.Parse("169.254.169.254"),

            IPAddress.Parse("fd00:ec2::254"),
    
            IPAddress.Parse("100.100.100.200"),
    
            IPAddress.Parse("192.0.0.192"),
    
            IPAddress.Parse("169.254.0.23"),
    
            IPAddress.Parse("169.254.169.123"),
    
            IPAddress.Parse("169.254.170.2"),
    
            IPAddress.Parse("169.254.170.23"),
    
        }.ToFrozenSet();

        // ═══════════════════════════════════════════════════════════════
        //  Public API — string overloads (للتوافق مع الاستدعاءات الحالية)
        // ═══════════════════════════════════════════════════════════════

        public static bool IsMetadataHost(string? host)
        {
            if (string.IsNullOrWhiteSpace(host)) 
                return false;
            return IsMetadataHostCore(host.AsSpan());
        }


        public static bool IsReservedOrPrivate(string? hostOrIp)
        {
            if (string.IsNullOrWhiteSpace(hostOrIp)) 
                return false;
            return IsReservedOrPrivateCore(hostOrIp.AsSpan());
        }

        // ═══════════════════════════════════════════════════════════════
        //  Public API — span overloads (zero-alloc من المتصل)
        // ═══════════════════════════════════════════════════════════════

        public static bool IsMetadataHost(ReadOnlySpan<char> host)
        {
            if (host.IsEmpty || host.IsWhiteSpace())
                return false;
            return IsMetadataHostCore(host);
        }

        public static bool IsReservedOrPrivate(ReadOnlySpan<char> hostOrIp)
        {
            if (hostOrIp.IsEmpty || hostOrIp.IsWhiteSpace()) 
                return false;
            return IsReservedOrPrivateCore(hostOrIp);
        }

        public static bool IsReservedOrPrivate(IPAddress ip)
        {
            ArgumentNullException.ThrowIfNull(ip);

            if (ip.IsIPv4MappedToIPv6)
                return IsReservedOrPrivate(ip.MapToIPv4());

            return ip.AddressFamily switch
            {
                AddressFamily.InterNetwork => IsReservedOrPrivateV4(ip),
                AddressFamily.InterNetworkV6 => IsReservedOrPrivateV6(ip),
                _ => true,
            };
        }

        // ═══════════════════════════════════════════════════════════════
        //  Core — span-only، بلا تخصيص
        // ═══════════════════════════════════════════════════════════════

        private static bool IsMetadataHostCore(ReadOnlySpan<char> host)
        {
            var normalized = NormalizeHost(host);
            if (normalized.IsEmpty) 
                return false;

            // 1) مطابقة تامة — via alternate lookup (zero-alloc في .NET 9+)
            var lookup = MetadataHostnames.GetAlternateLookup<ReadOnlySpan<char>>();
            if (lookup.Contains(normalized))
                return true;

            // 2) subdomain suffixes — Iteration صغيرة (3 فقط)
            foreach (var suffix in MetadataSuffixes)
            {
                if (normalized.EndsWith(suffix.AsSpan(), StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            // 3) IP form
            return IPAddress.TryParse(normalized, out var ip) && MetadataIps.Contains(ip);
        }

        private static bool IsReservedOrPrivateCore(ReadOnlySpan<char> hostOrIp)
        {
            var normalized = NormalizeHost(hostOrIp);
            return !normalized.IsEmpty
                && IPAddress.TryParse(normalized, out var ip)
                && IsReservedOrPrivate(ip);
        }

        // ── IPv4 ──

        private static bool IsReservedOrPrivateV4(IPAddress ip)
        {
            Span<byte> b = stackalloc byte[4];
            if (!ip.TryWriteBytes(b, out _)) 
                return true;

            byte b0 = b[0], b1 = b[1], b2 = b[2];

            if (b0 == 0) 
                return true;                       // 0.0.0.0/8
            if (b0 == 10)
                return true;                       // 10/8
            if (b0 == 100 && (uint)(b1 - 64) <= 63)
                return true; // 100.64/10 (CGNAT)
            if (b0 == 127)
                return true;                       // 127/8
            if (b0 == 169 && b1 == 254)
                return true;           // 169.254/16
            if (b0 == 172 && (uint)(b1 - 16) <= 15) 
                return true; // 172.16/12
            if (b0 == 192 && b1 == 0 && b2 == 0) 
                return true; // 192.0.0/24
            if (b0 == 192 && b1 == 0 && b2 == 2)
                return true; // TEST-NET-1
            if (b0 == 192 && b1 == 88 && b2 == 99)
                return true; // 6to4 relay
            if (b0 == 192 && b1 == 168)
                return true; // 192.168/16
            if (b0 == 198 && (b1 == 18 || b1 == 19))
                return true; // 198.18/15
            if (b0 == 198 && b1 == 51 && b2 == 100)
                return true; // TEST-NET-2
            if (b0 == 203 && b1 == 0 && b2 == 113)
                return true; // TEST-NET-3
            if (b0 >= 224)
                return true;                        // multicast + reserved

            return false;
        }

        // ── IPv6 ──

        private static bool IsReservedOrPrivateV6(IPAddress ip)
        {
            if (ip.Equals(IPAddress.IPv6Any))
                return true;
            if (IPAddress.IsLoopback(ip)) 
                return true;
            if (ip.IsIPv6LinkLocal)
                return true;
            if (ip.IsIPv6SiteLocal) 
                return true;
            if (ip.IsIPv6Multicast)
                return true;
            if (ip.IsIPv6Teredo) 
                return true;   // block by default

            Span<byte> v6 = stackalloc byte[16];
            if (!ip.TryWriteBytes(v6, out _))
                return true;

            // 6to4 2002::/16 — unwrap + reclassify
            if (v6[0] == 0x20 && v6[1] == 0x02)
            {
                Span<byte> embedded = stackalloc byte[4] { v6[2], v6[3], v6[4], v6[5] };
                var embeddedIp = new IPAddress(embedded);
                return IsReservedOrPrivateV4(embeddedIp);
            }

            // fc00::/7 (ULA)
            if ((v6[0] & 0xFE) == 0xFC)
                return true;

            return false;
        }

        // ── Normalize — span-only، صفر تخصيص ──

        private static ReadOnlySpan<char> NormalizeHost(ReadOnlySpan<char> host)
        {
            host = host.Trim();
            if (host.Length >= 2 && host[0] == '[' && host[^1] == ']')
                host = host[1..^1];
            if (host.Length > 1 && host[^1] == '.')
                host = host[..^1];
            return host;
        }
    
    }

}


