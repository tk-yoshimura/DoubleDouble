using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace DoubleDouble {
    internal readonly partial struct UInt128 : IFormattable {

        private const int DecimalChunkWidth = 18;
        private const UInt64 DecimalChunkRadix = 1000000000000000000ul;
        private const int DecimalBlockBits = 56;

        public override string ToString() {
            if (hi == 0) {
                return lo.ToString();
            }

            Span<char> text = stackalloc char[MaxValueDigits];
            return new string(text[..WriteDecimalDigits(text)]);
        }

        internal int WriteDecimalDigits(Span<char> destination) {
            if (hi == 0) {
                return lo.TryFormat(destination, out int written) ? written : 0;
            }

            // Consume the 128 bits as a 16-bit block followed by two 56-bit blocks.
            const UInt64 blockMask = (1ul << DecimalBlockBits) - 1;
            UInt64 upper = hi >> (2 * DecimalBlockBits - UIntUtil.UInt64Bits);
            UInt64 middle = ((hi << (UIntUtil.UInt64Bits - DecimalBlockBits)) | (lo >> DecimalBlockBits)) & blockMask;
            UInt64 carry = SplitDecimalBlock(upper, middle, out UInt64 remainder);
            UInt64 next = SplitDecimalBlock(remainder, lo & blockMask, out UInt64 low);
            UInt64 top = SplitDecimalBlock(carry, next, out UInt64 mid);

            int tailLength = top == 0 ? DecimalChunkWidth : 2 * DecimalChunkWidth;
            if (destination.Length <= tailLength ||
                !(top == 0 ? mid : top).TryFormat(destination[..^tailLength], out int offset)) {
                return 0;
            }

            if (top != 0) {
                mid.TryFormat(destination.Slice(offset, DecimalChunkWidth), out _, "D18");
                offset += DecimalChunkWidth;
            }
            low.TryFormat(destination.Slice(offset, DecimalChunkWidth), out _, "D18");
            return offset + DecimalChunkWidth;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static UInt64 SplitDecimalBlock(UInt64 upper, UInt64 lower, out UInt64 remainder) {
            const UInt64 reciprocal = 1329227995784915872ul; // floor(2^(64 + 56) / 10^18)
            UInt64 quotient = Math.BigMul(upper, reciprocal, out _);
            // The estimate can be one too small. The residual fits in 64 bits even when the dividend does not.
            remainder = unchecked(((upper << DecimalBlockBits) | lower) - quotient * DecimalChunkRadix);
            if (remainder >= DecimalChunkRadix) {
                quotient++;
                remainder -= DecimalChunkRadix;
            }
            return quotient;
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