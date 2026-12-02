namespace DoubleDouble {
    /// <summary>Represents a quad-double value as the sum of two double-double components.</summary>
    public sealed partial class qdouble {
        private readonly ddouble hi, lo;

        public qdouble(ddouble hi, ddouble lo) {
            this.hi = hi;
            this.lo = lo;
        }

        private qdouble((ddouble hi, ddouble lo) parts) : this(parts.hi, parts.lo) { }

        public ddouble Hi => hi;

        public ddouble Lo => lo;

        public static implicit operator qdouble(double value) {
            return new qdouble(value, ddouble.Zero);
        }

        public static explicit operator double(qdouble value) {
            ArgumentNullException.ThrowIfNull(value);

            (ddouble sum, ddouble error) = value.GetNormalizedParts();
            if (ddouble.IsInfinity(sum) && ddouble.IsFinite(value.hi) && ddouble.IsFinite(value.lo)) {
                return RoundOverflowToDouble(value.hi, value.lo, ddouble.IsNegative(sum));
            }

            return RoundToDouble(sum, error);
        }

        public static implicit operator qdouble(ddouble value) {
            return new qdouble(value, ddouble.Zero);
        }

        public static explicit operator ddouble(qdouble value) {
            ArgumentNullException.ThrowIfNull(value);

            return ddouble.IsZero(value.lo) ? value.hi : value.hi + value.lo;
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

        private static double RoundOverflowToDouble(ddouble a, ddouble b, bool negative) {
            if (negative) {
                (a, b) = (-a, -b);
            }
            if (a.Hi < b.Hi) {
                (a, b) = (b, a);
            }

            // Subtract MaxValue before summing to retain the low words at the overflow midpoint.
            (ddouble sum, ddouble error) = ddouble.TwoSum(a - double.MaxValue, b);
            ddouble offset = (sum - double.ScaleB(1d, 970)) + error;
            double magnitude = offset < 0d ? double.MaxValue : double.PositiveInfinity;

            return negative ? -magnitude : magnitude;
        }
    }
}
