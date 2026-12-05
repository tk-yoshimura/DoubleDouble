using System.Numerics;

namespace DoubleDouble {
    public sealed partial class qdouble {
        public static qdouble Asin(qdouble x) {
            if (!(x >= -1d && x <= 1d)) {
                return NaN;
            }
            if (ILogB(x) < trig_tiny_exponent) {
                return x;
            }

            qdouble abs_x = Abs(x);
            if (abs_x < 0.125d) {
                qdouble z = x * x;
                qdouble[] coefficients = AsinConsts.Coefficients;
                qdouble y = coefficients[^1];
                for (int i = coefficients.Length - 2; i >= 0; i--) {
                    y = y * z + coefficients[i];
                }

                return x * y;
            }

            return Atan2(x, Sqrt((1d - abs_x) * (1d + abs_x)));
        }

        public static qdouble Acos(qdouble x) {
            if (x > 0.5d && x <= 1d) {
                // Preserve the small angle near x = 1.
                return Atan(Sqrt((1d - x) * (1d + x)) / x);
            }

            return Ldexp(Pi, -1) - Asin(x);
        }

        public static qdouble Atan(qdouble x) {
            if (ILogB(x) < trig_tiny_exponent) {
                return x;
            }
            if (IsNaN(x)) {
                return NaN;
            }
            if (IsInfinity(x)) {
                return CopySign(Ldexp(Pi, -1), x);
            }
            if (IsNegative(x)) {
                return -Atan(-x);
            }
            if (x > 1d) {
                return Ldexp(Pi, -1) - Atan(1d / x);
            }
            if (x == 1d) {
                return Ldexp(Pi, -2);
            }

            qdouble z = x * x;
            if (x > 0.25d) {
                return Ldexp(Atan(x / (1d + Sqrt(1d + z))), 1);
            }

            (qdouble numerator, qdouble denominator)[] coefficients = AtanConsts.Coefficients;
            (qdouble p, qdouble q) = coefficients[^1];
            for (int i = coefficients.Length - 2; i >= 0; i--) {
                p = p * z + coefficients[i].numerator;
                q = q * z + coefficients[i].denominator;
            }

            return x * (p / q);
        }

        public static qdouble Atan2(qdouble y, qdouble x) {
            if (!IsFinite(x) || !IsFinite(y)) {
                return NaN;
            }
            if (IsZero(y)) {
                return IsNegative(x) ? CopySign(Pi, y) : y;
            }
            if (IsZero(x)) {
                return CopySign(Ldexp(Pi, -1), y);
            }

            bool horizontal = Abs(x) >= Abs(y);
            qdouble numerator = horizontal ? y : x, denominator = horizontal ? x : y;
            int exponent = ILogB(denominator);
            qdouble ratio;
            if (ILogB(numerator) - exponent < NormalMinExponent) {
                // Round once when the ratio may be subnormal.
                ratio = FromRational(BigInteger.Abs(numerator.BinaryUnits()), BigInteger.Abs(denominator.BinaryUnits()),
                    IsNegative(numerator) != IsNegative(denominator));
            }
            else {
                ratio = Ldexp(numerator, -exponent) / Ldexp(denominator, -exponent);
            }

            qdouble angle = Atan(ratio);
            if (horizontal) {
                return IsPositive(x) ? angle : angle + CopySign(Pi, y);
            }

            return CopySign(Ldexp(Pi, -1), y) - angle;
        }

        private static class AsinConsts {
            public static readonly qdouble[] Coefficients = GenerateCoefficients();

            private static qdouble[] GenerateCoefficients() {
                // Terms through x^73 keep the Taylor tail below quad-double precision at |x| <= 1/8.
                qdouble[] coefficients = new qdouble[37];
                coefficients[0] = One;
                for (int n = 1; n < coefficients.Length; n++) {
                    int odd = 2 * n - 1;
                    coefficients[n] = coefficients[n - 1] * (double)(odd * odd) / (2 * n * (2 * n + 1));
                }

                return coefficients;
            }
        }

        private static class AtanConsts {
            public static readonly (qdouble numerator, qdouble denominator)[] Coefficients = GenerateCoefficients();

            private static (qdouble, qdouble)[] GenerateCoefficients() {
                const int degree = 20;
                BigInteger[] numerator = new BigInteger[degree + 1], denominator = new BigInteger[degree + 1];
                numerator[0] = BigInteger.One;
                denominator[0] = 4 * degree + 1;

                // The [20/20] Padé approximant is a convergent of the continued fraction
                // atan(x)/x = 1 / (1 + x² / (3 + 4x² / (5 + 9x² / (7 + ...)))).
                for (int k = 2 * degree; k >= 1; k--) {
                    (numerator, denominator) = (denominator, numerator);
                    for (int i = degree; i >= 1; i--) {
                        denominator[i] = (2 * k - 1) * numerator[i] + k * k * denominator[i - 1];
                    }
                    denominator[0] = (2 * k - 1) * numerator[0];
                }

                (qdouble, qdouble)[] coefficients = new (qdouble, qdouble)[degree + 1];
                BigInteger scale = denominator[0];
                for (int i = 0; i < coefficients.Length; i++) {
                    coefficients[i] = (FromRational(numerator[i], scale, false), FromRational(denominator[i], scale, false));
                }

                return coefficients;
            }
        }
    }
}
