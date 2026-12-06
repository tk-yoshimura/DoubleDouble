namespace DoubleDouble {
    public partial struct ddouble {
        public static ddouble Beta(ddouble a, ddouble b) {
            if (!(a > 0d) || !(b > 0d)) {
                return NaN;
            }

            if (a == 1d && IsFinite(b)) {
                return Rcp(b);
            }
            if (b == 1d && IsFinite(a)) {
                return Rcp(a);
            }

            ddouble c = a + b;

            if (a >= 0.25d && b >= 0.25d && c <= 100d) {
                ddouble y = Gamma(a) * Gamma(b) / Gamma(c);

                return y;
            }
            else {
                ddouble y = Exp(LogBeta(a, b));

                return y;
            }
        }

        public static ddouble LogBeta(ddouble a, ddouble b) {
            if (!(a > 0d) || !(b > 0d)) {
                return NaN;
            }

            if (a < b) {
                (a, b) = (b, a);
            }
            if (!IsFinite(a)) {
                return NaN;
            }
            if (b == 1d) {
                return -Log(a);
            }
            if (a < 128d) {
                return LogGamma(a) + LogGamma(b) - LogGamma(a + b);
            }

            ddouble ratio = b / a, log_a = Log(a);
            if (b < 128d && ILogB(ratio) < -112) {
                return LogGamma(b) - b * log_a;
            }

            // Subtract the large-shape Stirling terms symbolically before evaluating them.
            ddouble log_ratio = Log1p(ratio);
            ddouble difference = a * log_ratio + (b - 0.5d) * log_ratio;
            ddouble correction = SterlingTerm(a) - SterlingTerm(a + b);
            if (b < 128d) {
                return LogGamma(b) - b * log_a + (b - difference) + correction;
            }

            ddouble log_b = Log(b);
            return b * (log_b - log_a) - difference - Ldexp(log_b, -1)
                 + Consts.LogGamma.LogPi2Half + correction + SterlingTerm(b);
        }
    }
}