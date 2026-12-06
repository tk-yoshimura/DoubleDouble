namespace DoubleDouble {
    public partial struct ddouble {
        public static ddouble Floor(ddouble x) {
            double nhi = double.Floor(x.hi), nlo = double.Floor(x.lo);

            return (nhi < x.hi) ? nhi : new ddouble(nhi, nlo);
        }

        public static ddouble Ceiling(ddouble x) {
            double nhi = double.Ceiling(x.hi), nlo = double.Ceiling(x.lo);

            return (nhi > x.hi) ? nhi : new ddouble(nhi, nlo);
        }

        public static ddouble Round(ddouble x) {
            ddouble integer = Truncate(x);
            ddouble fraction = Abs(x - integer);
            if (fraction > 0.5d || (fraction == 0.5d && !IsZero(FastModPower2(integer, 1, 2d)))) {
                return integer + (IsNegative(x) ? -1d : 1d);
            }

            return integer;
        }

        public static ddouble Truncate(ddouble x) {
            return IsNegative(x) ? Ceiling(x) : Floor(x);
        }

        public static ddouble TruncateMantissa(ddouble x, int keep_bits) {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(keep_bits, nameof(keep_bits));
            if (!IsFinite(x) || IsZero(x)) {
                return x;
            }

            int shifts = ILogB(x) - keep_bits;
            double hi = double.ScaleB(double.Round(double.ScaleB(x.hi, -shifts)), shifts);
            double lo = double.ScaleB(double.Round(double.ScaleB(x.lo, -shifts)), shifts);

            return new ddouble(hi, lo);
        }
    }
}
