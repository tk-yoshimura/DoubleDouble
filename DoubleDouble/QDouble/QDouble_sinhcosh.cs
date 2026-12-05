namespace DoubleDouble {
    public sealed partial class qdouble {
        public static qdouble Sinh(qdouble x) {
            if (IsZero(x)) {
                return x;
            }

            qdouble abs_x = Abs(x);
            if (abs_x >= 709d) {
                // Apply the factor of 1/2 before the exponential can overflow.
                return CopySign(Exp(abs_x - Ln2), x);
            }

            return Ldexp(Expm1(x) - Expm1(-x), -1);
        }

        public static qdouble Cosh(qdouble x) {
            qdouble abs_x = Abs(x);
            if (abs_x >= 709d) {
                return Exp(abs_x - Ln2);
            }

            return Ldexp(Exp(abs_x) + Exp(-abs_x), -1);
        }

        public static qdouble Tanh(qdouble x) {
            if (IsZero(x) || IsNaN(x)) {
                return x;
            }

            qdouble abs_x = Abs(x), y;
            if (abs_x < 37d) {
                qdouble expm1 = Expm1(Ldexp(abs_x, 1));
                y = expm1 / (expm1 + 2d);
            }
            else if (abs_x < 373d) {
                // The omitted term is below quad-double precision. Scale before underflow.
                y = 1d - Exp(Ln2 - Ldexp(abs_x, 1));
            }
            else {
                y = One;
            }

            return CopySign(y, x);
        }
    }
}
