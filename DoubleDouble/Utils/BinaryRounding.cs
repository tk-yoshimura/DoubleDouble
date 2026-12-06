using System.Numerics;

namespace DoubleDouble {
    internal static class BinaryRounding {
        internal const int UnitExponent = 1074;
        internal static readonly BigInteger Denominator = BigInteger.One << UnitExponent;

        internal static BigInteger Units(double value) {
            (int sign, int exponent, ulong mantissa, bool zero) = FloatSplitter.Split(value);
            if (zero) {
                return BigInteger.Zero;
            }

            int shift = exponent + UnitExponent - FloatSplitter.MantissaBits;
            BigInteger units = shift >= 0 ? (BigInteger)mantissa << shift : mantissa >> -shift;
            return sign < 0 ? -units : units;
        }

        internal static BigInteger Round(BigInteger numerator, BigInteger denominator, bool ties_up = false) {
            BigInteger result = BigInteger.DivRem(numerator, denominator, out BigInteger remainder);
            int midpoint = (remainder << 1).CompareTo(denominator);
            return midpoint > 0 || (midpoint == 0 && (ties_up || !result.IsEven)) ? result + 1 : result;
        }

        internal static double ScaleToSubnormal(BigInteger units, int n) {
            BigInteger rounded = Round(BigInteger.Abs(units), BigInteger.One << -n);
            double result = double.ScaleB((double)rounded, -UnitExponent);
            return units.Sign < 0 ? -result : result;
        }

        internal static (int exponent, BigInteger significand) RoundDecimal(BigInteger magnitude, int digits) {
            int bin_exponent = (int)magnitude.GetBitLength() - 1 - UnitExponent;
            int exponent = FloatSplitter.EstimateDecimalExponent(bin_exponent);

            // The significand is below two, so only the next power of ten can be crossed.
            int next_exponent = exponent + 1;
            BigInteger power = BigInteger.Pow(10, int.Abs(next_exponent));
            if (next_exponent >= 0 ? magnitude >= Denominator * power : magnitude * power >= Denominator) {
                exponent++;
            }

            int shift = digits - exponent;
            BigInteger rounded = shift >= 0
                ? Round(magnitude * BigInteger.Pow(10, shift), Denominator, ties_up: true)
                : Round(magnitude, Denominator * BigInteger.Pow(10, -shift), ties_up: true);

            if (rounded >= BigInteger.Pow(10, digits + 1)) {
                return (exponent + 1, rounded / 10);
            }

            return (exponent, rounded);
        }

        internal static decimal ToDecimal(BigInteger magnitude, bool negative) {
            BigInteger limit = (BigInteger)decimal.MaxValue;
            if (magnitude > limit * Denominator) {
                throw new OverflowException();
            }

            int scale = 28;
            BigInteger scaled = magnitude * BigInteger.Pow(10, scale);
            BigInteger significand = Round(scaled, Denominator);
            while (significand > limit) {
                scale--;
                scaled /= 10;
                significand = Round(scaled, Denominator);
            }
            while (scale > 0 && significand % 10 == 0) {
                scale--;
                significand /= 10;
            }

            return new decimal(
                unchecked((int)(uint)(significand & uint.MaxValue)),
                unchecked((int)(uint)((significand >> 32) & uint.MaxValue)),
                unchecked((int)(uint)(significand >> 64)), negative, (byte)scale);
        }
    }
}
