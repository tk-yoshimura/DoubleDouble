using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace DoubleDoubleTest.QDouble {
    [TestClass]
    public class TruncateFunctionTests {
        [TestMethod]
        [DataRow(2.5d, 2d, 3d, 2d, 2d)]
        [DataRow(3.5d, 3d, 4d, 4d, 3d)]
        [DataRow(-2.5d, -3d, -2d, -2d, -2d)]
        [DataRow(-3.5d, -4d, -3d, -4d, -3d)]
        public void IntegerRoundingTest(double x, double floor, double ceiling, double round, double truncate) {
            Assert.AreEqual((qdouble)floor, qdouble.Floor(x));
            Assert.AreEqual((qdouble)ceiling, qdouble.Ceiling(x));
            Assert.AreEqual((qdouble)round, qdouble.Round(x));
            Assert.AreEqual((qdouble)truncate, qdouble.Truncate(x));
        }

        [TestMethod]
        public void IntegerRoundingUsesLowComponentTest() {
            ddouble hi = new(double.ScaleB(1d, 160), double.ScaleB(1d, 100));
            qdouble value = new(hi, 0.75d);
            qdouble upper = new(hi, 1d);

            Assert.AreEqual((qdouble)hi, qdouble.Floor(value));
            Assert.AreEqual(upper, qdouble.Ceiling(value));
            Assert.AreEqual(upper, qdouble.Round(value));
            Assert.AreEqual((qdouble)(-hi), qdouble.Truncate(-value));
            Assert.AreEqual(new qdouble(hi, 2d), qdouble.Round(new qdouble(hi, 1.5d)));
            Assert.AreEqual(new qdouble(hi, 2d), qdouble.Round(new qdouble(hi, 2.5d)));
        }

        [TestMethod]
        public void TruncateMantissaRoundsTheExpansionTest() {
            ddouble offset = new(double.ScaleB(1d, -120), double.ScaleB(1d, -180));

            Assert.AreEqual((qdouble)1.25d, qdouble.TruncateMantissa(new qdouble(1.375d, -offset), 2));
            Assert.AreEqual((qdouble)1.5d, qdouble.TruncateMantissa(1.375d, 2));
            Assert.AreEqual((qdouble)(-1.25d), qdouble.TruncateMantissa(new qdouble(-1.375d, offset), 2));
        }

        [TestMethod]
        public void TruncateMantissaPreservesSpecialValuesTest() {
            Assert.IsTrue(qdouble.IsPlusZero(qdouble.TruncateMantissa(qdouble.Zero, 2)));
            Assert.IsTrue(qdouble.IsMinusZero(qdouble.TruncateMantissa(qdouble.MinusZero, 2)));
            Assert.IsTrue(qdouble.IsNaN(qdouble.TruncateMantissa(qdouble.NaN, 2)));
            Assert.AreEqual(qdouble.PositiveInfinity, qdouble.TruncateMantissa(qdouble.PositiveInfinity, 2));
            Assert.AreEqual(qdouble.NegativeInfinity, qdouble.TruncateMantissa(qdouble.NegativeInfinity, 2));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => qdouble.TruncateMantissa(1d, 0));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => qdouble.TruncateMantissa(qdouble.Zero, -1));
        }

        [TestMethod]
        [DataRow(1022)]
        [DataRow(1023)]
        [DataRow(1024)]
        public void TruncateMantissaRoundsSparseWordsAtLargeBitCountsTest(int keep_bits) {
            double step = double.ScaleB(1d, -keep_bits), midpoint = 1.5d * step;
            qdouble below = new(1d, double.BitDecrement(midpoint));
            qdouble at = new(1d, midpoint), above = new(1d, double.BitIncrement(midpoint));
            qdouble lower = new(1d, step), upper = new(1d, 2d * step);

            Assert.AreEqual(lower, qdouble.TruncateMantissa(below, keep_bits));
            Assert.AreEqual(upper, qdouble.TruncateMantissa(at, keep_bits));
            Assert.AreEqual(upper, qdouble.TruncateMantissa(above, keep_bits));
            Assert.AreEqual(-upper, qdouble.TruncateMantissa(-at, keep_bits));
        }

        [TestMethod]
        public void TruncateMantissaHandlesPrecisionAtAndBeyondTheSubnormalGridTest() {
            qdouble value = new(1d, 3d * double.Epsilon);
            qdouble rounded = new(1d, 4d * double.Epsilon);

            Assert.AreEqual(rounded, qdouble.TruncateMantissa(value, 1073));
            Assert.AreEqual(value, qdouble.TruncateMantissa(value, 1074));
            Assert.AreEqual(-value, qdouble.TruncateMantissa(-value, 1075));
            Assert.AreEqual((qdouble)double.Epsilon, qdouble.TruncateMantissa(double.Epsilon, int.MaxValue));
        }
    }
}
