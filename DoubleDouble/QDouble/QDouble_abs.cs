namespace DoubleDouble {
    public sealed partial class qdouble {
        public static qdouble Abs(qdouble x) {
            return ddouble.IsNegative(x.hi) ? x.Negate() : x;
        }

        public static qdouble CopySign(qdouble value, qdouble sign) {
            bool negative = ddouble.IsNegative(value.hi);
            bool sign_negative = ddouble.IsNegative(sign.hi);

            return negative != sign_negative ? value.Negate() : value;
        }

        private qdouble Negate() {
            return new qdouble((-hi, ddouble.IsZero(lo) ? ddouble.Zero : -lo));
        }
    }
}
