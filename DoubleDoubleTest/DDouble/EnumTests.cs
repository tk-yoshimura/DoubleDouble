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
        public void CompensatedAggregatesRetainLowComponentAfterCancellationTest() {
            double correction = double.ScaleB(1d, -54), residual = double.ScaleB(1d, -110);
            ddouble[] values = [1d + (ddouble)correction, 1d + (ddouble)residual, -2d, -correction];

            //TODO CHECK [0051] Combining the last two terms into -2 - 2^-54 makes Sum and Average return zero.
            // The exact sum remains 2^-110 and the mean becomes 2^-110 / 3.
            Assert.AreEqual((ddouble)residual, values.Sum());
            Assert.AreEqual((ddouble)(residual / 4d), values.Average());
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

            //TODO CHECK [0052] Appending zero to above makes Sum and Average return infinity with sign -sign.
            // The exact sum remains expected_sum and the exact mean becomes expected_sum / 3.
            Assert.AreEqual((ddouble)expected_sum, above.Sum());
            Assert.AreEqual((ddouble)(expected_sum / 2d), above.Average());
        }

        [TestMethod]
        public void NaNPropagatesThroughSumAndAverageTest() {
            ddouble[] values = [1d, ddouble.NaN, 2d];

            PrecisionAssert.IsNaN(values.Sum());
            PrecisionAssert.IsNaN(values.Average());
        }
    }
}
