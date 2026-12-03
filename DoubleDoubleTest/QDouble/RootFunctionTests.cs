using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace DoubleDoubleTest.QDouble {
    [TestClass]
    public class RootFunctionTests {
        [TestMethod]
        public void SqrtTest() {
            AssertRelative(qdouble.Sqrt(2d), qdouble.Sqrt2);
            AssertRelative(qdouble.Sqrt(qdouble.Ldexp(1d, 1023)), qdouble.Ldexp(qdouble.Sqrt2, 511));
            Assert.AreEqual((qdouble)double.ScaleB(1d, -537), qdouble.Sqrt(double.Epsilon));

            Assert.IsTrue(ddouble.IsPlusZero(qdouble.Sqrt(0d).Hi));
            Assert.IsTrue(ddouble.IsMinusZero(qdouble.Sqrt(-0d).Hi));
            Assert.IsTrue(ddouble.IsPositiveInfinity(qdouble.Sqrt(double.PositiveInfinity).Hi));
            Assert.IsTrue(ddouble.IsNaN(qdouble.Sqrt(double.NegativeInfinity).Hi));
            Assert.IsTrue(ddouble.IsNaN(qdouble.Sqrt(-1d).Hi));
            Assert.IsTrue(ddouble.IsNaN(qdouble.Sqrt(double.NaN).Hi));
        }

        [TestMethod]
        public void CbrtTest() {
            qdouble expected = "1.259921049894873164767210607278228350570251464701507980081975112155299676513959";
            AssertRelative(qdouble.Cbrt(2d), expected);
            AssertRelative(qdouble.Cbrt(-2d), 0d - expected);
            Assert.AreEqual((qdouble)double.ScaleB(1d, 341), qdouble.Cbrt(qdouble.Ldexp(1d, 1023)));
            Assert.AreEqual((qdouble)double.ScaleB(1d, -358), qdouble.Cbrt(double.Epsilon));

            Assert.IsTrue(ddouble.IsPlusZero(qdouble.Cbrt(0d).Hi));
            Assert.IsTrue(ddouble.IsMinusZero(qdouble.Cbrt(-0d).Hi));
            Assert.IsTrue(ddouble.IsPositiveInfinity(qdouble.Cbrt(double.PositiveInfinity).Hi));
            Assert.IsTrue(ddouble.IsNegativeInfinity(qdouble.Cbrt(double.NegativeInfinity).Hi));
            Assert.IsTrue(ddouble.IsNaN(qdouble.Cbrt(double.NaN).Hi));
        }

        [TestMethod]
        public void RootNTest() {
            foreach (var (input, n, expected) in new[] {
                ("7.25", 5,
                    "1.486166957730399739024835288985045890019967439741698484361102490354511820907900"),
                ("7.25", -5,
                    "0.672871910385593731281713580022391888286546284189186160363401690569974464296270"),
                ("0.0235", 17,
                    "0.802011254079496967245052098409443830898504564181581463289381716796565345118007"),
                ("2", 256,
                    "1.002711275050202485430745588450362040473004423832759704621301274974685260438760"),
                ("2", 257,
                    "1.002700711108811021552945199612097649428387183771820110521811395175494302109765"),
                ("0.0235", 1009,
                    "0.996289601438014618228128809072067463139201232398289859036405119900330077227298"),
                ("2", 2147483647,
                    "1.000000000322771808595667268407085056469787921373784971094410884920072574352005"),
                ("2", -2147483648,
                    "0.999999999677228191658816707807941718273741041868880112443673806175630383600978"),
            }) {
                AssertRelative(qdouble.RootN(input, n), expected, $"{input}, {n}");
                if ((n & 1) != 0) {
                    AssertRelative(qdouble.RootN("-" + input, n), 0d - (qdouble)expected, $"-{input}, {n}");
                }
            }

            Assert.AreEqual((qdouble)(-2d), qdouble.RootN(-32d, 5));
            Assert.AreEqual((qdouble)0.5d, qdouble.RootN(256d, -8));
            Assert.AreEqual((qdouble)double.ScaleB(1d, 200), qdouble.RootN(qdouble.Ldexp(1d, 1000), 5));
            Assert.AreEqual((qdouble)double.ScaleB(1d, -214), qdouble.RootN(double.ScaleB(1d, -1070), 5));
        }

        [TestMethod]
        public void RootNSpecialValuesTest() {
            Assert.IsTrue(ddouble.IsNaN(qdouble.RootN(1d, 0).Hi));
            Assert.IsTrue(ddouble.IsNaN(qdouble.RootN(-1d, 258).Hi));
            Assert.IsTrue(ddouble.IsNaN(qdouble.RootN(-1d, int.MinValue).Hi));
            Assert.IsTrue(ddouble.IsNaN(qdouble.RootN(double.NaN, -5).Hi));
            Assert.IsTrue(ddouble.IsNaN(qdouble.RootN(double.NegativeInfinity, -6).Hi));
            Assert.IsTrue(ddouble.IsPlusZero(qdouble.RootN(0d, 5).Hi));
            Assert.IsTrue(ddouble.IsMinusZero(qdouble.RootN(-0d, 4).Hi));
            Assert.IsTrue(ddouble.IsPositiveInfinity(qdouble.RootN(0d, -5).Hi));
            Assert.IsTrue(ddouble.IsNegativeInfinity(qdouble.RootN(-0d, -5).Hi));
            Assert.IsTrue(ddouble.IsPositiveInfinity(qdouble.RootN(double.PositiveInfinity, 7).Hi));
            Assert.IsTrue(ddouble.IsNegativeInfinity(qdouble.RootN(double.NegativeInfinity, 7).Hi));
            Assert.IsTrue(ddouble.IsPlusZero(qdouble.RootN(double.PositiveInfinity, -7).Hi));
            Assert.IsTrue(ddouble.IsMinusZero(qdouble.RootN(double.NegativeInfinity, -7).Hi));
        }

        [TestMethod]
        public void RootNearOneTest() {
            double offset = double.ScaleB(1d, -160);
            qdouble x = new qdouble(1d, offset);

            Assert.IsTrue(qdouble.Abs((qdouble.Sqrt(x) - 1d) / (offset * 0.5d) - 1d) < 1e-45);
            Assert.IsTrue(qdouble.Abs((qdouble.Cbrt(x) - 1d) / ((qdouble)offset / 3d) - 1d) < 1e-45);
            Assert.IsTrue(qdouble.Abs((qdouble.RootN(x, 5) - 1d) / ((qdouble)offset / 5d) - 1d) < 1e-45);
        }

        private static void AssertRelative(qdouble actual, qdouble expected, string message = "") {
            Assert.IsTrue(qdouble.Abs(actual - expected) < qdouble.Abs(expected) * 2e-62,
                $"{message} expected {expected:e63}, actual {actual:e63}");
        }
    }
}
