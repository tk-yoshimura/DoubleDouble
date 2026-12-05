using System.Numerics;

namespace DoubleDouble {
    public sealed partial class qdouble {
        public static bool TryConvertFromChecked<TOther>(TOther value, out qdouble result) where TOther : INumberBase<TOther> =>
            TryConvertFrom(value, false, out result);

        public static bool TryConvertFromSaturating<TOther>(TOther value, out qdouble result) where TOther : INumberBase<TOther> =>
            TryConvertFrom(value, true, out result);

        public static bool TryConvertFromTruncating<TOther>(TOther value, out qdouble result) where TOther : INumberBase<TOther> =>
            TryConvertFromSaturating(value, out result);

        public static bool TryConvertToChecked<TOther>(qdouble value, out TOther result) where TOther : INumberBase<TOther> =>
            TryConvertTo(value, false, out result);

        public static bool TryConvertToSaturating<TOther>(qdouble value, out TOther result) where TOther : INumberBase<TOther> =>
            TryConvertTo(value, true, out result);

        public static bool TryConvertToTruncating<TOther>(qdouble value, out TOther result) where TOther : INumberBase<TOther> =>
            TryConvertToSaturating(value, out result);

        private static bool TryConvertFrom<TOther>(TOther value, bool saturating, out qdouble result) where TOther : INumberBase<TOther> {
            result = value switch {
                qdouble x => x,
                ddouble x => x,
                double x => x,
                float x => (double)x,
                Half x => (double)x,
                decimal x => FromDecimal(x),
                sbyte x => (double)x,
                byte x => (double)x,
                short x => (double)x,
                ushort x => (double)x,
                int x => (double)x,
                uint x => (double)x,
                long x => (ddouble)x,
                ulong x => (ddouble)x,
                nint x => (ddouble)(long)x,
                nuint x => (ddouble)(ulong)x,
                Int128 x => FromInteger((BigInteger)x, saturating),
                System.UInt128 x => FromInteger((BigInteger)x, saturating),
                BigInteger x => FromInteger(x, saturating),
                _ => null,
            };
            if (result is not null) {
                return true;
            }

            result = Zero;
            return false;
        }

        private static bool TryConvertTo<TOther>(qdouble value, bool saturating, out TOther result) where TOther : INumberBase<TOther> {
            Type target = typeof(TOther);
            if (IsIntegerTarget(target)) {
                result = ConvertToInteger<TOther>(value, saturating);
                return true;
            }

            object converted;
            if (target == typeof(qdouble)) {
                converted = value;
            }
            else if (target == typeof(ddouble)) {
                converted = (ddouble)value;
            }
            else if (target == typeof(double)) {
                converted = (double)value;
            }
            else if (target == typeof(float)) {
                converted = (float)RoundBinary(value, 24, -126);
            }
            else if (target == typeof(Half)) {
                converted = (Half)RoundBinary(value, 11, -14);
            }
            else if (target == typeof(decimal)) {
                converted = ToDecimal(value, saturating);
            }
            else {
                result = default;
                return false;
            }

            result = (TOther)converted;
            return true;
        }

        private static bool IsIntegerTarget(Type type) =>
            type == typeof(sbyte) || type == typeof(byte) || type == typeof(short) || type == typeof(ushort) ||
            type == typeof(int) || type == typeof(uint) || type == typeof(long) || type == typeof(ulong) ||
            type == typeof(nint) || type == typeof(nuint) || type == typeof(Int128) || type == typeof(System.UInt128) ||
            type == typeof(BigInteger);

        private static qdouble FromInteger(BigInteger value, bool saturating) {
            BigInteger magnitude = BigInteger.Abs(value);
            bool negative = value.Sign < 0;
            if (magnitude.GetBitLength() <= 1024) {
                qdouble result = FromRational(magnitude, BigInteger.One, negative);
                if (IsFinite(result)) {
                    return result;
                }
            }

            if (!saturating) {
                throw new OverflowException();
            }

            return negative ? MinValue : MaxValue;
        }

        private static TOther ConvertToInteger<TOther>(qdouble value, bool saturating) where TOther : INumberBase<TOther> {
            if (IsFinite(value)) {
                BigInteger integer = value.BinaryUnits() / binary_denominator;
                return saturating ? TOther.CreateSaturating(integer) : TOther.CreateChecked(integer);
            }
            if (IsNaN(value)) {
                throw new InvalidCastException();
            }
            if (!saturating || typeof(TOther) == typeof(BigInteger)) {
                throw new OverflowException();
            }

            return TOther.CreateSaturating((double)value);
        }

        private static double RoundBinary(qdouble value, int precision_bits, int min_normal_exponent) {
            if (!IsFinite(value) || IsZero(value)) {
                return (double)value;
            }

            // Round the exact expansion directly to the destination's binary grid.
            BigInteger magnitude = BigInteger.Abs(value.BinaryUnits());
            int min_shift = binary_unit_exponent + min_normal_exponent - (precision_bits - 1);
            int shift = int.Max(min_shift, (int)magnitude.GetBitLength() - precision_bits);
            BigInteger significand = RoundMagnitude(magnitude, BigInteger.One << shift);
            double rounded = double.ScaleB((double)significand, shift - binary_unit_exponent);

            return IsNegative(value) ? -rounded : rounded;
        }

        private static qdouble FromDecimal(decimal value) {
            int[] bits = decimal.GetBits(value);
            BigInteger mantissa = ((BigInteger)unchecked((uint)bits[2]) << 64)
                                | ((BigInteger)unchecked((uint)bits[1]) << 32)
                                | unchecked((uint)bits[0]);
            int scale = (bits[3] >> 16) & 0xFF;

            return FromRational(mantissa, BigInteger.Pow(10, scale), bits[3] < 0);
        }

        private static decimal ToDecimal(qdouble value, bool saturating) {
            if (IsNaN(value)) {
                throw new InvalidCastException();
            }

            bool negative = IsNegative(value);
            BigInteger max = (BigInteger)decimal.MaxValue;
            bool finite = IsFinite(value);
            BigInteger magnitude = finite ? BigInteger.Abs(value.BinaryUnits()) : BigInteger.Zero;
            if (!finite || magnitude > max * binary_denominator) {
                if (!saturating) {
                    throw new OverflowException();
                }

                return negative ? decimal.MinValue : decimal.MaxValue;
            }

            int scale = 28;
            BigInteger scaled = magnitude * BigInteger.Pow(10, scale);
            while (true) {
                BigInteger mantissa = RoundMagnitude(scaled, binary_denominator);
                if (mantissa <= max) {
                    while (scale > 0 && mantissa % 10 == 0) {
                        mantissa /= 10;
                        scale--;
                    }

                    return new decimal(
                        unchecked((int)(uint)(mantissa & uint.MaxValue)),
                        unchecked((int)(uint)((mantissa >> 32) & uint.MaxValue)),
                        unchecked((int)(uint)(mantissa >> 64)), negative, (byte)scale);
                }

                scaled /= 10;
                scale--;
            }
        }

        private static BigInteger RoundMagnitude(BigInteger numerator, BigInteger denominator) {
            BigInteger result = BigInteger.DivRem(numerator, denominator, out BigInteger remainder);
            BigInteger twice_remainder = remainder << 1;

            return twice_remainder > denominator || (twice_remainder == denominator && !result.IsEven) ? result + 1 : result;
        }
    }
}
