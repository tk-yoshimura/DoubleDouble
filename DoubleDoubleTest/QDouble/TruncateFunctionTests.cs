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
    }
}
