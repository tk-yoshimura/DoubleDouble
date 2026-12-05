using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using NativeUInt128 = System.UInt128;

namespace DoubleDouble {
    internal readonly partial struct UInt128 : IFormattable {

        public override string ToString() => hi == 0 ? lo.ToString() : new NativeUInt128(hi, lo).ToString();

        internal int WriteDecimalDigits(Span<char> destination) {
            new NativeUInt128(hi, lo).TryFormat(destination, out int written);
            return written;
        }

        public string ToString([AllowNull] string format, [AllowNull] IFormatProvider formatProvider) {
            if (string.IsNullOrWhiteSpace(format)) {
                return ToString();
            }

            format = format.Trim();

            int digits = 0;
            if (format.Length > 1) {
                if (!int.TryParse(format.AsSpan(1), NumberStyles.Integer, CultureInfo.InvariantCulture, out digits)) {
                    throw new FormatException(format);
                }
            }

            if (format[0] == 'd' || format[0] == 'D') {
                string dec = ToString();
                if (dec.Length < digits) {
                    dec = $"{new string('0', digits - dec.Length)}{dec}";
                }

                return dec;
            }

            if (format[0] == 'x' || format[0] == 'X') {
                string hex = (format[0] == 'x')
                    ? $"{e3:x8}{e2:x8}{e1:x8}{e0:x8}".TrimStart('0')
                    : $"{e3:X8}{e2:X8}{e1:X8}{e0:X8}".TrimStart('0');

                if (hex.Length < digits) {
                    hex = $"{new string('0', digits - hex.Length)}{hex}";
                }

                if (hex.Length < 1) {
                    hex = "0";
                }

                return hex;
            }

            throw new FormatException(format);
        }

        public string ToString(string format) {
            return ToString(format, null);
        }
    }
}