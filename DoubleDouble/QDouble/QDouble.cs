namespace DoubleDouble {
    /// <summary>Represents a quad-double value as the sum of two double-double components.</summary>
    public sealed partial class qdouble {
        private readonly ddouble hi, lo;

        public qdouble(ddouble hi, ddouble lo) {
            if (!ddouble.IsFinite(hi) || ddouble.IsZero(lo)) {
                (this.hi, this.lo) = (hi, ddouble.Zero);
                return;
            }

            (ddouble sum, ddouble error) = ddouble.TwoSum(hi, lo);
            if (ddouble.IsInfinity(sum) && ddouble.IsFinite(lo)) {
                bool negative = ddouble.IsNegative(sum);
                (ddouble a, ddouble b) = negative ? (-hi, -lo) : (hi, lo);
                if (a.Hi < b.Hi) {
                    (a, b) = (b, a);
                }

                // Subtract MaxValue before summing to retain the low words at the overflow midpoint.
                (ddouble excess, ddouble residual) = ddouble.TwoSum(a - double.MaxValue, b);
                if ((excess - double.ScaleB(1d, 970)) + residual < 0d) {
                    ddouble upper = new ddouble((double.MaxValue, excess.Hi));
                    ddouble lower = (ddouble)excess.Lo + residual;
                    (sum, error) = negative ? (-upper, -lower) : (upper, lower);
                }
            }

            (this.hi, this.lo) = (sum, error);
        }

        private qdouble((ddouble hi, ddouble lo) parts) {
            (hi, lo) = parts;
        }

        public ddouble Hi => hi;

        public ddouble Lo => lo;

        public static implicit operator qdouble(double value) {
            return new qdouble(((ddouble)value, ddouble.Zero));
        }

        public static explicit operator double(qdouble value) {
            ArgumentNullException.ThrowIfNull(value);

            double rounded = value.hi.Hi;
            ddouble error = value.lo;
            if (ddouble.IsZero(error)) {
                return rounded;
            }

            // The residual can move the exact sum across a midpoint rounded in the high part.
            bool upward = error > 0d;
            double next = upward ? double.BitIncrement(rounded) : double.BitDecrement(rounded);
            double gap = double.IsFinite(next) ? next - rounded
                : rounded - (upward ? double.BitDecrement(rounded) : double.BitIncrement(rounded));
            double half_gap = gap * 0.5d;
            ddouble offset = (value.hi.Lo - half_gap) + error;
            bool past_midpoint = upward ? offset > 0d : offset < 0d;
            bool odd_tie = ddouble.IsZero(offset) && (BitConverter.DoubleToInt64Bits(rounded) & 1L) != 0L;

            return half_gap != 0d && (past_midpoint || odd_tie) ? next : rounded;
        }

        public static implicit operator qdouble(ddouble value) {
            return new qdouble((value, ddouble.Zero));
        }

        public static explicit operator ddouble(qdouble value) {
            ArgumentNullException.ThrowIfNull(value);

            return ddouble.IsZero(value.lo) ? value.hi : value.hi + value.lo;
        }
    }
}
