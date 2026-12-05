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
            const int precision = 4;

            if (digits > DecimalDigits) {
                throw new ArgumentOutOfRangeException(
                    nameof(digits),
                    $"Specifying more than the significant digits (={DecimalDigits}) of ddouble is invalid."
                );
            }

            if (IsZero(this)) {
                return (IsPositive(this) ? 1 : -1, 0, 0);
            }

            (int sign, int exponent, UInt128 mantissa, _) = FloatSplitter.Split(this);

            (int exponent_dec, int shift, UInt128 mantissa_frac) = DecimalFormatScale.Get(exponent);

            mantissa = UInt128.MulShift(mantissa, Consts.Dec.Decimals[digits + precision], FloatSplitter.MantissaBits * 2);
            mantissa = UInt128.MulShift(mantissa, mantissa_frac, shift);

            // The scaled significand is near [1, 20) * 10^(digits + precision).
            int trunc_digits = precision;
            while (mantissa >= Consts.Dec.Decimals[digits + trunc_digits + 1]) {
                trunc_digits++;
            }
            while (trunc_digits > 0 && mantissa < Consts.Dec.Decimals[digits + trunc_digits]) {
                trunc_digits--;
            }
            if (trunc_digits > 0) {
                exponent_dec = checked(exponent_dec + trunc_digits - precision);
                mantissa = UInt128.RoundDiv(mantissa, Consts.Dec.Decimals[trunc_digits]);
            }
            if (mantissa == Consts.Dec.Decimals[digits + 1]) {
                exponent_dec = checked(exponent_dec + 1);
                mantissa = Consts.Dec.Decimals[digits];
            }

            Debug.Assert(mantissa < Consts.Dec.Decimals[digits + 1], "overflow");
            Debug.Assert(mantissa >= Consts.Dec.Decimals[digits], "mismatch length");

            return (sign, exponent_dec, mantissa);
        }

        private static class DecimalFormatScale {
            private const int MinBinaryExponent = -1074, MaxBinaryExponent = 1023;
            private const int MinDecimalExponent = -324, MaxDecimalExponent = 307;

            // Binary scaling changes the exponent of the power of five and preserves its significand.
            private static readonly (int shift, UInt128 mantissa)[] scales = CreateScales();

            public static (int exponent, int shift, UInt128 mantissa) Get(int exponent) {
                if (exponent is < MinBinaryExponent or > MaxBinaryExponent) {
                    return ComputeScale(exponent);
                }

                // round(log10(2) * 2^30). Across the finite binary exponent range,
                // the approximation error stays below 4e-7, while nonzero products are over 4e-4 from any integer.
                int exponent_dec = (int)((exponent * 323228497L) >> 30);
                (int shift, UInt128 mantissa) = scales[exponent_dec - MinDecimalExponent];
                return (exponent_dec, shift - exponent, mantissa);
            }

            private static (int shift, UInt128 mantissa)[] CreateScales() {
                var scales = new (int shift, UInt128 mantissa)[MaxDecimalExponent - MinDecimalExponent + 1];
                for (int i = 0; i < scales.Length; i++) {
                    int exponent_dec = MinDecimalExponent + i;
                    (_, int exponent, UInt128 mantissa, _) = FloatSplitter.Split(Consts.Dec.Pow5(-exponent_dec));
                    scales[i] = (FloatSplitter.MantissaBits * 2 + exponent_dec - exponent, mantissa);
                }
                return scales;
            }

            private static (int exponent, int shift, UInt128 mantissa) ComputeScale(int exponent) {
                int exponent_dec = (int)Floor(Lg2 * exponent);
                ddouble log10_frac = Ldexp(Consts.Dec.Pow5(-exponent_dec), checked(exponent - exponent_dec));
                (_, int exponent_frac, UInt128 mantissa, _) = FloatSplitter.Split(log10_frac);
                Debug.Assert(log10_frac >= 1d && log10_frac < 10d, "invalid frac");

                return (exponent_dec, FloatSplitter.MantissaBits * 2 - exponent_frac, mantissa);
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
