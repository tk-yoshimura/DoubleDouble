namespace DoubleDouble {
    public sealed partial class qdouble {
        public static int ILogB(qdouble x) => ddouble.ILogB(x.GetNormalizedParts().hi);

        public static qdouble Ldexp(qdouble x, int n) {
            if (n == 0) {
                return x;
            }

            ddouble hi = ddouble.Ldexp(x.hi, n), lo = ddouble.Ldexp(x.lo, n);
            if (ddouble.IsFinite(hi) && ddouble.IsFinite(lo)) {
                return new qdouble(hi, lo);
            }

            // Normalize overlapping components before scaling past the exponent range.
            (hi, lo) = x.GetNormalizedParts();
            hi = ddouble.Ldexp(hi, n);

            return ddouble.IsFinite(hi) ? new qdouble(hi, ddouble.Ldexp(lo, n)) : hi;
        }

        public static qdouble Ldexp(qdouble x, long n) => Ldexp(x, (int)long.Clamp(n, int.MinValue, int.MaxValue));

        public static qdouble ScaleB(qdouble x, int n) => Ldexp(x, n);

        public static qdouble ScaleB(qdouble x, long n) => Ldexp(x, n);

        public static (int exp, qdouble value) Frexp(qdouble x) {
            (ddouble hi, ddouble lo) = x.GetNormalizedParts();
            if (!ddouble.IsFinite(hi)) {
                return (0, ddouble.NaN);
            }
            if (ddouble.IsZero(hi)) {
                return (0, hi);
            }

            int exp = ddouble.ILogB(hi);
            ddouble bound = double.ScaleB(1d, exp);
            bool negative = ddouble.IsNegative(hi);
            int? comparison = CompareParts((hi, lo), (negative ? -bound : bound, ddouble.Zero));
            if (negative ? comparison > 0 : comparison < 0) {
                exp--;
            }

            return (exp, Ldexp(x, -exp));
        }

        public static (int exp, qdouble x) AdjustScale(int exp, qdouble x) {
            int max_exp = ILogB(x);
            int shift = GetScaleShift(exp, max_exp);

            return (shift, AdjustScaleValue(x, shift, max_exp));
        }

        public static (int exp, (qdouble a, qdouble b) scaled) AdjustScale(int exp, (qdouble a, qdouble b) v) {
            int max_exp = int.Max(ILogB(v.a), ILogB(v.b));
            int shift = GetScaleShift(exp, max_exp);

            return (shift, (AdjustScaleValue(v.a, shift, max_exp), AdjustScaleValue(v.b, shift, max_exp)));
        }

        public static (int exp, (qdouble a, qdouble b, qdouble c) scaled) AdjustScale(int exp, (qdouble a, qdouble b, qdouble c) v) {
            int max_exp = int.Max(ILogB(v.a), int.Max(ILogB(v.b), ILogB(v.c)));
            int shift = GetScaleShift(exp, max_exp);

            return (shift, (AdjustScaleValue(v.a, shift, max_exp), AdjustScaleValue(v.b, shift, max_exp),
                            AdjustScaleValue(v.c, shift, max_exp)));
        }

        public static (int exp, (qdouble a, qdouble b, qdouble c, qdouble d) scaled) AdjustScale(int exp, (qdouble a, qdouble b, qdouble c, qdouble d) v) {
            int max_exp = int.Max(int.Max(ILogB(v.a), ILogB(v.b)), int.Max(ILogB(v.c), ILogB(v.d)));
            int shift = GetScaleShift(exp, max_exp);

            return (shift, (AdjustScaleValue(v.a, shift, max_exp), AdjustScaleValue(v.b, shift, max_exp),
                            AdjustScaleValue(v.c, shift, max_exp), AdjustScaleValue(v.d, shift, max_exp)));
        }

        private static int GetScaleShift(int exp, int max_exp) {
            return max_exp is int.MinValue or int.MaxValue ? 0 : (int)long.Clamp((long)exp - max_exp, int.MinValue, int.MaxValue);
        }

        private static qdouble AdjustScaleValue(qdouble x, int shift, int max_exp) {
            return max_exp switch {
                int.MaxValue => ddouble.NaN,
                int.MinValue => x.GetNormalizedParts().hi,
                _ => Ldexp(x, shift),
            };
        }
    }
}
