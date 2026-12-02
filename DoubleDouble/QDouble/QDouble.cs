namespace DoubleDouble {
    /// <summary>Represents a quad-double value as the sum of two double-double components.</summary>
    public sealed partial class qdouble {
        private readonly ddouble hi, lo;

        public qdouble(ddouble hi, ddouble lo) : this(NormalizeInput(hi, lo)) { }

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

            return RoundToDouble(value.hi, value.lo);
        }

        public static implicit operator qdouble(ddouble value) {
            return new qdouble((value, ddouble.Zero));
        }

        public static explicit operator ddouble(qdouble value) {
            ArgumentNullException.ThrowIfNull(value);

            return ddouble.IsZero(value.lo) ? value.hi : value.hi + value.lo;
        }

        private static (ddouble hi, ddouble lo) NormalizeInput(ddouble hi, ddouble lo) {
            if (!ddouble.IsFinite(hi) || ddouble.IsZero(lo)) {
                return (hi, ddouble.Zero);
            }

            (ddouble sum, ddouble error) = ddouble.TwoSum(hi, lo);
            if (!ddouble.IsInfinity(sum) || !ddouble.IsFinite(lo)) {
                return (sum, error);
            }

            bool negative = ddouble.IsNegative(sum);
            (ddouble excess, ddouble residual) = GetOverflowExcess(hi, lo, negative);
            if (!IsBelowOverflowMidpoint(excess, residual)) {
                return (sum, ddouble.Zero);
            }

            ddouble upper = new ddouble((double.MaxValue, excess.Hi));
            ddouble lower = (ddouble)excess.Lo + residual;

            return negative ? (-upper, -lower) : (upper, lower);
        }

        private static double RoundToDouble(ddouble sum, ddouble error) {
            double rounded = sum.Hi;
            if (ddouble.IsZero(error)) {
                return rounded;
            }

            // The residual can move the exact sum across a midpoint rounded in the high part.
            bool upward = error > 0d;
            double next = upward ? double.BitIncrement(rounded) : double.BitDecrement(rounded);
            double gap = double.IsFinite(next) ? next - rounded
                : rounded - (upward ? double.BitDecrement(rounded) : double.BitIncrement(rounded));
            double half_gap = gap * 0.5d;
            ddouble offset = (sum.Lo - half_gap) + error;
            bool past_midpoint = upward ? offset > 0d : offset < 0d;
            bool odd_tie = ddouble.IsZero(offset) && (BitConverter.DoubleToInt64Bits(rounded) & 1L) != 0L;

            return half_gap != 0d && (past_midpoint || odd_tie) ? next : rounded;
        }

        private static (ddouble hi, ddouble lo) GetOverflowExcess(ddouble a, ddouble b, bool negative) {
            if (negative) {
                (a, b) = (-a, -b);
            }
            if (a.Hi < b.Hi) {
                (a, b) = (b, a);
            }

            // Subtract MaxValue before summing to retain the low words at the overflow midpoint.
            return ddouble.TwoSum(a - double.MaxValue, b);
        }

        private static bool IsBelowOverflowMidpoint(ddouble excess, ddouble residual) {
            return (excess - double.ScaleB(1d, 970)) + residual < 0d;
        }
    }
}
