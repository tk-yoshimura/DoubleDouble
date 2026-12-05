namespace DoubleDouble {
    public partial struct ddouble {
        public static ddouble Agm(ddouble a, ddouble b) {
            if (IsNegative(a) || IsNegative(b) || IsNaN(a) || IsNaN(b)) {
                return NaN;
            }

            if (IsZero(a) || IsZero(b)) {
                return 0d;
            }

            if (IsInfinity(a) || IsInfinity(b)) {
                return PositiveInfinity;
            }

            if (a < b) {
                (b, a) = (a, b);
            }

            int a_exp = ILogB(a), b_exp = ILogB(b);

            const int eps_approximate_threshold = 60;

            // agm(c a, c b) = c agm(a, b)
            // agm(1, t) approx %pi / (2 * log(4 / t))  (t << 1)
            if (a_exp - b_exp >= eps_approximate_threshold) {
                (a, b) = (ScaleB(a, -a_exp), ScaleB(b, -b_exp));

                ddouble v = Pi / (2d * (Ln2 * (2 + (a_exp - b_exp)) + Log(a / b)));
                ddouble u = a * Ldexp(v, a_exp);

                return u;
            }

            (a, b) = (ScaleB(a, -a_exp), ScaleB(b, -a_exp));

            if (IsZero(a) || IsZero(b)) {
                return 0d;
            }

            for (int i = 0; i < 16; i++) {
                (a, b) = (Ldexp(a + b, -1), GeometricMean(a, b));

                if (a == b) {
                    break;
                }
            }

            ddouble y = Ldexp(a, a_exp);

            return y;
        }

        public static ddouble GeometricMean(ddouble a, ddouble b) {
            if (IsNaN(a) || IsNaN(b)) {
                return NaN;
            }

            if (IsZero(a) || IsZero(b)) {
                return 0d;
            }

            (int exp_a, a) = AdjustScale(0, a);
            (int exp_b, b) = AdjustScale(0, b);

            int exp = exp_a + exp_b;
            int exp_c = exp / 2;

            b = Ldexp(b, exp_c * 2 - exp);

            ddouble c = Ldexp(Sqrt(a * b), -exp_c);

            return c;
        }

        public static ddouble GeometricMean(ddouble a, ddouble b, ddouble c) {
            if (IsNaN(a) || IsNaN(b) || IsNaN(c)) {
                return NaN;
            }

            if (IsZero(a) || IsZero(b) || IsZero(c)) {
                return 0d;
            }

            (int exp_a, a) = AdjustScale(0, a);
            (int exp_b, b) = AdjustScale(0, b);
            (int exp_c, c) = AdjustScale(0, c);

            int exp = exp_a + exp_b + exp_c;
            int exp_d = exp / 3;

            c = Ldexp(c, exp_d * 3 - exp);

            ddouble d = Ldexp(Cbrt(a * b * c), -exp_d);

            return d;
        }
    }
}