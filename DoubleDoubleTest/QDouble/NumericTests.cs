using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace DoubleDoubleTest.QDouble {
    [TestClass]
    public class NumericTests {
        [TestMethod]
        public void ConstructorNormalizationTest() {
            qdouble overlap = new qdouble(1d, 1d);
            Assert.AreEqual((ddouble)2d, overlap.Hi);
            Assert.AreEqual(ddouble.Zero, overlap.Lo);

            double t = double.ScaleB(1d, -54);
            double midpoint = double.ScaleB(1d, -107);
            ddouble head = new ddouble(1d, t);
            qdouble lower = new qdouble(head, midpoint);
            qdouble upper = new qdouble(new ddouble(1d, double.BitIncrement(t)), -midpoint);
            Assert.AreEqual(head, lower.Hi);
            Assert.AreEqual((ddouble)midpoint, lower.Lo);
            Assert.AreEqual(lower.Hi, upper.Hi);
            Assert.AreEqual(lower.Lo, upper.Lo);

            qdouble infinity = new qdouble(double.PositiveInfinity, double.NegativeInfinity);
            Assert.IsTrue(ddouble.IsPositiveInfinity(infinity.Hi));
            Assert.AreEqual(ddouble.Zero, infinity.Lo);
            qdouble negative_zero = new qdouble(-0d, 0d);
            Assert.IsTrue(ddouble.IsMinusZero(negative_zero.Hi));
            Assert.AreEqual(ddouble.Zero, negative_zero.Lo);
        }

        [TestMethod]
        public void BinaryTupleValidationTest() {
            const ulong leading_bit = 1UL << 63;
            qdouble zero = (0, 0, 0UL, 0UL, 0UL, 0UL);

            Assert.IsTrue(qdouble.IsPlusZero(zero));
            Assert.ThrowsExactly<ArgumentException>(() => {
                qdouble _ = (0, 1, 0UL, 0UL, 0UL, 0UL);
            });
            Assert.ThrowsExactly<ArgumentException>(() => {
                qdouble _ = (0, 0, 0UL, 0UL, 0UL, 1UL);
            });
            Assert.ThrowsExactly<ArgumentException>(() => {
                qdouble _ = (1, 0, leading_bit - 1, 0UL, 0UL, 0UL);
            });
        }

        [TestMethod]
        public void BinaryTupleExponentLimitsTest() {
            const ulong leading_bit = 1UL << 63;
            qdouble positive_overflow = (1, 1024, leading_bit, 0UL, 0UL, 0UL);
            qdouble negative_overflow = (-1, 1024, leading_bit, 0UL, 0UL, 0UL);
            qdouble positive_underflow = (1, -1076, leading_bit, 0UL, 0UL, 0UL);
            qdouble negative_underflow = (-1, -1076, leading_bit, 0UL, 0UL, 0UL);
            qdouble smallest_subnormal = (1, -1074, leading_bit, 0UL, 0UL, 0UL);

            Assert.IsTrue(qdouble.IsPositiveInfinity(positive_overflow));
            Assert.IsTrue(qdouble.IsNegativeInfinity(negative_overflow));
            Assert.IsTrue(qdouble.IsPlusZero(positive_underflow));
            Assert.IsTrue(qdouble.IsMinusZero(negative_underflow));
            Assert.AreEqual((qdouble)double.Epsilon, smallest_subnormal);
        }

        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void CastRoundsBinary64MidpointAndSparseResidualTest(bool odd_lower) {
            double lower = odd_lower ? double.BitIncrement(1d) : 1d;
            double upper = double.BitIncrement(lower), even = odd_lower ? upper : lower;
            ddouble midpoint = new(lower, double.ScaleB(1d, -53));
            qdouble tie = midpoint;
            Assert.AreEqual(ddouble.Zero, tie.Lo);

            foreach (double sign in new[] { 1d, -1d }) {
                Assert.AreEqual(sign * even, (double)(sign > 0d ? tie : -tie));
                Assert.AreEqual(sign * lower, (double)new qdouble(sign * midpoint, -sign * double.Epsilon));
                Assert.AreEqual(sign * upper, (double)new qdouble(sign * midpoint, sign * double.Epsilon));
            }
        }

        [TestMethod]
        public void CastNearBinary64OverflowTest() {
            double half_gap = double.ScaleB(1d, 970);
            ddouble correction = new ddouble(double.BitDecrement(half_gap), double.Epsilon);
            qdouble positive = new qdouble(double.MaxValue, correction);
            qdouble negative = new qdouble(-correction, -double.MaxValue);

            Assert.IsTrue(positive > double.MaxValue);
            Assert.IsTrue(negative < -double.MaxValue);
            Assert.AreEqual(double.MaxValue, (double)positive);
            Assert.AreEqual(-double.MaxValue, (double)negative);
            Assert.AreEqual(new ddouble(double.MaxValue, double.BitDecrement(half_gap)), (ddouble)positive);

            qdouble negative_midpoint = new qdouble(new ddouble(-half_gap, double.Epsilon), -double.MaxValue);
            Assert.AreEqual(qdouble.MinValue, negative_midpoint);
            Assert.AreEqual(-double.MaxValue, (double)negative_midpoint);
        }

        [TestMethod]
        public void ILogBScaleBTest() {
            double middle = double.ScaleB(1d, -51);
            double tail = double.ScaleB(1d, -110);
            qdouble value = new qdouble(new ddouble(8d, middle), tail);
            Assert.AreEqual(3, qdouble.ILogB(value));
            Assert.AreEqual(3, qdouble.ILogB(new qdouble(0d, -8d)));
            Assert.AreEqual(int.MinValue, qdouble.ILogB(-0d));
            Assert.AreEqual(int.MaxValue, qdouble.ILogB(double.NaN));
            Assert.AreEqual(int.MaxValue, qdouble.ILogB(double.PositiveInfinity));

            qdouble scaled = qdouble.Ldexp(value, -3);
            Assert.AreEqual(new ddouble(1d, middle / 8d), scaled.Hi);
            Assert.AreEqual((ddouble)double.ScaleB(tail, -3), scaled.Lo);
            Assert.AreEqual(value, qdouble.ScaleB(scaled, 3L));
            Assert.AreEqual(scaled, qdouble.ScaleB(value, -3));
            Assert.AreEqual(value, qdouble.Ldexp(scaled, 3L));

            qdouble cancelled = new qdouble(double.MaxValue, -double.MaxValue);
            Assert.AreEqual(0d, (double)qdouble.Ldexp(cancelled, 1));
            Assert.IsTrue(double.IsPositiveInfinity((double)qdouble.ScaleB(value, long.MaxValue)));
            Assert.AreEqual(0d, (double)qdouble.ScaleB(value, long.MinValue));
        }

        [TestMethod]
        public void FrexpTest() {
            double middle = double.ScaleB(1d, -51);
            double tail = double.ScaleB(1d, -110);
            qdouble value = new qdouble(new ddouble(8d, middle), tail);
            (int exp, qdouble fraction) = qdouble.Frexp(value);
            Assert.AreEqual(3, exp);
            Assert.AreEqual(new ddouble(1d, middle / 8d), fraction.Hi);
            Assert.AreEqual((ddouble)(tail / 8d), fraction.Lo);
            Assert.AreEqual(value, qdouble.Ldexp(fraction, exp));

            qdouble below_power = new qdouble(8d, -tail), above_negative_power = new qdouble(-8d, tail);
            (exp, fraction) = qdouble.Frexp(below_power);
            Assert.AreEqual(2, exp);
            Assert.IsTrue(fraction >= 1d && fraction < 2d);
            Assert.AreEqual(below_power, qdouble.Ldexp(fraction, exp));
            (exp, fraction) = qdouble.Frexp(above_negative_power);
            Assert.AreEqual(2, exp);
            Assert.IsTrue(fraction > -2d && fraction <= -1d);
            Assert.AreEqual(above_negative_power, qdouble.Ldexp(fraction, exp));

            (exp, fraction) = qdouble.Frexp(-0d);
            Assert.AreEqual(0, exp);
            Assert.IsTrue(double.IsNegative((double)fraction));
            (exp, fraction) = qdouble.Frexp(double.NegativeInfinity);
            Assert.AreEqual(0, exp);
            Assert.IsTrue(double.IsNaN((double)fraction));
        }

        [TestMethod]
        public void AdjustScaleTest() {
            qdouble a = new qdouble(2d, double.ScaleB(1d, -110));
            qdouble b = -8d, c = 16d, d = 32d;
            qdouble scaled_a = new qdouble(0.25d, double.ScaleB(1d, -113));

            Assert.AreEqual((-3, scaled_a), qdouble.AdjustScale(-2, a));
            Assert.AreEqual((-3, (scaled_a, (qdouble)(-1d))), qdouble.AdjustScale(0, (a, b)));
            Assert.AreEqual((-3, (scaled_a, (qdouble)(-1d), (qdouble)2d)), qdouble.AdjustScale(1, (a, b, c)));
            Assert.AreEqual((-3, (scaled_a, (qdouble)(-1d), (qdouble)2d, (qdouble)4d)), qdouble.AdjustScale(2, (a, b, c, d)));

            qdouble zero = 0d, minus_zero = -0d, infinity = double.PositiveInfinity;
            var zeros = qdouble.AdjustScale(1, (zero, minus_zero));
            Assert.AreEqual(0, zeros.exp);
            Assert.IsFalse(double.IsNegative((double)zeros.scaled.a));
            Assert.IsTrue(double.IsNegative((double)zeros.scaled.b));

            var invalid = qdouble.AdjustScale(1, (a, infinity));
            Assert.AreEqual(0, invalid.exp);
            Assert.IsTrue(double.IsNaN((double)invalid.scaled.a));
            Assert.IsTrue(double.IsNaN((double)invalid.scaled.b));
        }

        [TestMethod]
        public void AdjustScaleClampsUnrepresentableShiftTest() {
            (int upper_shift, qdouble upper) = qdouble.AdjustScale(int.MaxValue, 0.5d);
            var (lower_shift, lower) = qdouble.AdjustScale(int.MinValue, ((qdouble)2d, (qdouble)(-2d)));

            Assert.AreEqual(int.MaxValue, upper_shift);
            Assert.IsTrue(qdouble.IsPositiveInfinity(upper));
            Assert.AreEqual(int.MinValue, lower_shift);
            Assert.IsTrue(qdouble.IsPlusZero(lower.a));
            Assert.IsTrue(qdouble.IsMinusZero(lower.b));
        }

        [TestMethod]
        [DataRow(1d, 0d)]
        [DataRow(3d, 2d)]
        [DataRow(5d, 2d)]
        public void ILogBScaleBSubnormalMidpointTest(double value, double expectedUnits) {
            double expected = expectedUnits * double.Epsilon;
            qdouble positive = qdouble.ScaleB(value, -1075), negative = qdouble.ScaleB(-value, -1075);

            Assert.AreEqual((qdouble)expected, positive);
            Assert.AreEqual((qdouble)(-expected), negative);
            Assert.IsTrue(qdouble.IsPositive(positive));
            Assert.IsTrue(qdouble.IsNegative(negative));
        }

        [TestMethod]
        public void AbsCopySignTest() {
            ddouble hi = new ddouble(1d, double.ScaleB(1d, -54));
            ddouble lo = double.ScaleB(1d, -110);
            qdouble value = new qdouble(-hi, -lo);
            qdouble magnitude = qdouble.Abs(value);
            Assert.AreEqual(hi, magnitude.Hi);
            Assert.AreEqual(lo, magnitude.Lo);
            Assert.AreEqual(value, qdouble.CopySign(magnitude, -0d));
            Assert.AreEqual(magnitude, qdouble.CopySign(value, 0d));

            Assert.AreEqual(1d, (double)qdouble.Abs(new qdouble(1d, -2d)));
            Assert.AreEqual(-2d, (double)qdouble.CopySign(2d, new qdouble(1d, -2d)));
            qdouble abs_zero = qdouble.Abs(-0d), signed_zero = qdouble.CopySign(0d, -0d);
            Assert.IsFalse(double.IsNegative((double)abs_zero));
            Assert.IsTrue(double.IsNegative((double)signed_zero));
            Assert.IsTrue(ddouble.IsPlusZero(abs_zero.Lo));
            Assert.IsTrue(ddouble.IsPlusZero(signed_zero.Lo));
        }

        [TestMethod]
        public void ComparisonTest() {
            ddouble head = new ddouble(1d, double.ScaleB(1d, -54));
            ddouble tail = double.ScaleB(1d, -110);
            qdouble lower = new qdouble(head, -tail), higher = new qdouble(head, tail);
            Assert.IsTrue(lower < higher && lower <= higher);
            Assert.IsTrue(higher > lower && higher >= lower);
            Assert.IsTrue(lower != higher && !(lower == higher));
            Assert.IsTrue(lower < head && head > lower);
            Assert.IsTrue(head < higher && higher > head);
            Assert.IsTrue(higher > 1d && 1d < higher);

            qdouble overlapping = new qdouble(3d, -1d), two = 2d;
            Assert.IsTrue(overlapping == two && overlapping <= two && two >= overlapping);
            Assert.AreEqual(0, overlapping.CompareTo(two));
            Assert.AreEqual(two, overlapping);
            Assert.AreEqual(two.GetHashCode(), overlapping.GetHashCode());

            long integer = (1L << 53) + 1;
            qdouble exact = (ddouble)integer;
            Assert.IsTrue(exact == integer && integer == exact);
            Assert.IsTrue(exact > (double)integer);

            double t = double.ScaleB(1d, -54), midpoint = double.ScaleB(1d, -107);
            qdouble a = new qdouble(new ddouble(1d, -t), -midpoint);
            qdouble b = new qdouble(new ddouble(1d, double.BitDecrement(t)), -2d * t);
            Assert.IsTrue(a == b && a <= b && a >= b);
            Assert.AreEqual(0, a.CompareTo(b));

            double half_gap = double.ScaleB(1d, 970);
            qdouble below_overflow = new qdouble(double.MaxValue, new ddouble(half_gap, -double.Epsilon));
            qdouble smaller = new qdouble(new ddouble(double.MaxValue, half_gap / 2d), -double.Epsilon);
            qdouble overflow = new qdouble(double.MaxValue, half_gap);
            Assert.IsTrue(smaller < below_overflow);
            Assert.IsTrue(below_overflow > double.MaxValue && below_overflow < overflow);
            Assert.IsTrue(ddouble.IsPositiveInfinity(overflow.Hi));
            Assert.AreEqual(ddouble.Zero, overflow.Lo);
        }

        [TestMethod]
        public void ComparisonWithNullTest() {
            qdouble missing = null;
            Assert.IsFalse(qdouble.One == missing);
            Assert.IsFalse(missing == 1d);
            Assert.IsFalse(missing < 1d);
            Assert.IsFalse(qdouble.One.Equals(missing));
            Assert.IsGreaterThan(0, qdouble.One.CompareTo(missing));
        }

        [TestMethod]
        public void ObjectComparisonTest() {
            IComparable comparable = qdouble.One;

            Assert.IsGreaterThan(0, comparable.CompareTo(null));
            Assert.AreEqual(0, comparable.CompareTo(qdouble.One));
            Assert.ThrowsExactly<ArgumentException>(() => comparable.CompareTo(1d));
            Assert.IsTrue(qdouble.One.Equals((object)(qdouble)1d));
            Assert.IsFalse(qdouble.One.Equals((object)1d));
        }

        [TestMethod]
        public void NaNComparisonTest() {
            qdouble nan = qdouble.NaN, other_nan = -double.NaN;

            Assert.IsLessThan(0, nan.CompareTo(qdouble.One));
            Assert.IsGreaterThan(0, qdouble.One.CompareTo(nan));
            Assert.AreEqual(0, nan.CompareTo(other_nan));
            Assert.IsFalse(nan.Equals(qdouble.One));
            Assert.IsFalse(qdouble.One.Equals(nan));
        }

        [TestMethod]
        public void MinMaxTest() {
            qdouble lower = new qdouble(1d, -double.ScaleB(1d, -110));
            qdouble middle = 1d, upper = new qdouble(1d, double.ScaleB(1d, -110)), uppermost = 2d;
            Assert.AreSame(lower, qdouble.Min(middle, lower));
            Assert.AreSame(lower, qdouble.Min(middle, upper, lower));
            Assert.AreSame(lower, qdouble.Min(middle, upper, uppermost, lower));
            Assert.AreSame(upper, qdouble.Max(middle, upper));
            Assert.AreSame(upper, qdouble.Max(lower, upper, middle));
            Assert.AreSame(uppermost, qdouble.Max(upper, lower, uppermost, middle));

            qdouble nan = double.NaN, other_nan = double.NaN;
            Assert.IsFalse(nan < upper || nan <= upper || nan > upper || nan >= upper || nan == other_nan);
            Assert.IsTrue(nan != other_nan && nan.Equals(other_nan));
            Assert.AreSame(nan, qdouble.Min(nan, upper));
            Assert.AreSame(nan, qdouble.Max(upper, nan));

            qdouble nil = null;
            Assert.IsTrue(nil == null && nil != upper);
            Assert.IsFalse(nil < upper || nil <= upper || nil > upper || nil >= upper);
        }
    }
}
