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
