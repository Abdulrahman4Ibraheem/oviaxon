
namespace OVIAXON.Infrastructure.Cloud.Google
{
    internal static class GoogleNetworkPolicy
    {
        public static class GoogleEndpointPolicy
        {
            public static bool IsHostAllowed(
                ReadOnlySpan<char> host,
                GoogleEndpointSecurityOptions policy,
                IReadOnlyCollection<string> serviceHosts,   // GoogleManagedServiceHostRegistry.GetHosts(serviceName)
                IReadOnlyCollection<string> customHosts)    // AllowedCustomHosts
            {
                return !policy.EnforceAllowedHosts
                    || GoogleHostMatcher.MatchesAny(host, serviceHosts)
                    || GoogleHostMatcher.MatchesAny(host, policy.GloballyAllowedHosts)
                    || GoogleHostMatcher.MatchesAny(host, customHosts);
            }
        };

        public static class IpAddressClassifier
        {


            public static bool IsPrivateOrLinkLocal(IPAddress address)
            {

                ArgumentNullException.ThrowIfNull(address);

                // 16 بايت تكفي IPv4 و IPv6 بدون أي Heap Allocation
                Span<byte> buffer = stackalloc byte[16];

                if (!address.TryWriteBytes(buffer, out int written))
                    return false;

                return written switch
                {
                    4 => IsPrivateOrLinkLocalIPv4(BinaryPrimitives.ReadUInt32BigEndian(buffer)),
                    16 => IsPrivateOrLinkLocalIPv6(buffer),
                    _ => false
                };
            }

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            private static bool IsPrivateOrLinkLocalIPv4(uint ip)
            {
                byte b0 = (byte)(ip >> 24);
                byte b1 = (byte)(ip >> 16);

                return b0 == 10
                    || b0 == 127
                    || (b0 == 172 && b1 is >= 16 and <= 31)
                    || (b0 == 192 && b1 == 168)
                    || (b0 == 169 && b1 == 254);
            }

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            private static bool IsPrivateOrLinkLocalIPv6(ReadOnlySpan<byte> bytes)
            {
                ulong hi = BinaryPrimitives.ReadUInt64BigEndian(bytes);
                ulong lo = BinaryPrimitives.ReadUInt64BigEndian(bytes.Slice(8));

                // ULA: fc00::/7
                if ((hi & 0xFE00000000000000UL) == 0xFC00000000000000UL)
                    return true;

                // Link-local: fe80::/10
                if ((hi & 0xFFC0000000000000UL) == 0xFE80000000000000UL)
                    return true;

                // Site-local: fec0::/10 — Deprecated لكن موجود في الأصل
                if ((hi & 0xFFC0000000000000UL) == 0xFEC0000000000000UL)
                    return true;

                // Loopback: ::1
                if (hi == 0 && lo == 1)
                    return true;

                // IPv4-Mapped IPv6: ::ffff:0:0/96
                if (hi == 0 && (lo & 0xFFFFFFFF00000000UL) == 0x0000FFFF00000000UL)
                    return IsPrivateOrLinkLocalIPv4((uint)lo);

                return false;

            }

        }

    }

}
