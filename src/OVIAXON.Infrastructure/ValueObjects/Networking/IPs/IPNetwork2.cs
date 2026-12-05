
namespace OVIAXON.Infrastructure.ValueObjects.Networking
{


    // =================================================================================================
    // Region: CIDR Value Object
    // =================================================================================================

    /// <summary>
    /// شبكة CIDR غير قابلة للتعديل (عنوان + طول البادئة).
    /// <para>
    /// <b>الأداء:</b> كل المسارات الساخنة صفر تخصيص heap، عدا:
    /// <list type="bullet">
    ///   <item>تخصيص واحد لا مفرّ منه عند إنشاء <see cref="IPAddress"/> جديد من parse (إلا في حالة /0 و /full).</item>
    ///   <item>تخصيص واحد لا مفرّ منه عند <see cref="ToString()"/>.</item>
    /// </list>
    /// <b>الأمان:</b> بلا <c>unsafe</c>، بلا <c>fixed</c>، بلا pinning، بلا تسريب ذاكرة. حدود مفحوصة runtime.
    /// </para>
    /// </summary>
    public readonly record struct IPNetwork2(IPAddress Network, int PrefixLength)
        : IEquatable<IPNetwork2>, IFormattable, ISpanFormattable
    {
        // ═══════════════════════════════════════════════════════════════════
        //  Parsing
        // ═══════════════════════════════════════════════════════════════════

        /// <summary>
        /// Parse String value to IPNetwork2
        /// </summary>
        /// <param name="value"></param>
        /// <param name="network"></param>
        /// <returns></returns>
        public static bool TryParse(string? value, out IPNetwork2 network)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                network = default;
                return false;
            }
            return TryParse(value.AsSpan(), out network);
        }

        /// <summary>Zero-allocation overload.</summary>
        public static bool TryParse(ReadOnlySpan<char> value, out IPNetwork2 network)
        {
            network = default;

            // نقطة الفصل: '/' أول ظهور فقط. لا Split.
            int slash = value.IndexOf('/');
            if (slash <= 0 || slash == value.Length - 1)
                return false;

            // Trim على Span — صفر تخصيص (يطهّر المسافات ويمنع smuggling).
            ReadOnlySpan<char> addressPart = value[..slash].Trim();
            ReadOnlySpan<char> prefixPart = value[(slash + 1)..].Trim();

            if (addressPart.IsEmpty || prefixPart.IsEmpty) 
                return false;

            // IPAddress.TryParse(ReadOnlySpan) — .NET 7+، صفر تخصيص.
            if (!IPAddress.TryParse(addressPart, out IPAddress? address)) 
                return false;

            // int.TryParse(ReadOnlySpan) — صفر تخصيص.
            if (!int.TryParse(prefixPart, NumberStyles.None, CultureInfo.InvariantCulture, out int prefix))
                return false;

            // حيلة الـ uint: تلغي فرع "prefix < 0" (السالبة تُصبح > max).
            int max = address.AddressFamily == AddressFamily.InterNetwork ? 32 : 128;
            if ((uint)prefix > (uint)max) 
                return false;

            network = new IPNetwork2(CreateNetworkAddress(address, prefix), prefix);
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="FormatException"></exception>
        public static IPNetwork2 Parse(string value) =>
            TryParse(value, out IPNetwork2 r) ? r : throw new FormatException($"Invalid CIDR: '{value}'.");

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="FormatException"></exception>
        public static IPNetwork2 Parse(ReadOnlySpan<char> value) =>
            TryParse(value, out IPNetwork2 r) ? r : throw new FormatException($"Invalid CIDR: '{value.ToString()}'.");

        // ═══════════════════════════════════════════════════════════════════
        //  Containment
        // ═══════════════════════════════════════════════════════════════════

        /// <summary>
        /// 
        /// </summary>
        /// <param name="address"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public bool Contains(IPAddress address)
        {
            ArgumentNullException.ThrowIfNull(address);

            if (Network is null)
                throw new InvalidOperationException(
                    "IPNetwork2 is not initialized. Construct it via TryParse/Parse.");

            if (address.AddressFamily != Network.AddressFamily)
                return false;

            // stackalloc: صفر تخصيص heap لكلا العنوانين.
            Span<byte> candidate = stackalloc byte[16];
            Span<byte> network = stackalloc byte[16];

            if (!address.TryWriteBytes(candidate, out int candLen)) 
                return false;
            if (!Network.TryWriteBytes(network, out int netLen)) 
                return false;

            return PrefixEquals(
                candidate[..candLen],
                network[..netLen],
                PrefixLength);
        }

        /// <summary>حمولة ساخنة على المسار الأكثر تكراراً (مثلاً داخل حلقات).</summary>
        public bool Contains(ReadOnlySpan<byte> addressBytes, AddressFamily family)
        {
            if (Network is null)
                return false;
            if (family != Network.AddressFamily) 
                return false;

            Span<byte> network = stackalloc byte[16];
            if (!Network.TryWriteBytes(network, out int netLen))
                return false;

            return PrefixEquals(addressBytes, network[..netLen], PrefixLength);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static bool PrefixEquals(ReadOnlySpan<byte> a, ReadOnlySpan<byte> b, int prefix)
        {
            if (a.Length == 4)
                return Ipv4PrefixEquals(a, b, prefix);
            return Ipv6PrefixEquals(a, b, prefix);
        }

        /// <summary>IPv4: مقارنة uint واحدة.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static bool Ipv4PrefixEquals(ReadOnlySpan<byte> a, ReadOnlySpan<byte> b, int prefix)
        {
            uint av = BinaryPrimitives.ReadUInt32BigEndian(a);
            uint bv = BinaryPrimitives.ReadUInt32BigEndian(b);

            // prefix==0 ⇒ mask=0 (بدون هذا الفرع، الإزاحة بـ 32 غير معرّفة).
            uint mask = prefix == 0 ? 0u : uint.MaxValue << (32 - prefix);
            return (av & mask) == (bv & mask);
        }

        /// <summary>IPv6: قطعتا ulong + ذيل + بت جزئي.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static bool Ipv6PrefixEquals(ReadOnlySpan<byte> a, ReadOnlySpan<byte> b, int prefix)
        {
            int wholeBytes = prefix >>> 3;
            int remBits = prefix & 7;
            int chunks = wholeBytes >>> 3;

            if (chunks >= 1)
            {
                if (BinaryPrimitives.ReadUInt64BigEndian(a)
                 != BinaryPrimitives.ReadUInt64BigEndian(b))
                    return false;
            }
            if (chunks >= 2)
            {
                if (BinaryPrimitives.ReadUInt64BigEndian(a[8..])
                 != BinaryPrimitives.ReadUInt64BigEndian(b[8..]))
                    return false;
            }

            for (int i = chunks << 3; i < wholeBytes; i++)
                if (a[i] != b[i]) return false;

            if (remBits == 0) return true;

            byte mask = (byte)(0xFF << (8 - remBits));
            return (a[wholeBytes] & mask) == (b[wholeBytes] & mask);
        }

        // ═══════════════════════════════════════════════════════════════════
        //  Formatting
        // ═══════════════════════════════════════════════════════════════════

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            // 64 حرف يكفي IPv6 عادي (43) + zone id قصير.
            Span<char> buffer = stackalloc char[64];
            if (TryFormat(buffer, out int written))
                return new string(buffer[..written]);

            // مسار نادر: zone id طويل جداً. تخصيصان هنا مقبولان (cold path).
            return $"{Network}/{PrefixLength}";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="destination"></param>
        /// <param name="charsWritten"></param>
        /// <returns></returns>
        public bool TryFormat(Span<char> destination, out int charsWritten)
        {
            if (Network is null)
            {
                charsWritten = 0;
                return false;
            }

            // عبر الواجهة: متاح في كل .NET حديث (5+).
            var fmt = (ISpanFormattable)Network;
            if (!fmt.TryFormat(destination, out int netLen, ReadOnlySpan<char>.Empty, null))
            {
                charsWritten = 0;
                return false;
            }

            if (netLen + 4 > destination.Length) // '/' + 3 أرقام حدّ أقصى
            {
                charsWritten = 0;
                return false;
            }

            destination[netLen] = '/';
            int offset = netLen + 1;

            if (!PrefixLength.TryFormat(destination[offset..], out int prefixLen,
                format: default, provider: CultureInfo.InvariantCulture))
            {
                charsWritten = 0;
                return false;
            }

            charsWritten = offset + prefixLen;
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="format"></param>
        /// <param name="formatProvider"></param>
        /// <returns></returns>
        public string ToString(string? format, IFormatProvider? formatProvider) => ToString();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="destination"></param>
        /// <param name="charsWritten"></param>
        /// <param name="format"></param>
        /// <param name="provider"></param>
        /// <returns></returns>
        public bool TryFormat(
            Span<char> destination, out int charsWritten,
            ReadOnlySpan<char> format, IFormatProvider? provider)
            => TryFormat(destination, out charsWritten);

        // ═══════════════════════════════════════════════════════════════════
        //  Network-address masking (fast paths: /0 و /full بلا تخصيص)
        // ═══════════════════════════════════════════════════════════════════

        /// <summary>
        /// 
        /// </summary>
        /// <param name="address"></param>
        /// <param name="prefix"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        private static IPAddress CreateNetworkAddress(IPAddress address, int prefix)
        {
            int maxBits = address.AddressFamily == AddressFamily.InterNetwork ? 32 : 128;

            // /32 أو /128 ⇒ عنوان الشبكة = العنوان نفسه (reuse، صفر تخصيص).
            if (prefix == maxBits) return address;

            // /0 ⇒ أي عنوان (reuse لـ singletons).
            if (prefix == 0)
                return address.AddressFamily == AddressFamily.InterNetwork
                    ? IPAddress.Any
                    : IPAddress.IPv6Any;

            // بقية البادئات: stackalloc + تخصيص IPAddress واحد لا مفرّ منه.
            Span<byte> bytes = stackalloc byte[16];
            if (!address.TryWriteBytes(bytes, out int written))
                throw new InvalidOperationException("Failed to extract address bytes.");

            bytes = bytes[..written];
            int whole = prefix >>> 3;
            int rem = prefix & 7;

            if (rem != 0)
            {
                bytes[whole] &= (byte)(0xFF << (8 - rem));
                whole++;
            }
            bytes[whole..].Clear();

            return new IPAddress(bytes);
        }
    
    }


}
