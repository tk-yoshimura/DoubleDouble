namespace DoubleDouble {
    public sealed partial class qdouble {
        public static qdouble operator +(qdouble a, qdouble b) {
            return Add(a.GetNormalizedParts(), b.GetNormalizedParts());
        }

        public static qdouble operator -(qdouble a, qdouble b) {
            (ddouble b_hi, ddouble b_lo) = b.GetNormalizedParts();
            return Add(a.GetNormalizedParts(), (-b_hi, -b_lo));
        }

        public static qdouble operator *(qdouble a, qdouble b) {
            (ddouble a_hi, ddouble a_lo) = a.GetNormalizedParts();
            (ddouble b_hi, ddouble b_lo) = b.GetNormalizedParts();
            (ddouble hi, ddouble lo) = ddouble.Multiply(a_hi, b_hi);
            if (!ddouble.IsFinite(hi) || ddouble.IsZero(hi)) {
                return hi;
            }

            lo = ddouble.FusedMultiplyAdd(a_hi, b_lo, lo);
            lo = ddouble.FusedMultiplyAdd(a_lo, b_hi, lo);
            lo = ddouble.FusedMultiplyAdd(a_lo, b_lo, lo);

            return Normalize(hi, lo);
        }

        public static qdouble operator /(qdouble a, qdouble b) {
            ddouble b_hi = b.GetNormalizedParts().hi;
            ddouble hi = a.GetNormalizedParts().hi / b_hi;
            if (!ddouble.IsFinite(hi) || ddouble.IsZero(hi)) {
                return hi;
            }

            qdouble hirem = a - (qdouble)hi * b;
            ddouble lo = hirem.hi / b_hi;
            qdouble lorem = hirem - (qdouble)lo * b;
            lo += lorem.hi / b_hi;

            return Normalize(hi, lo);
        }

        private static qdouble Add((ddouble hi, ddouble lo) a, (ddouble hi, ddouble lo) b) {
            (ddouble upper, ddouble upper_error) = ddouble.TwoSum(a.hi, b.hi);
            if (ddouble.IsZero(a.lo) && ddouble.IsZero(b.lo)) {
                return new qdouble(upper, upper_error);
            }

            (ddouble lower, ddouble lower_error) = ddouble.TwoSum(a.lo, b.lo);
            (ddouble middle, ddouble middle_error) = ddouble.TwoSum(upper_error, lower);
            (ddouble hi, ddouble lo) = ddouble.TwoSum(upper, middle);

            return Normalize(hi, lo + middle_error + lower_error);
        }

        private (ddouble hi, ddouble lo) GetNormalizedParts() {
            return ddouble.IsZero(lo) ? (hi, lo) : ddouble.TwoSum(hi, lo);
        }

        private static qdouble Normalize(ddouble hi, ddouble lo) {
            if (ddouble.IsZero(lo)) {
                return hi;
            }

            (hi, lo) = ddouble.TwoSum(hi, lo);
            return new qdouble(hi, lo);
        }
    }
}
