namespace DoubleDouble {
    public sealed partial class qdouble {
        public static qdouble Sqrt(qdouble x) {
            if (ddouble.IsZero(x.hi)) {
                return x;
            }
            if (ddouble.IsNegative(x.hi) || ddouble.IsNaN(x.hi)) {
                return ddouble.NaN;
            }
            if (ddouble.IsInfinity(x.hi)) {
                return x;
            }

            (int exponent, qdouble fraction) = Frexp(x);
            int remainder = exponent & 1;
            fraction = Ldexp(fraction, remainder);

            qdouble a = 1d / double.Sqrt(fraction.hi.Hi);
            a = Refine(a);
            a = Refine(a);

            return Ldexp(fraction * a, (exponent - remainder) / 2);

            qdouble Refine(qdouble a) {
                qdouble h = 1d - fraction * a * a;
                return a * (1d + Ldexp(h * (4d + h * 3d), -3));
            }
        }

        public static qdouble Cbrt(qdouble x) {
            if (ddouble.IsZero(x.hi) || !ddouble.IsFinite(x.hi)) {
                return x;
            }

            (int exponent, qdouble fraction) = Frexp(Abs(x));
            int remainder = (exponent % 3 + 3) % 3;
            fraction = Ldexp(fraction, remainder);

            qdouble a = 1d / double.Cbrt(fraction.hi.Hi);
            a = Refine(a);
            a = Refine(a);

            return CopySign(Ldexp(fraction * a * a, (exponent - remainder) / 3), x);

            qdouble Refine(qdouble a) {
                qdouble h = 1d - fraction * a * a * a;
                return a * (1d + h * (27d + h * (18d + h * 14d)) * ddouble.Consts.Cbrt.Rcp81);
            }
        }

        public static qdouble RootN(qdouble x, int n) {
            if (n == 0 || ((n & 1) == 0 && ddouble.IsNegative(x.hi) && !ddouble.IsZero(x.hi))) {
                return ddouble.NaN;
            }

            if (!ddouble.IsFinite(x.hi) || ddouble.IsZero(x.hi)) {
                return n < 0 ? 1d / x : x;
            }

            long degree = long.Abs(n);
            qdouble y = degree switch {
                1 => x,
                2 => Sqrt(x),
                3 => Cbrt(x),
                4 => Sqrt(Sqrt(x)),
                6 => Sqrt(Cbrt(x)),
                8 => Sqrt(Sqrt(Sqrt(x))),
                9 => Cbrt(Cbrt(x)),
                _ => CopySign(PositiveRootN(Abs(x), degree), x),
            };

            return n < 0 ? 1d / y : y;
        }

        public static qdouble Hypot(qdouble x, qdouble y) {
            if (IsInfinity(x) || IsInfinity(y)) {
                return PositiveInfinity;
            }
            if (IsNaN(x) || IsNaN(y)) {
                return NaN;
            }
            if (IsZero(x) || IsZero(y)) {
                return IsZero(x) ? Abs(y) : Abs(x);
            }

            (int scale, (x, y)) = AdjustScale(0, (x, y));
            return ScalePositiveResult(Sqrt(x * x + y * y), -scale);
        }

        private static qdouble PositiveRootN(qdouble x, long degree) {
            (int exponent, qdouble fraction) = Frexp(x);
            int scale = (int)(exponent / degree), remainder = (int)(exponent % degree);
            qdouble y = double.Exp2((remainder + double.Log2(fraction.hi.Hi)) / degree);

            y = Refine(y);
            y = Refine(y);

            return Ldexp(y, scale);

            qdouble Refine(qdouble y) {
                (int power_exponent, qdouble power_fraction) = RootPower(y, degree);
                qdouble h = (Ldexp(fraction, remainder - power_exponent) - power_fraction) / power_fraction / (double)degree;

                // Quadratic expansion of (1 + degree * h)^(1 / degree).
                return y + y * h * (1d - h * ((degree - 1) * 0.5d));
            }
        }

        private static (int exponent, qdouble fraction) RootPower(qdouble x, long degree) {
            int exponent = 0;
            qdouble fraction = 1d;
            (int factor_exponent, qdouble factor) = Frexp(x);

            // Keep each power normalized even when the unscaled power is subnormal or overflows.
            while (true) {
                if ((degree & 1) != 0) {
                    (int shift, fraction) = Frexp(fraction * factor);
                    exponent += factor_exponent + shift;
                }

                degree >>= 1;
                if (degree == 0) {
                    return (exponent, fraction);
                }

                (int factor_shift, factor) = Frexp(factor * factor);
                factor_exponent = 2 * factor_exponent + factor_shift;
            }
        }
    }
}
