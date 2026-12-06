using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PrecisionTestTools;
using System.Collections.Generic;
using System.Linq;

namespace DoubleDoubleTest.DDouble {
    [TestClass]
    public partial class EnumTests {
        [TestMethod]
        public void EnumStatsTest() {
            ddouble[] xs = new ddouble[] { 3, 1, 6, 2, 4 };
            ddouble[] xs_withnan = new ddouble[] { 3, 1, 6, 2, 4, double.NaN };
            ddouble[] xs_none = Enumerable.Empty<ddouble>().ToArray();

            Assert.AreEqual(16, xs.Sum());
            Assert.AreEqual(16 / 5.0, (double)xs.Average(), 1e-10);
            Assert.AreEqual(1, xs.Min());
            Assert.AreEqual(6, xs.Max());

            PrecisionAssert.IsNaN(xs_withnan.Min());
            PrecisionAssert.IsNaN(xs_withnan.Max());

            PrecisionAssert.IsNaN(xs_none.Min());
            PrecisionAssert.IsNaN(xs_none.Max());
            Assert.AreEqual(ddouble.Zero, xs_none.Sum());
            PrecisionAssert.IsNaN(xs_none.Average());

            Assert.AreEqual(1, xs.MinIndex());
            Assert.AreEqual(2, xs.MaxIndex());

            Assert.AreEqual(-1, xs_withnan.MinIndex());
            Assert.AreEqual(-1, xs_withnan.MaxIndex());

            Assert.AreEqual(-1, xs_none.MinIndex());
            Assert.AreEqual(-1, xs_none.MaxIndex());
        }

        [TestMethod]
        public void AverageEnumeratesOnceTest() {
            const int n = 10000;
            ddouble[] values = Enumerable.Repeat(ddouble.Rcp(n), n).ToArray();
            int enumerations = 0;

            Assert.AreEqual(values.Sum() / n, Source().Average());
            Assert.AreEqual(1, enumerations);

            IEnumerable<ddouble> Source() {
                enumerations++;
                foreach (ddouble value in values) {
                    yield return value;
                }
            }
        }

        [TestMethod]
        public void KahanSumTest() {
            const int n = 10000;
            ddouble v = ddouble.Rcp(n);

            ddouble[] xs = Enumerable.Repeat(v, n).ToArray();

            ddouble sum_raw = 0;
            foreach (ddouble x in xs) {
                sum_raw += x;
            }
            ddouble err_raw = ddouble.Abs(1 - sum_raw);

            ddouble sum_kahan = xs.Sum(), err_kahan = ddouble.Abs(1 - sum_kahan);

            Assert.IsTrue(err_kahan < err_raw);
        }

        [TestMethod]
        public void KahanSumCancellationTest() {
            double half_ulp = double.ScaleB(1d, -53);
            ddouble[] xs = new ddouble[] { 2d, -ddouble.One - half_ulp, half_ulp - 1d };

            Assert.AreEqual(ddouble.Zero, xs.Sum());
        }

        [TestMethod]
        public void CompensatedAggregatesWithSeparatedTermsTest() {
            double correction = double.ScaleB(1d, -120), residual = double.ScaleB(1d, -240);
            ddouble[] values = [1d, correction, residual, -correction, -1d];

            Assert.AreEqual((ddouble)residual, values.Sum());
            Assert.AreEqual((ddouble)residual / 5, values.Average());
        }

        [TestMethod]
        [DataRow(1d)]
        [DataRow(-1d)]
        public void CompensatedAggregatesRetainLowComponentAfterCancellationTest(double sign) {
            double correction = sign * double.ScaleB(1d, -54), residual = sign * double.ScaleB(1d, -110);
            ddouble[] split = [new ddouble(sign, correction), new ddouble(sign, residual), -2d * sign, -correction];

            Assert.AreEqual((ddouble)residual, split.Sum());
            Assert.AreEqual((ddouble)(residual / 4d), split.Average());

            ddouble[] combined = [split[0], split[1], new ddouble(-2d * sign, -correction)];
            Assert.AreEqual((ddouble)residual, combined.Sum());
            Assert.AreEqual((ddouble)residual / 3d, combined.Average());
        }

        [TestMethod]
        [DataRow(double.PositiveInfinity)]
        [DataRow(double.NegativeInfinity)]
        public void SumAndAverageWithInfinityTest(double infinity) {
            ddouble[][] sequences = [[infinity], [infinity, 1d], [1d, infinity], [infinity, infinity]];
            foreach (ddouble[] values in sequences) {
                Assert.AreEqual((ddouble)infinity, values.Sum());
                Assert.AreEqual((ddouble)infinity, values.Average());
            }

            ddouble[] opposing = [infinity, 1d, -infinity];
            PrecisionAssert.IsNaN(opposing.Sum());
            PrecisionAssert.IsNaN(opposing.Average());
        }

        [TestMethod]
        [DataRow(1d)]
        [DataRow(-1d)]
        public void SumAtFiniteOverflowBoundaryTest(double sign) {
            double head = sign * double.MaxValue;
            double midpoint = double.ScaleB(1d, 970), below = double.BitDecrement(midpoint);

            // The overflow midpoint is half the distance from double.MaxValue to 2^1024.
            ddouble[] finite = [head, sign * below];
            Assert.AreEqual(new ddouble(head, sign * below), finite.Sum());

            ddouble infinity = sign > 0d ? ddouble.PositiveInfinity : ddouble.NegativeInfinity;
            foreach (double term in new[] { midpoint, double.BitIncrement(midpoint) }) {
                ddouble[] overflow = [head, sign * term, -sign];
                Assert.AreEqual(infinity, overflow.Sum());
            }
        }

        [TestMethod]
        [DataRow(1d)]
        [DataRow(-1d)]
        public void SumAtLowComponentOverflowBoundaryTest(double sign) {
            double head = sign * double.MaxValue;
            double midpoint = double.ScaleB(1d, 970), half = midpoint / 2d;
            double below = double.BitDecrement(midpoint), step = midpoint - below;
            ddouble high = new ddouble(head, sign * half);

            // Adding the high components stays finite. The low component decides the result.
            ddouble[] finite = [high, sign * (half - step)];
            Assert.AreEqual(new ddouble(head, sign * below), finite.Sum());

            foreach (double tail in new[] { half, half + step }) {
                ddouble[] overflow = [high, sign * tail];
                Assert.AreEqual((ddouble)(sign * double.PositiveInfinity), overflow.Sum());
            }
        }

        [TestMethod]
        [DataRow(1d)]
        [DataRow(-1d)]
        public void CompensatedAggregatesAtDifferenceOverflowBoundaryTest(double sign) {
            double pivot = double.ScaleB(1d, 1023), offset = double.ScaleB(1d, 969);
            double head = double.MaxValue - pivot;
            ddouble first = new ddouble(-sign * pivot, sign * offset);

            // The exact sum is sign * (head + offset + low). At low = 0 its high word rounds down in magnitude.
            foreach (double low in new[] { -offset / 2d, 0d }) {
                ddouble[] values = [first, new ddouble(sign * double.MaxValue, sign * low), 0d];
                ddouble expected = new ddouble(sign * head, sign * (offset + low));

                Assert.AreEqual(expected, values.Sum());
                Assert.AreEqual(expected / 3d, values.Average());
            }

            ddouble[] above = [first, new ddouble(sign * double.MaxValue, sign * offset)];
            double expected_sum = sign * double.BitDecrement(pivot);

            Assert.AreEqual((ddouble)expected_sum, above.Sum());
            Assert.AreEqual((ddouble)(expected_sum / 2d), above.Average());

            ddouble[] with_zero = [.. above, 0d];
            Assert.AreEqual((ddouble)expected_sum, with_zero.Sum());
            Assert.AreEqual((ddouble)expected_sum / 3d, with_zero.Average());
        }

        [TestMethod]
        [DataRow(1d)]
        [DataRow(-1d)]
        public void CompensatedAggregatesWhenApplyingCarryWouldOverflowTest(double sign) {
            double pivot = double.ScaleB(1d, 1023), midpoint = double.ScaleB(1d, 970);
            double below = double.BitDecrement(midpoint), residual = midpoint - below;
            ddouble[] values = [
                new ddouble(-sign * (1.5d * pivot), sign * midpoint),
                sign * residual,
                new ddouble(sign * double.MaxValue, sign * below),
            ];

            // The second term rounds out of the first term's low component and becomes the carry.
            // Adding it to the last term reaches the overflow midpoint. All three sum to sign * pivot / 2.
            Assert.AreEqual((ddouble)(sign * (pivot / 2d)), values.Sum());
            Assert.AreEqual((ddouble)(sign * (pivot / 2d)) / 3d, values.Average());
        }

        [TestMethod]
        public void NaNPropagatesThroughSumAndAverageTest() {
            ddouble[] values = [1d, ddouble.NaN, 2d];

            PrecisionAssert.IsNaN(values.Sum());
            PrecisionAssert.IsNaN(values.Average());
        }
    }
}
