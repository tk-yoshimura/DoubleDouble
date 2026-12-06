using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Numerics;

namespace DoubleDouble {
    public sealed partial class qdouble : IFormattable {
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public const int DecimalDigits = 63;

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private static readonly BigInteger binary_denominator = BigInteger.One << binary_unit_exponent;

        public override string ToString() {
            return Format(DecimalDigits - 1, null);
        }

        public string ToString(string format) {
            return ToString(format, null);
        }

        public string ToString([AllowNull] string format, [AllowNull] IFormatProvider formatProvider) {
            if (string.IsNullOrWhiteSpace(format)) {
                return ToString();
            }

            format = format.Trim();
            if (format.Length < 2 || (format[0] != 'e' && format[0] != 'E')
                || !int.TryParse(format[1..], NumberStyles.Integer, CultureInfo.InvariantCulture, out int digits)
                || digits <= 1) {
                throw new FormatException(format);
            }

            return Format(digits, format[0]);
        }

        private string Format(int digits, char? exponent_marker) {
            if (!ddouble.IsFinite(hi)) {
                return hi.Hi.ToString();
            }
            if (digits > DecimalDigits) {
                throw new ArgumentOutOfRangeException(nameof(digits),
                    $"Specifying more than the significant digits (={DecimalDigits}) of qdouble is invalid.");
            }

            BigInteger units = BinaryUnits();
            string sign = ddouble.IsNegative(hi) ? "-" : "";
            if (units.IsZero) {
                return exponent_marker is char marker
                    ? $"{sign}0.{new string('0', digits)}{marker}0"
                    : sign + "0";
            }

            (int exponent, string significand) = RoundDecimal(BigInteger.Abs(units), digits);
            if (exponent_marker is null) {
                significand = significand.TrimEnd('0');
            }

            if (exponent_marker is not null || exponent >= 8 || exponent <= -4) {
                string number = significand.Length > 1 ? significand.Insert(1, ".") : significand;
                return $"{sign}{number}{exponent_marker ?? 'e'}{exponent.ToString(CultureInfo.InvariantCulture)}";
            }

            int point = exponent + 1;
            if (point <= 0) {
                return sign + "0." + new string('0', -point) + significand;
            }

            return sign + (point < significand.Length ? significand.Insert(point, ".") : significand.PadRight(point, '0'));
        }

        private static (int exponent, string significand) RoundDecimal(BigInteger magnitude, int digits) {
            (int exponent, BigInteger significand) = BinaryRounding.RoundDecimal(magnitude, digits);
            return (exponent, significand.ToString(CultureInfo.InvariantCulture));
        }

        private BigInteger BinaryUnits() => hi.BinaryUnits() + lo.BinaryUnits();

    }
}
