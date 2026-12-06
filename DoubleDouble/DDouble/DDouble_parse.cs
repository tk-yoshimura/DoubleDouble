using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;

namespace DoubleDouble {
    public partial struct ddouble {
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private static readonly Regex parse_regex = ParserRegex();

        private enum ParseStatus { InvalidText, InvalidMantissa, InvalidExponent, Success }

        public static implicit operator ddouble(string num) {
            return Parse(num);
        }

        public static ddouble Parse(string s) => ParseText(s.AsSpan(0, s.Length));

        public static bool TryParse(string s, out ddouble result) =>
            TryParseText(s.AsSpan(), out result) == ParseStatus.Success;

        private static ddouble ParseText(ReadOnlySpan<char> s) {
            return TryParseText(s, out ddouble result) switch {
                ParseStatus.Success => result,
                ParseStatus.InvalidMantissa => throw new FormatException(),
                ParseStatus.InvalidExponent => throw new FormatException(nameof(s)),
                _ => throw new FormatException($"Invalid numeric string. : {s.ToString()}"),
            };
        }

        private static ParseStatus TryParseText(ReadOnlySpan<char> s, out ddouble result) {
            const int truncate_digits = 33;
            result = Zero;

            if (s.IsEmpty) {
                return TryParseIrregular(s, out result);
            }

            // The numeric grammar accepts a single final LF through the regex end anchor.
            if (s[^1] == '\n') {
                if (!parse_regex.IsMatch(s)) {
                    return TryParseIrregular(s, out result);
                }
                s = s[..^1];
            }

            int sign = s[0] == '-' ? -1 : 1;
            ReadOnlySpan<char> unsigned = s[0] is '+' or '-' ? s[1..] : s;
            int exponent_index = unsigned.IndexOfAny('e', 'E');
            ReadOnlySpan<char> mantissa = exponent_index < 0 ? unsigned : unsigned[..exponent_index];
            ReadOnlySpan<char> exponent = exponent_index < 0 ? [] : unsigned[(exponent_index + 1)..];
            ReadOnlySpan<char> exponent_digits = !exponent.IsEmpty && exponent[0] is '+' or '-' ? exponent[1..] : exponent;

            int point_index = mantissa.IndexOf('.');
            ReadOnlySpan<char> integer = point_index < 0 ? mantissa : mantissa[..point_index];
            ReadOnlySpan<char> fraction = point_index < 0 ? [] : mantissa[(point_index + 1)..];

            bool ascii = IsAsciiDigits(integer) && (point_index < 0 || IsAsciiDigits(fraction)) &&
                (exponent_index < 0 || IsAsciiDigits(exponent_digits));
            // Preserve the original grammar for Unicode decimal digits.
            if (!ascii && !parse_regex.IsMatch(s)) {
                return TryParseIrregular(s, out result);
            }

            integer = integer.TrimStart('0');
            if (integer.IsEmpty && point_index < 0) {
                result = sign > 0 ? Zero : MinusZero;
                return ParseStatus.Success;
            }

            int point_position = integer.Length - 1, leading_zeros = 0;
            if (integer.IsEmpty) {
                int fraction_length = fraction.Length;
                fraction = fraction.TrimStart('0');
                leading_zeros = fraction_length - Math.Max(1, fraction.Length);
            }

            integer = integer[..Math.Min(integer.Length, truncate_digits)];
            fraction = fraction[..Math.Min(fraction.Length, truncate_digits - integer.Length)];

            scoped ReadOnlySpan<char> dec;
            if (integer.IsEmpty) {
                dec = fraction;
            }
            else if (fraction.IsEmpty) {
                dec = integer;
            }
            else {
                Span<char> buffer = stackalloc char[truncate_digits];
                integer.CopyTo(buffer);
                fraction.CopyTo(buffer[integer.Length..]);
                dec = buffer[..(integer.Length + fraction.Length)];
            }

            int digits = Math.Max(0, dec.Length - 1);
            UInt128 mantissa_dec = UInt128.Zero;
            if (!dec.IsEmpty && !UInt128.TryParseDecimal(dec, out mantissa_dec)) {
                return ParseStatus.InvalidMantissa;
            }

            int exponent_dec = 0;
            if (exponent_index >= 0) {
                // Nine ASCII digits fit in Int32 before applying the sign.
                if (ascii && exponent_digits.Length <= 9) {
                    foreach (char digit in exponent_digits) {
                        exponent_dec = exponent_dec * 10 + (digit - '0');
                    }
                    if (exponent[0] == '-') {
                        exponent_dec = -exponent_dec;
                    }
                }
                else if (!int.TryParse(exponent, NumberStyles.Integer, CultureInfo.InvariantCulture, out exponent_dec)) {
                    return ParseStatus.InvalidExponent;
                }
            }

            long effective_exponent = (long)exponent_dec + point_position - leading_zeros;
            if (mantissa_dec == UInt128.Zero || effective_exponent < -324) {
                result = sign > 0 ? Zero : MinusZero;
            }
            else if (effective_exponent > 308) {
                result = sign > 0 ? PositiveInfinity : NegativeInfinity;
            }
            else {
                result = FromStringCore(sign, (int)effective_exponent, mantissa_dec, digits);
            }

            return ParseStatus.Success;
        }

        private static bool IsAsciiDigits(ReadOnlySpan<char> s) => !s.IsEmpty && s.IndexOfAnyExceptInRange('0', '9') < 0;

        internal static ddouble FromStringCore(int sign, int exponent_dec, UInt128 mantissa_dec, int digits) {
            int p = checked(exponent_dec - digits);

            ddouble mantissa = FromUInt128(mantissa_dec);

            if (sign < 0) {
                mantissa = -mantissa;
            }

            if (p == 0) {
                return mantissa;
            }

            ddouble exponent = Consts.Dec.Pow5(p);

            return TruncateMantissa(Ldexp(mantissa * exponent, p), keep_bits: 105);
        }

        private static ParseStatus TryParseIrregular(ReadOnlySpan<char> s, out ddouble result) {
            NumberFormatInfo format = NumberFormatInfo.CurrentInfo;
            if (s.SequenceEqual(format.NaNSymbol) || s.Equals("nan", StringComparison.CurrentCultureIgnoreCase)) {
                result = NaN;
            }
            else if (s.SequenceEqual(format.PositiveInfinitySymbol) || s.Equals("inf", StringComparison.CurrentCultureIgnoreCase) || s.Equals("+inf", StringComparison.CurrentCultureIgnoreCase)) {
                result = PositiveInfinity;
            }
            else if (s.SequenceEqual(format.NegativeInfinitySymbol) || s.Equals("-inf", StringComparison.CurrentCultureIgnoreCase)) {
                result = NegativeInfinity;
            }
            else {
                result = Zero;
                return ParseStatus.InvalidText;
            }

            return ParseStatus.Success;
        }

        [GeneratedRegex(@"^[\+-]?\d+(\.\d+)?([eE][\+-]?\d+)?$")]
        private static partial Regex ParserRegex();
    }
}
