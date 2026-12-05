using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Services.Security.Password
{

    internal static class PhcArgon2Parser
    {
        private const int MaximumPhcLength = 512;

        public static bool TryParse(
            string? phc,
            Argon2PasswordHasherOptions options,
            [NotNullWhen(true)]out ParsedArgon2Phc? result,
            out string? error)
        {
            result = null;
            error = null;

            try
            {
                result = Parse(phc, options);
                return true;
            }
            catch (FormatException exception)
            {
                error = exception.Message;
                return false;
            }
        }

        public static ParsedArgon2Phc Parse(
            string? phc,
            Argon2PasswordHasherOptions options)
        {
            ArgumentNullException.ThrowIfNull(options);

            if (string.IsNullOrEmpty(phc))
            {
                throw new FormatException("PHC string is empty.");
            }

            if (phc.Length > MaximumPhcLength)
            {
                throw new FormatException("PHC string is too long.");
            }

            string[] segments = phc.Split('$');

            if (segments.Length < 5
                || segments.Length > 6
                || segments[0].Length != 0
                || segments[1] != "argon2id")
            {
                throw new FormatException("Invalid Argon2id PHC structure.");
            }

            int position = 2;
            byte version = 16;

            if (segments[position].StartsWith(
                    "v=",
                    StringComparison.Ordinal))
            {
                string versionText = segments[position][2..];

                if (!byte.TryParse(
                        versionText,
                        NumberStyles.None,
                        CultureInfo.InvariantCulture,
                        out version)
                    || version is not (16 or 19)
                    || versionText != version.ToString(
                        CultureInfo.InvariantCulture))
                {
                    throw new FormatException("Invalid Argon2 version.");
                }

                position++;
            }

            if (segments.Length != position + 3)
            {
                throw new FormatException("Invalid PHC segment count.");
            }

            string[] parameters = segments[position].Split(',');

            if (parameters.Length is < 3 or > 5)
            {
                throw new FormatException("Invalid parameter count.");
            }

            int index = 0;

            int memoryKiB = ParsePositiveInt(
                parameters[index++],
                "m");

            int iterations = ParsePositiveInt(
                parameters[index++],
                "t");

            int parallelism = ParsePositiveInt(
                parameters[index++],
                "p");

            byte[]? keyId = null;
            byte[]? data = null;

            if (index < parameters.Length
                && parameters[index].StartsWith(
                    "keyid=",
                    StringComparison.Ordinal))
            {
                keyId = DecodePhcBase64(
                    parameters[index][6..],
                    1,
                    8);

                index++;
            }

            if (index < parameters.Length
                && parameters[index].StartsWith(
                    "data=",
                    StringComparison.Ordinal))
            {
                data = DecodePhcBase64(
                    parameters[index][5..],
                    1,
                    32);

                index++;
            }

            if (index != parameters.Length)
            {
                throw new FormatException(
                    "Unknown, duplicate, or incorrectly ordered parameter.");
            }

            if (parallelism > 255
                || memoryKiB < 8 * parallelism)
            {
                throw new FormatException(
                    "Invalid Argon2 memory or parallelism relationship.");
            }

            if (memoryKiB > options.MaximumVerifyMemoryKiB
                || iterations > options.MaximumVerifyTimeCost
                || parallelism > options.MaximumVerifyLanes)
            {
                throw new FormatException(
                    "Argon2 parameters exceed the verification policy.");
            }

            byte[] salt = DecodePhcBase64(
                segments[position + 1],
                8,
                48);

            byte[] hash = DecodePhcBase64(
                segments[position + 2],
                12,
                64);

            return new ParsedArgon2Phc(
                version,
                memoryKiB,
                iterations,
                parallelism,
                salt,
                hash,
                keyId,
                data);

        }

        private static int ParsePositiveInt(
            string item,
            string expectedName)
        {
            string prefix = expectedName + "=";

            if (!item.StartsWith(prefix, StringComparison.Ordinal))
            {
                throw new FormatException(
                    "Argon2 parameters are missing or incorrectly ordered.");
            }

            string value = item[prefix.Length..];

            if (!uint.TryParse(
                    value,
                    NumberStyles.None,
                    CultureInfo.InvariantCulture,
                    out uint parsed)
                || parsed == 0
                || parsed > int.MaxValue
                || value != parsed.ToString(
                    CultureInfo.InvariantCulture))
            {
                throw new FormatException(
                    "Invalid numeric Argon2 parameter.");
            }

            return (int)parsed;
        }

        private static byte[] DecodePhcBase64(
            string encoded,
            int minimumBytes,
            int maximumBytes)
        {
            if (string.IsNullOrEmpty(encoded)
                || (encoded.Length & 3) == 1)
            {
                throw new FormatException("Invalid PHC Base64 value.");
            }

            foreach (char character in encoded)
            {
                bool valid =
                    character is >= 'A' and <= 'Z'
                    || character is >= 'a' and <= 'z'
                    || character is >= '0' and <= '9'
                    || character is '+' or '/';

                if (!valid)
                {
                    throw new FormatException(
                        "Invalid PHC Base64 alphabet.");
                }
            }

            int paddingLength = (4 - (encoded.Length & 3)) & 3;

            string padded = encoded + new string('=', paddingLength);

            byte[] decoded;

            try
            {
                decoded = Convert.FromBase64String(padded);
            }
            catch (FormatException)
            {
                throw new FormatException("Invalid PHC Base64 encoding.");
            }

            if (decoded.Length < minimumBytes
                || decoded.Length > maximumBytes)
            {
                throw new FormatException(
                    "Decoded PHC value has an invalid length.");
            }

            string canonical = Convert.ToBase64String(decoded).TrimEnd('=');

            if (!string.Equals(
                    canonical,
                    encoded,
                    StringComparison.Ordinal))
            {
                throw new FormatException(
                    "Non-canonical PHC Base64 encoding.");
            }

            return decoded;
        }
    }

}
