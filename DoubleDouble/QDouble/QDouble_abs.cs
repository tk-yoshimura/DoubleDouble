namespace DoubleDouble {
    public sealed partial class qdouble {
        public static qdouble Abs(qdouble x) {
            return ddouble.IsNegative(x.GetNormalizedParts().hi) ? new qdouble(-x.hi, -x.lo) : x;
        }

        public static qdouble CopySign(qdouble value, qdouble sign) {
            bool negative = ddouble.IsNegative(value.GetNormalizedParts().hi);
            bool sign_negative = ddouble.IsNegative(sign.GetNormalizedParts().hi);

            return negative != sign_negative ? new qdouble(-value.hi, -value.lo) : value;
        }
    }
}
