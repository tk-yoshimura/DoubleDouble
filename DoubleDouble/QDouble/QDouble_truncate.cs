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

            int shift = ILogB(x) - keep_bits;
            return Ldexp(Round(Ldexp(x, -shift)), shift);
        }
    }
}
