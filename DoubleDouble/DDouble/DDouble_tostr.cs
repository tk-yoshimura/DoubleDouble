using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace DoubleDouble {
    public partial struct ddouble : IFormattable {
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public const int DecimalDigits = 31;

        public override string ToString() => ToString(null, null);

        public string ToString([AllowNull] string format, [AllowNull] IFormatProvider formatProvider) {
            int digits = GetFormatDigits(format.AsSpan(), out char exponent_symbol);
            if (!IsFinite(this)) {
                return Hi.ToString();
            }
            if (exponent_symbol == '\0' && IsZero(this)) {
                return IsPositive(this) ? "0" : "-0";
            }

            Span<char> text = stackalloc char[DecimalDigits + 8];
            int length = WriteFinite(text, exponent_symbol, digits);
            if (length >= 0) {
                return new string(text[..length]);
            }

            // A custom culture can use a longer negative sign for the exponent.
            return string.Create(-length, (value: this, exponent_symbol, digits), static (text, state) => {
                state.value.WriteFinite(text, state.exponent_symbol, state.digits);
            });
        }

        public string ToString(string format) {
            return ToString(format, null);
        }

        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider provider) {
            int digits = GetFormatDigits(format, out char exponent_symbol);
            if (!IsFinite(this)) {
                return Hi.TryFormat(destination, out charsWritten);
            }

            int length = WriteFinite(destination, exponent_symbol, digits);
            charsWritten = Math.Max(0, length);
            return length >= 0;
        }

        private static int GetFormatDigits(ReadOnlySpan<char> format, out char exponent_symbol) {
            format = format.Trim();
            if (format.IsEmpty) {
                exponent_symbol = '\0';
                return DecimalDigits - 1;
            }
            if (format[0] is not ('e' or 'E') ||
                !int.TryParse(format[1..], NumberStyles.Integer, CultureInfo.InvariantCulture, out int digits) || digits <= 1) {
                throw new FormatException(format.ToString());
            }

            exponent_symbol = format[0];
            return digits;
        }

        private int WriteFinite(Span<char> destination, char exponent_symbol, int digits) {
            (int sign, int exponent, UInt128 mantissa) = ToStringCore(digits);
            bool scientific = exponent_symbol != '\0';

            Span<char> buffer = stackalloc char[UInt128.MaxValueDigits];
            scoped ReadOnlySpan<char> num;
            if (mantissa.IsZero && scientific) {
                num = buffer[..(digits + 1)];
                buffer[..num.Length].Fill('0');
            }
            else {
                num = buffer[..mantissa.WriteDecimalDigits(buffer)];
                if (!scientific && !mantissa.IsZero) {
                    num = num.TrimEnd('0');
                }
            }

            bool write_exponent = scientific || exponent is >= 8 or <= -4;
            Span<char> exponent_buffer = stackalloc char[10];
            int exponent_length = 0;
            ReadOnlySpan<char> exponent_sign = [];
            if (write_exponent) {
                ((uint)Math.Abs(exponent)).TryFormat(exponent_buffer, out exponent_length);
                if (exponent < 0) {
                    exponent_sign = NumberFormatInfo.CurrentInfo.NegativeSign;
                }
            }

            int point = write_exponent ? 1 : exponent + 1;
            int integer_digits = Math.Clamp(point, 0, num.Length);
            int integer_length = Math.Max(point, 1);
            int fractional_zeros = Math.Max(0, -point);
            int fraction_length = num.Length - integer_digits + fractional_zeros;
            int length = (sign < 0 ? 1 : 0) + integer_length + (fraction_length > 0 ? fraction_length + 1 : 0) +
                (write_exponent ? 1 + exponent_sign.Length + exponent_length : 0);
            if (destination.Length < length) {
                return -length;
            }

            int offset = 0;
            if (sign < 0) {
                destination[offset++] = '-';
            }

            num[..integer_digits].CopyTo(destination[offset..]);
            destination.Slice(offset + integer_digits, integer_length - integer_digits).Fill('0');
            offset += integer_length;
            if (fraction_length > 0) {
                destination[offset++] = '.';
                destination.Slice(offset, fractional_zeros).Fill('0');
                num[integer_digits..].CopyTo(destination[(offset + fractional_zeros)..]);
                offset += fraction_length;
            }
            if (write_exponent) {
                destination[offset++] = scientific ? exponent_symbol : 'e';
                exponent_sign.CopyTo(destination[offset..]);
                exponent_buffer[..exponent_length].CopyTo(destination[(offset + exponent_sign.Length)..]);
            }

            return length;
        }

        internal (int sign, int exponent_dec, UInt128 mantissa_dec) ToStringCore(int digits) {
            const int precision = 4, mantissa_bits = 124;
            const uint rounding_guard = 32;

            if (digits > DecimalDigits) {
                throw new ArgumentOutOfRangeException(
                    nameof(digits),
                    $"Specifying more than the significant digits (={DecimalDigits}) of ddouble is invalid."
                );
            }

            int sign = IsNegative(this) ? -1 : 1;
            if (IsZero(this)) {
                return (sign, 0, 0);
            }

            (_, int exponent, UInt128 mantissa, _) = FloatSplitter.Split(this, mantissa_bits);
            (int exponent_dec, int shift, UInt128 scale) = DecimalFormatScale.Get(exponent);

            ReadOnlyCollection<UInt128> powers = Consts.Dec.Decimals;
            mantissa = UInt128.MulShift(mantissa, powers[digits + precision], mantissa_bits);
            mantissa = UInt128.MulShift(mantissa, scale, shift);

            // The scaled significand is near [1, 20) * 10^(digits + precision).
            int trunc_digits = precision;
            if (mantissa >= powers[digits + precision + 1]) {
                trunc_digits++;
            }
            else if (mantissa < powers[digits + precision]) {
                trunc_digits--;
            }
            exponent_dec += trunc_digits - precision;

            UInt128 divisor = powers[trunc_digits], midpoint = divisor >> 1;
            (UInt128 rounded, UInt128 remainder) = UInt128.DivRem(mantissa, divisor);

            // Two product truncations cost at most 11 guard units. The 124-bit input and
            // up to 324 table truncations at 128-bit precision contribute fewer than 5 more.
            bool round_up = remainder >= midpoint - rounding_guard && remainder <= midpoint + rounding_guard
                ? DecimalFormatScale.AtOrAboveMidpoint(this, sign, exponent_dec - digits, rounded * 2u + 1u)
                : remainder >= midpoint;
            if (round_up) {
                rounded += 1u;
            }
            if (rounded == powers[digits + 1]) {
                exponent_dec++;
                rounded = powers[digits];
            }

            Debug.Assert(rounded >= powers[digits] && rounded < powers[digits + 1]);
            return (sign, exponent_dec, rounded);
        }

        private static class DecimalFormatScale {
            private const int MinBinaryExponent = -1074;
            private const int MinDecimalExponent = -324, MaxDecimalExponent = 307;
            private const int WordBits = 64;

            private static readonly (int exponent, UInt128 mantissa)[] scales = CreateScales();

            public static (int exponent, int shift, UInt128 mantissa) Get(int exponent) {
                // round(log10(2) * 2^30) gives the same floor throughout the binary64 exponent range.
                int exponent_dec = (int)((exponent * 323228497L) >> 30);
                (int scale_exponent, UInt128 mantissa) = scales[exponent_dec - MinDecimalExponent];
                return (exponent_dec, -scale_exponent - exponent, mantissa);
            }

            private static (int exponent, UInt128 mantissa)[] CreateScales() {
                var scales = new (int exponent, UInt128 mantissa)[MaxDecimalExponent - MinDecimalExponent + 1];
                int zero = -MinDecimalExponent;
                scales[zero] = (-(UInt128.Bits - 1), (UInt128)1u << (UInt128.Bits - 1));

                for (int i = zero - 1; i >= 0; i--) {
                    (int exponent, UInt128 mantissa) = scales[i + 1];
                    (UInt128 upper, UInt128 lower) = UInt128.ExpandMul(mantissa, 10u);
                    int shift = upper >= 8u ? 4 : 3;
                    scales[i] = (exponent + shift, (upper << (UInt128.Bits - shift)) | (lower >> shift));
                }
                for (int i = zero + 1; i < scales.Length; i++) {
                    (int exponent, UInt128 mantissa) = scales[i - 1];
                    (UInt128 quotient, UInt128 remainder) = UInt128.DivRem(mantissa, 10u);
                    int shift = quotient >= (UInt128)1u << (UInt128.Bits - 4) ? 3 : 4;
                    scales[i] = (exponent - shift, (quotient << shift) + ((remainder.Lo << shift) / 10u));
                }

                return scales;
            }

            public static bool AtOrAboveMidpoint(ddouble value, int sign, int power, UInt128 midpoint) {
                // Compare in units of 2^-1074, clearing any denominator of 5 from
                // midpoint * 10^power / 2. Even 2099 bits of binary units times 5^355 fit.
                const int word_count = 46;
                Span<ulong> magnitude = stackalloc ulong[word_count], threshold = stackalloc ulong[word_count];
                magnitude.Clear();
                threshold.Clear();
                AddComponent(magnitude, value.hi, sign);
                AddComponent(magnitude, value.lo, sign);

                int shift = power - 1 - MinBinaryExponent;
                int offset = shift / WordBits, bits = shift % WordBits;
                UInt128 lower = midpoint << bits;
                threshold[offset] = lower.Lo;
                threshold[offset + 1] = lower.Hi;
                threshold[offset + 2] = (midpoint >> (UInt128.Bits - bits)).Lo;

                if (power < 0) {
                    MultiplyPowerOfFive(magnitude, -power);
                }
                else {
                    MultiplyPowerOfFive(threshold, power);
                }

                for (int i = word_count - 1; i >= 0; i--) {
                    if (magnitude[i] != threshold[i]) {
                        return magnitude[i] > threshold[i];
                    }
                }
                return true;
            }

            private static void AddComponent(Span<ulong> units, double component, int sign) {
                (int component_sign, int exponent, ulong mantissa, bool zero) = FloatSplitter.Split(component);
                if (zero) {
                    return;
                }

                int shift = exponent - FloatSplitter.MantissaBits - MinBinaryExponent;
                int offset = Math.Max(0, shift) / WordBits;
                UInt128 remaining = shift < 0 ? mantissa >> -shift : (UInt128)mantissa << (shift % WordBits);
                bool subtract = component_sign != sign;
                while (!remaining.IsZero) {
                    ulong word = units[offset];
                    if (subtract) {
                        units[offset] = unchecked(word - remaining.Lo);
                        remaining = remaining.Hi + (word < remaining.Lo ? 1ul : 0ul);
                    }
                    else {
                        UInt128 sum = (UInt128)word + remaining.Lo;
                        units[offset] = sum.Lo;
                        remaining = remaining.Hi + sum.Hi;
                    }
                    offset++;
                }
            }

            private static void MultiplyPowerOfFive(Span<ulong> units, int power) {
                const int chunk = 27;
                const ulong chunk_factor = 7450580596923828125ul; // 5^27

                while (power >= chunk) {
                    Multiply(units, chunk_factor);
                    power -= chunk;
                }
                if (power > 0) {
                    ulong factor = 1;
                    for (int i = 0; i < power; i++) {
                        factor *= 5;
                    }
                    Multiply(units, factor);
                }
            }

            private static void Multiply(Span<ulong> units, ulong factor) {
                ulong carry = 0;
                for (int i = 0; i < units.Length; i++) {
                    ulong high = Math.BigMul(units[i], factor, out ulong low);
                    UInt128 product = new UInt128(high, low) + carry;
                    units[i] = product.Lo;
                    carry = product.Hi;
                }
                Debug.Assert(carry == 0);
            }
        }

        internal static partial class Consts {

            public static class Dec {

                public static readonly ReadOnlyCollection<ddouble> pow5s, invpow5s;

                public static readonly ReadOnlyCollection<UInt128> Decimals;

                static Dec() {
                    Decimals = GenerateDecimals();
                    (pow5s, invpow5s) = GeneratePow5NTable();
                }

                public static ddouble Pow5(int n) {
                    return n >= 0 ?
                        pow5s[int.Min(n, pow5s.Count - 1)] :
                        invpow5s[int.Min(-n, invpow5s.Count - 1)];
                }

                static ReadOnlyCollection<UInt128> GenerateDecimals() {
                    List<UInt128> decimals = [];
                    UInt128 num = 1u;
                    for (int i = 0; i < 38; i++) {
                        decimals.Add(num);
                        num *= 10u;
                    }
                    decimals.Add(num);

                    return decimals.AsReadOnly();
                }

                public static (ReadOnlyCollection<ddouble>, ReadOnlyCollection<ddouble>) GeneratePow5NTable() {
                    ddouble[] pow5s = new ddouble[9];
                    pow5s[0] = 5d;
                    for (int i = 1; i < pow5s.Length; i++) {
                        pow5s[i] = pow5s[i - 1] * pow5s[i - 1];
                    }

                    ddouble[] table = new ddouble[443], table_inv = new ddouble[443];
                    for (int i = 0; i < table.Length; i++) {
                        int n = i;
                        ddouble y = 1d;

                        for (int j = 0; j < pow5s.Length && n > 0; j++, n >>= 1) {
                            if ((n & 1) == 1) {
                                y *= pow5s[j];
                            }
                        }

                        table[i] = y;
                        table_inv[i] = 1d / y;
                    }

                    return (Array.AsReadOnly(table), Array.AsReadOnly(table_inv));
                }
            }
        }
    }
}
