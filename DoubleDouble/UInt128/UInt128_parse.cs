using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;
using NativeUInt128 = System.UInt128;

namespace DoubleDouble {
    internal readonly partial struct UInt128 {
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private static readonly Regex parse_regex = ParserRegex();

        public static implicit operator UInt128(string s) {
            return Parse(s);
        }

        public static UInt128 Parse(string s) {
            if (TryParse(s, out UInt128 result)) {
                return result;
            }

            // The legacy grammar checks the digit count before converting Unicode digits.
            ReadOnlySpan<char> text = s.AsSpan();
            if (parse_regex.IsMatch(text) &&
                (text.TrimStart('0').Length > MaxValueDigits ||
                 text.TrimEnd('\n').IndexOfAnyExceptInRange('0', '9') < 0)) {
                throw new OverflowException();
            }

            throw new FormatException();
        }

        public static bool TryParse(string s, out UInt128 result) {
            ReadOnlySpan<char> text = s.AsSpan(), digits = text.TrimEnd('\n');
            result = Zero;

            // The final newline is accepted by the original $ regex anchor.
            if (digits.IsEmpty || text.Length - digits.Length > 1 || digits.IndexOfAnyExceptInRange('0', '9') >= 0) {
                return false;
            }

            text = text.TrimStart('0');
            if (text.Length > MaxValueDigits) {
                return false;
            }

            return text.IsEmpty || text is "\n" || TryParseDecimal(text, out result);
        }

        internal static bool TryParseDecimal(ReadOnlySpan<char> digits, out UInt128 result) {
            const int chunkWidth = UIntUtil.UInt64MaxDecimalDigits;
            result = Zero;

            if (!digits.IsEmpty && digits[^1] == '\n') {
                // In the original 9-digit grouping, LF occupies the last slot while
                // the final group is still added with a radix of 10^9.
                const int legacyWidth = 9;
                if (digits.Length <= legacyWidth) {
                    return TryParseDecimal(digits[..^1], out result);
                }

                int split = digits.Length - legacyWidth;
                Span<char> padded = stackalloc char[MaxValueDigits];
                digits[..split].CopyTo(padded);
                padded[split] = '0';
                digits[split..^1].CopyTo(padded[(split + 1)..]);
                return TryParseDecimal(padded[..digits.Length], out result);
            }

            if (digits.Length <= chunkWidth) {
                if (!UInt64.TryParse(digits, NumberStyles.None, CultureInfo.InvariantCulture, out UInt64 value)) {
                    return false;
                }

                result = value;
                return true;
            }
            if (digits.Length <= 2 * chunkWidth) {
                int split = digits.Length - chunkWidth;
                if (!UInt64.TryParse(digits[..split], NumberStyles.None, CultureInfo.InvariantCulture, out UInt64 upper) ||
                    !UInt64.TryParse(digits[split..], NumberStyles.None, CultureInfo.InvariantCulture, out UInt64 lower)) {
                    return false;
                }

                NativeUInt128 value = (NativeUInt128)upper * UIntUtil.UInt64MaxDecimal + lower;
                result = new UInt128((UInt64)(value >> UIntUtil.UInt64Bits), unchecked((UInt64)value));
                return true;
            }

            if (!NativeUInt128.TryParse(digits, NumberStyles.None, CultureInfo.InvariantCulture, out NativeUInt128 full)) {
                return false;
            }

            result = new UInt128((UInt64)(full >> UIntUtil.UInt64Bits), unchecked((UInt64)full));
            return true;
        }

        [GeneratedRegex(@"^\d+$")]
        private static partial Regex ParserRegex();
    }
}