using System.Numerics;

namespace DoubleDouble {
    public sealed partial class qdouble {
        public static qdouble Floor(qdouble x) {
            ddouble hi = ddouble.Floor(x.hi);
            return hi < x.hi ? hi : new qdouble(hi, ddouble.Floor(x.lo));
        }

        public static qdouble Ceiling(qdouble x) {
            ddouble hi = ddouble.Ceiling(x.hi);
            return hi > x.hi ? hi : new qdouble(hi, ddouble.Ceiling(x.lo));
        }

        public static qdouble Round(qdouble x) {
            qdouble integer = Truncate(x);
            qdouble fraction = Abs(x - integer);
            if (fraction > 0.5d || (fraction == 0.5d && !IsZero(FastModPower2(integer, 1, 2d)))) {
                return integer + (IsNegative(x) ? -1d : 1d);
            }

            return integer;
        }

        public static qdouble Truncate(qdouble x) {
            return IsNegative(x) ? Ceiling(x) : Floor(x);
        }

        public static qdouble TruncateMantissa(qdouble x, int keep_bits) {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(keep_bits);
            if (!IsFinite(x) || IsZero(x)) {
                return x;
            }

            int exponent = ILogB(x);
            if (keep_bits >= 1023) {
                // Scaling the leading word up to the integer grid can overflow.
                int unit_shift = exponent + binary_unit_exponent - keep_bits;
                if (unit_shift <= 0) {
                    return x;
                }

                BigInteger units = x.BinaryUnits();
                BigInteger rounded = BinaryRounding.Round(BigInteger.Abs(units), BigInteger.One << unit_shift);
                return FromRational(rounded, BigInteger.One, units.Sign < 0, unit_shift - binary_unit_exponent);
            }

            int shift = exponent - keep_bits;
            return Ldexp(Round(Ldexp(x, -shift)), shift);
        }
    }
}
