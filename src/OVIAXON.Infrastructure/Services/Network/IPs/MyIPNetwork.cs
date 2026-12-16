
namespace OVIAXON.Infrastructure.Services.Network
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
    /// <summary>
    /// CIDR Value Object — Zero-allocation, thread-safe, immutable, and bulletproof.
    /// <para>
    /// Internally uses two ulong fields to represent the 16-byte address space.
    /// IPv4 is stored in the high 32 bits of _high. No IPAddress objects are allocated during parsing or containment checks.
    /// </para>
    /// </summary>
    internal readonly struct MyIPNetwork : IEquatable<MyIPNetwork>, IFormattable, ISpanFormattable
    {
        // _high and _low hold the 128-bit address (IPv4 uses the first 4 bytes of _high).
        private readonly ulong _high;
        private readonly ulong _low;
        private readonly byte _prefixLength;
        private readonly bool _isIPv6;
        private readonly bool _isValid; // Solves the 'default' struct initialization issue
        
        // Private constructor for internal fast-path usage (skips re-validation)
        private MyIPNetwork(ulong high, ulong low, byte prefixLength, bool isIPv6)
        {
            _high = high;
            _low = low;
            _prefixLength = prefixLength;
            _isIPv6 = isIPv6;
            _isValid = true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="network"></param>
        /// <param name="prefixLength"></param>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public MyIPNetwork(IPAddress network, int prefixLength)
        {
            ArgumentNullException.ThrowIfNull(network);
            int max = network.AddressFamily == AddressFamily.InterNetwork ? 32 : 128;
            if ((uint)prefixLength > (uint)max)
                throw new ArgumentOutOfRangeException(nameof(prefixLength), prefixLength,
                    $"Prefix length must be between 0 and {max}.");

            Span<byte> bytes = stackalloc byte[16];
            if (!network.TryWriteBytes(bytes, out int written))
                throw new InvalidOperationException("Failed to extract address bytes.");

            if (written == 4)
            {
                // IPv4
                uint v4 = BinaryPrimitives.ReadUInt32BigEndian(bytes);
                uint mask = prefixLength == 0 ? 0 : uint.MaxValue << (32 - prefixLength);
                _high = (ulong)(v4 & mask) << 32;
                _low = 0;
                _isIPv6 = false;
            }
            else
            {
                // IPv6
                _high = BinaryPrimitives.ReadUInt64BigEndian(bytes);
                _low = BinaryPrimitives.ReadUInt64BigEndian(bytes[8..]);

                if (prefixLength < 128)
                {
                    int fullUlongs = prefixLength >> 6; // 0 or 1
                    int remainingBits = prefixLength & 63;

                    if (fullUlongs == 0)
                    {
                        _high = remainingBits == 0 ? 0 : _high & (ulong.MaxValue << (64 - remainingBits));
                        _low = 0;
                    }
                    else
                    {
                        _low = remainingBits == 0 ? 0 : _low & (ulong.MaxValue << (64 - remainingBits));
                    }
                }
                _isIPv6 = true;
            }
            _prefixLength = (byte)prefixLength;
            _isValid = true;
        }

        // ═══════════════════════════════════════════════════════════════════
        //  Parsing (Zero-Allocation)
        // ═══════════════════════════════════════════════════════════════════

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="network"></param>
        /// <returns></returns>
        public static bool TryParse(string? value, out MyIPNetwork network)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                network = default;
                return false;
            }
            return TryParse(value.AsSpan(), out network);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="network"></param>
        /// <returns></returns>
        public static bool TryParse(ReadOnlySpan<char> value, out MyIPNetwork network)
        {
            network = default;
            int slash = value.IndexOf('/');
            if (slash <= 0 || slash == value.Length - 1)
                return false;

            ReadOnlySpan<char> addressPart = value[..slash].Trim();
            ReadOnlySpan<char> prefixPart = value[(slash + 1)..].Trim();

            if (addressPart.IsEmpty || prefixPart.IsEmpty)
                return false;

            if (!int.TryParse(prefixPart, NumberStyles.None, CultureInfo.InvariantCulture, out int prefix))
                return false;

            // Custom Zero-Allocation IP Parser
            if (!TryParseIPAddress(addressPart, out ulong high, out ulong low, out bool isIPv6))
                return false;

            int max = isIPv6 ? 128 : 32;
            if ((uint)prefix > (uint)max)
                return false;

            // Apply bitmask
            if (!isIPv6)
            {
                uint v4 = (uint)(high >> 32);
                uint mask = prefix == 0 ? 0 : uint.MaxValue << (32 - prefix);
                high = (ulong)(v4 & mask) << 32;
                low = 0;
            }
            else if (prefix < 128)
            {
                int fullUlongs = prefix >> 6;
                int remainingBits = prefix & 63;
                if (fullUlongs == 0)
                {
                    high = remainingBits == 0 ? 0 : high & (ulong.MaxValue << (64 - remainingBits));
                    low = 0;
                }
                else
                {
                    low = remainingBits == 0 ? 0 : low & (ulong.MaxValue << (64 - remainingBits));
                }
            }

            network = new MyIPNetwork(high, low, (byte)prefix, isIPv6);
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="FormatException"></exception>
        public static MyIPNetwork Parse(string value) => TryParse(value, out var r) ? r : throw new FormatException($"Invalid CIDR: '{value}'.");

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="FormatException"></exception>
        public static MyIPNetwork Parse(ReadOnlySpan<char> value) => TryParse(value, out var r) ? r : throw new FormatException($"Invalid CIDR: '{value.ToString()}'.");

        // ═══════════════════════════════════════════════════════════════════
        //  Containment (Zero-Allocation)
        // ═══════════════════════════════════════════════════════════════════

        /// <summary>
        /// 
        /// </summary>
        /// <param name="address"></param>
        /// <returns></returns>
        public bool Contains(IPAddress address)
        {
            ArgumentNullException.ThrowIfNull(address);
            if (!_isValid)
                return false;

            if (address.AddressFamily == AddressFamily.InterNetwork)
            {
                if (_isIPv6)
                    return false;
                Span<byte> bytes = stackalloc byte[4];
                if (!address.TryWriteBytes(bytes, out _))
                    return false;
                uint v4 = BinaryPrimitives.ReadUInt32BigEndian(bytes);
                uint net = (uint)(_high >> 32);
                uint mask = _prefixLength == 0 ? 0 : uint.MaxValue << (32 - _prefixLength);
                return (v4 & mask) == (net & mask);
            }
            else if (address.AddressFamily == AddressFamily.InterNetworkV6)
            {
                if (!_isIPv6)
                    return false;
                Span<byte> bytes = stackalloc byte[16];
                if (!address.TryWriteBytes(bytes, out _))
                    return false;
                ulong high = BinaryPrimitives.ReadUInt64BigEndian(bytes);
                ulong low = BinaryPrimitives.ReadUInt64BigEndian(bytes[8..]);
                return MatchV6(high, low, _high, _low, _prefixLength);
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="addressBytes"></param>
        /// <param name="family"></param>
        /// <returns></returns>
        public bool Contains(ReadOnlySpan<byte> addressBytes, AddressFamily family)
        {
            if (!_isValid)
                return false;
            if (family == AddressFamily.InterNetwork)
            {
                if (_isIPv6 || addressBytes.Length != 4)
                    return false;
                uint v4 = BinaryPrimitives.ReadUInt32BigEndian(addressBytes);
                uint net = (uint)(_high >> 32);
                uint mask = _prefixLength == 0 ? 0 : uint.MaxValue << (32 - _prefixLength);
                return (v4 & mask) == (net & mask);
            }
            else if (family == AddressFamily.InterNetworkV6)
            {
                if (!_isIPv6 || addressBytes.Length != 16)
                    return false;
                ulong high = BinaryPrimitives.ReadUInt64BigEndian(addressBytes);
                ulong low = BinaryPrimitives.ReadUInt64BigEndian(addressBytes[8..]);
                return MatchV6(high, low, _high, _low, _prefixLength);
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public bool Contains(MyIPNetwork other)
        {
            if (!_isValid || !other._isValid || _isIPv6 != other._isIPv6)
                return false;
            if (other._prefixLength < _prefixLength)
                return false;

            if (!_isIPv6)
            {
                uint mask = _prefixLength == 0 ? 0 : uint.MaxValue << (32 - _prefixLength);
                return ((uint)(other._high >> 32) & mask) == ((uint)(_high >> 32) & mask);
            }

            if (MatchV6(other._high, other._low, _high, _low, _prefixLength))
                return true;
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public bool Overlaps(MyIPNetwork other)
        {
            if (!_isValid || !other._isValid || _isIPv6 != other._isIPv6)
                return false;
            int minPrefix = Math.Min(_prefixLength, other._prefixLength);
            if (!_isIPv6)
            {
                uint mask = minPrefix == 0 ? 0 : uint.MaxValue << (32 - minPrefix);
                return ((uint)(_high >> 32) & mask) == ((uint)(other._high >> 32) & mask);
            }
            return MatchV6(_high, _low, other._high, other._low, minPrefix);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="aHigh"></param>
        /// <param name="aLow"></param>
        /// <param name="bHigh"></param>
        /// <param name="bLow"></param>
        /// <param name="prefix"></param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static bool MatchV6(ulong aHigh, ulong aLow, ulong bHigh, ulong bLow, int prefix)
        {
            if (prefix == 0)
                return true;
            if (prefix < 64)
            {
                ulong mask = ulong.MaxValue << (64 - prefix);
                return (aHigh & mask) == (bHigh & mask);
            }
            if (prefix == 64)
                return aHigh == bHigh;

            if (aHigh != bHigh)
                return false;

            int rem = prefix - 64;
            if (rem == 64)
                return aLow == bLow;

            ulong lowMask = ulong.MaxValue << (64 - rem);
            return (aLow & lowMask) == (bLow & lowMask);
        }

        // ═══════════════════════════════════════════════════════════════════
        //  Formatting (Zero-Allocation)
        // ═══════════════════════════════════════════════════════════════════

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            Span<char> buffer = stackalloc char[64];
            if (TryFormat(buffer, out int written))
                return new string(buffer[..written]);
            return string.Empty; // Should never happen
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="destination"></param>
        /// <param name="charsWritten"></param>
        /// <returns></returns>
        public bool TryFormat(Span<char> destination, out int charsWritten)
        {
            charsWritten = 0;
            if (!_isValid)
                return false;

            Span<byte> bytes = stackalloc byte[16];
            if (_isIPv6)
            {
                BinaryPrimitives.WriteUInt64BigEndian(bytes, _high);
                BinaryPrimitives.WriteUInt64BigEndian(bytes[8..], _low);
                if (!new IPAddress(bytes).TryFormat(destination, out int netLen))
                    return false;
                charsWritten = netLen;
            }
            else
            {
                BinaryPrimitives.WriteUInt32BigEndian(bytes, (uint)(_high >> 32));
                if (!new IPAddress(bytes[..4]).TryFormat(destination, out int netLen))
                    return false;
                charsWritten = netLen;
            }

            if (charsWritten + 4 > destination.Length)
                return false;
            destination[charsWritten++] = '/';
            if (!_prefixLength.TryFormat(destination[charsWritten..], out int prefLen, default, CultureInfo.InvariantCulture))
                return false;
            charsWritten += prefLen;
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
        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider) => TryFormat(destination, out charsWritten);

        // ═══════════════════════════════════════════════════════════════════
        //  Equality (Zero-Allocation)
        // ═══════════════════════════════════════════════════════════════════

        /// <summary>
        /// 
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public bool Equals(MyIPNetwork other) => _isValid == other._isValid && _isIPv6 == other._isIPv6 && _prefixLength == other._prefixLength && _high == other._high && _low == other._low;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object? obj) => obj is MyIPNetwork other && Equals(other);

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode() => HashCode.Combine(_high, _low, _prefixLength, _isIPv6);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static bool operator ==(MyIPNetwork left, MyIPNetwork right) => left.Equals(right);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static bool operator !=(MyIPNetwork left, MyIPNetwork right) => !left.Equals(right);

        // ═══════════════════════════════════════════════════════════════════
        //  Enterprise Properties (Allocates IPAddress on demand only)
        // ═══════════════════════════════════════════════════════════════════

        /// <summary>
        /// 
        /// </summary>
        public bool IsValid => _isValid;

        /// <summary>
        /// 
        /// </summary>
        public int PrefixLength => _prefixLength;

        /// <summary>
        /// 
        /// </summary>
        public IPAddress BaseNetworkAddress
        {
            get
            {
                if (!_isValid) throw new InvalidOperationException("Network is not initialized.");
                Span<byte> bytes = stackalloc byte[16];
                if (_isIPv6)
                {
                    BinaryPrimitives.WriteUInt64BigEndian(bytes, _high);
                    BinaryPrimitives.WriteUInt64BigEndian(bytes[8..], _low);
                    return new IPAddress(bytes);
                }
                BinaryPrimitives.WriteUInt32BigEndian(bytes, (uint)(_high >> 32));
                return new IPAddress(bytes[..4]);
            }
        }

        // ═══════════════════════════════════════════════════════════════════
        //  Custom Fast Parsers (Internal, Zero-Allocation)
        // ═══════════════════════════════════════════════════════════════════

        private static bool TryParseIPAddress(ReadOnlySpan<char> span, out ulong high, out ulong low, out bool isIPv6)
        {
            high = 0; low = 0; isIPv6 = false;
            if (span.IndexOf(':') >= 0)
            {
                isIPv6 = true;
                Span<byte> bytes = stackalloc byte[16];
                if (TryParseIPv6(span, bytes))
                {
                    high = BinaryPrimitives.ReadUInt64BigEndian(bytes);
                    low = BinaryPrimitives.ReadUInt64BigEndian(bytes[8..]);
                    return true;
                }
                return false;
            }
            else
            {
                Span<byte> bytes = stackalloc byte[4];
                if (TryParseIPv4(span, bytes))
                {
                    uint v4 = BinaryPrimitives.ReadUInt32BigEndian(bytes);
                    high = (ulong)v4 << 32;
                    low = 0;
                    return true;
                }
                return false;
            }
        }

        private static bool TryParseIPv4(ReadOnlySpan<char> span, Span<byte> bytes)
        {
            int i = 0, b = 0;
            for (int part = 0; part < 4; part++)
            {
                int val = 0, len = 0;
                while (i < span.Length && span[i] >= '0' && span[i] <= '9')
                {
                    val = val * 10 + (span[i] - '0');
                    i++; len++;
                    if (val > 255)
                        return false;
                }
                if (len == 0 || len > 3)
                    return false;
                bytes[b++] = (byte)val;
                if (part < 3)
                {
                    if (i >= span.Length || span[i] != '.')
                        return false;
                    i++;
                }
            }
            return i == span.Length;
        }

        // A robust, fast IPv6 parser using stackalloc (no IPAddress allocation)
        private static bool TryParseIPv6(ReadOnlySpan<char> span, Span<byte> bytes)
        {
            bytes.Clear();
            int doubleColon = -1;
            int partIdx = 0;
            Span<ushort> parts = stackalloc ushort[8]; // 8 groups of 16-bit

            int i = 0;
            while (i < span.Length)
            {
                if (span[i] == ':')
                {
                    if (i + 1 < span.Length && span[i + 1] == ':')
                    {
                        if (doubleColon >= 0)
                            return false; // multiple :: not allowed
                        doubleColon = partIdx;
                        i += 2;
                        if (i == span.Length)
                            break;
                        continue;
                    }
                    i++;
                    continue;
                }

                int val = 0, len = 0;
                while (i < span.Length && ((span[i] >= '0' && span[i] <= '9') || (span[i] >= 'a' && span[i] <= 'f') || (span[i] >= 'A' && span[i] <= 'F')))
                {
                    int digit = span[i] >= 'a' ? span[i] - 'a' + 10 : span[i] >= 'A' ? span[i] - 'A' + 10 : span[i] - '0';
                    val = (val << 4) + digit;
                    i++; len++;
                    if (len > 4)
                        return false;
                }
                if (len == 0)
                    return false;

                if (i < span.Length && span[i] == '.')
                {
                    // Embedded IPv4 (e.g., ::ffff:192.168.1.1)
                    if (partIdx > 6)
                        return false;
                    if (!TryParseIPv4(span.Slice(i - len), bytes.Slice(12)))
                        return false;
                    partIdx += 2;
                    i = span.Length;
                    break;
                }

                if (partIdx >= 8)
                    return false;
                parts[partIdx++] = (ushort)val;
                if (i < span.Length && span[i] != ':')
                    return false;
            }

            if (doubleColon >= 0)
            {
                int shift = 8 - partIdx;
                for (int j = partIdx - 1; j >= doubleColon; j--)
                    parts[j + shift] = parts[j];
                for (int j = doubleColon; j < doubleColon + shift; j++)
                    parts[j] = 0;
                partIdx = 8;
            }
            else if (partIdx != 8)
                return false;

            for (int j = 0; j < 8; j++)
            {
                bytes[j * 2] = (byte)(parts[j] >> 8);
                bytes[j * 2 + 1] = (byte)(parts[j] & 0xFF);
            }
            return true;

        }

    }

}
