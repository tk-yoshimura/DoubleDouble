using System.Globalization;
using System.Numerics;
using System.Text.RegularExpressions;

namespace DoubleDouble {
    public sealed partial class qdouble {
        public static implicit operator qdouble(string num) => Parse(num);

        public static qdouble Parse(string s) {
            Match match = ParserRegex().Match(s ?? string.Empty);
            if (!match.Success) {
                return FromIrregularString(s);
            }

            bool negative = match.Groups[1].Value == "-";
            string fraction = match.Groups[3].Value;
            Group exponent = match.Groups[4];
            int exponent_dec = 0;
            if (exponent.Success &&
                !int.TryParse(exponent.Value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out exponent_dec)) {
                throw new FormatException($"Invalid numeric string. : {s}");
            }

            string digits = (match.Groups[2].Value + fraction).TrimStart('0');
            if (digits.Length == 0) {
                return negative ? -0d : 0d;
            }

            long decimal_exponent = (long)exponent_dec - fraction.Length + digits.Length - 1;
            if (decimal_exponent > 308) {
                return negative ? double.NegativeInfinity : double.PositiveInfinity;
            }
            if (decimal_exponent < -324) {
                return negative ? -0d : 0d;
            }

            digits = digits.TrimEnd('0');
            int power = (int)(decimal_exponent - digits.Length + 1);
            BigInteger mantissa = BigInteger.Parse(digits, NumberStyles.None, CultureInfo.InvariantCulture);

            return power >= 0
                ? FromRational(mantissa * BigInteger.Pow(10, power), BigInteger.One, negative)
                : FromRational(mantissa, BigInteger.Pow(10, -power), negative);
        }

        public static bool TryParse(string s, out qdouble result) {
            try {
                result = Parse(s);
                return true;
            }
            catch (FormatException) {
                result = 0d;
                return false;
            }
        }

        private static qdouble FromIrregularString(string s) {
            const StringComparison comparison = StringComparison.CurrentCultureIgnoreCase;
            if (s == double.NaN.ToString() || string.Equals(s, "nan", comparison)) {
                return double.NaN;
            }
            if (s == double.PositiveInfinity.ToString() || string.Equals(s, "inf", comparison) || string.Equals(s, "+inf", comparison)) {
                return double.PositiveInfinity;
            }
            if (s == double.NegativeInfinity.ToString() || string.Equals(s, "-inf", comparison)) {
                return double.NegativeInfinity;
            }

            throw new FormatException($"Invalid numeric string. : {s}");
        }

        [GeneratedRegex(@"\A([+-]?)([0-9]+)(?:\.([0-9]+))?(?:[eE]([+-]?[0-9]+))?\z")]
        private static partial Regex ParserRegex();
    }
}
