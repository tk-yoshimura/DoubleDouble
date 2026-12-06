using System.Diagnostics;
using System.Numerics;

namespace DoubleDouble {
    /// <summary>Represents a quad-double value as the sum of two double-double components.</summary>
    [DebuggerDisplay("{ToString(),nq}")]
    public sealed partial class qdouble {
        // Every finite double component is an integer multiple of 2^-1074.
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private const int binary_unit_exponent = 1074;

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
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

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public ddouble Hi => hi;

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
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

        public static implicit operator qdouble((int sign, int exponent, UInt64 b0, UInt64 b1, UInt64 b2, UInt64 b3) bits) {
            if (bits.sign == 0) {
                if (bits.exponent != 0 || (bits.b0 | bits.b1 | bits.b2 | bits.b3) != 0uL) {
                    throw new ArgumentException("Invalid zero set.");
                }

                return 0d;
            }

            const int word_bits = IntegerSplitter.UInt64Bits;
            if (bits.b0 < (1uL << (word_bits - 1))) {
                throw new ArgumentException("Illegal mantissa.");
            }

            bool negative = bits.sign < 0;
            if (bits.exponent > 1023) {
                return negative ? double.NegativeInfinity : double.PositiveInfinity;
            }
            if (bits.exponent < -binary_unit_exponent - 1) {
                return negative ? -0d : 0d;
            }

            BigInteger mantissa = ((BigInteger)bits.b0 << (3 * word_bits)) | ((BigInteger)bits.b1 << (2 * word_bits))
                                | ((BigInteger)bits.b2 << word_bits) | bits.b3;

            return FromRational(mantissa, BigInteger.One, negative, bits.exponent - (4 * word_bits - 1));
        }

        private BigInteger BinaryUnits() {
            return (BinaryRounding.Units(hi.Hi) + BinaryRounding.Units(hi.Lo)) +
                   (BinaryRounding.Units(lo.Hi) + BinaryRounding.Units(lo.Lo));
        }

        private static qdouble FromRational(BigInteger numerator, BigInteger denominator, bool negative, int exponent = 0) {
            int scale = exponent + binary_unit_exponent;
            if (scale >= 0) {
                numerator <<= scale;
            }
            else {
                denominator <<= -scale;
            }

            double high = TakeComponent();
            if (!double.IsFinite(high) || high == 0d) {
                return negative ? -high : high;
            }

            double high_error = TakeComponent();
            double low = TakeComponent(), low_error = TakeComponent();
            ddouble upper = new ddouble(high, high_error), lower = new ddouble(low, low_error);
            if (ddouble.IsInfinity(upper) && !ddouble.IsZero(lower)) {
                // The lower pair can keep the sum below the overflow midpoint.
                upper = new ddouble((high, high_error));
            }

            return negative ? new qdouble(-upper, -lower) : new qdouble(upper, lower);

            double TakeComponent() {
                BigInteger magnitude = BigInteger.Abs(numerator);
                int exponent_estimate = (int)(magnitude.GetBitLength() - denominator.GetBitLength());
                int shift = int.Max(0, exponent_estimate - FloatSplitter.MantissaBits);
                // The bit-length difference can overestimate the quotient exponent by one.
                if (shift > 0 && magnitude < (denominator << exponent_estimate)) {
                    shift--;
                }

                BigInteger divisor = denominator << shift;
                BigInteger significand = RoundMagnitude(magnitude, divisor);
                if (numerator.Sign < 0) {
                    significand = -significand;
                }

                numerator -= significand * divisor;
                return double.ScaleB((double)significand, shift - binary_unit_exponent);
            }
        }
    }
}
