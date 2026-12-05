using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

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
                if (digits.Length > MaxValueDigits) {
                    return false;
                }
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
            if (digits.Length > 2 * chunkWidth) {
                return TryParseFullWidth(digits, out result);
            }

            if (!TryReadDecimalChunks(digits, out UInt64 upper, out UInt64 lower)) {
                return false;
            }

            result = JoinDecimalChunks(upper, lower);
            return true;
        }

        private static bool TryParseFullWidth(ReadOnlySpan<char> digits, out UInt128 result) {
            result = Zero;
            if (digits.Length != MaxValueDigits || digits[0] is < '0' or > '3' ||
                !TryReadDecimalChunks(digits[1..], out UInt64 upper, out UInt64 lower)) {
                return false;
            }

            // MaxValue splits into 3 | 4028236692093846346 | 3374607431768211455 in base 10^19.
            const UInt64 maxUpper = 4028236692093846346ul, maxLower = 3374607431768211455ul;
            UInt64 leading = (UInt64)(digits[0] - '0');
            if (leading == 3 && (upper > maxUpper || (upper == maxUpper && lower > maxLower))) {
                return false;
            }

            UInt128 prefix = JoinDecimalChunks(leading, upper);
            UInt128 suffix = JoinDecimalChunks(prefix.lo, lower);
            result = new UInt128(prefix.hi * UIntUtil.UInt64MaxDecimal + suffix.hi, suffix.lo);
            return true;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static bool TryReadDecimalChunks(ReadOnlySpan<char> digits, out UInt64 upper, out UInt64 lower) {
            int split = digits.Length - UIntUtil.UInt64MaxDecimalDigits;
            lower = 0;
            return UInt64.TryParse(digits[..split], NumberStyles.None, CultureInfo.InvariantCulture, out upper) &&
                UInt64.TryParse(digits[split..], NumberStyles.None, CultureInfo.InvariantCulture, out lower);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static UInt128 JoinDecimalChunks(UInt64 upper, UInt64 lower) {
            UInt64 hi = Math.BigMul(upper, UIntUtil.UInt64MaxDecimal, out UInt64 lo);
            hi += AddToLimb(ref lo, lower);
            return new UInt128(hi, lo);
        }

        [GeneratedRegex(@"^\d+$")]
        private static partial Regex ParserRegex();
    }
}