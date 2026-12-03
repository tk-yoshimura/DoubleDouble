using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace DoubleDoubleTest.QDouble {
    [TestClass]
    public class PowFunctionTests {
        [TestMethod]
        public void Pow2PrecisionTest() {
            foreach (var (input, expected) in new[] {
                ("0.375000476837158203125",
                    "1.29683998328032670950312041053458077744776677735362571704508518637600640612764e0"),
                ("0.9999997615814208984375",
                    "1.99999966948169551587771761894629656010033976273259540547006510014119675426263e0"),
                ("-3.375",
                    "9.63881765879963014757682413806709275816758288557545256742412399211799749841114e-2"),
                ("1023.9999",
                    "1.79756853258795737544668442208193560535169791321627909252133323957127506426238e308"),
            }) {
                AssertRelative(qdouble.Pow2(input), expected);
            }
        }

        [TestMethod]
        public void Pow10PrecisionTest() {
            foreach (var (input, expected) in new[] {
                ("0.125",
                    "1.33352143216332402567593171529533109241566796476437099332954998716275894318019e0"),
                ("-17.125",
                    "7.49894209332455827302184275615136438441867918164971014620419005429827525167160e-18"),
                ("308.25",
                    "1.77827941003892280122542119519268484473579052640225535801183072277630188153949e308"),
                ("-250.5",
                    "3.16227766016837933199889354443271853371955513932521682685750485279259443863923e-251"),
            }) {
                AssertRelative(qdouble.Pow10(input), expected);
            }
        }

        [TestMethod]
        public void ExpPrecisionTest() {
            foreach (var (input, expected) in new[] {
                ("0.625",
                    "1.86824595743222240650183562018810445311497228372255408621476637598482591265212e0"),
                ("-64.75",
                    "7.57586621616956908271705680447395867090738369344477330834774737856723890410488e-29"),
                ("709.75",
                    "1.73983687326416055769825271167383039386476848748305484259749248372578548271591e308"),
                ("-702.5",
                    "8.09331535526608019666102527126618827050188083683538101751573627257933072851070e-306"),
            }) {
                AssertRelative(qdouble.Exp(input), expected);
            }
        }

        [TestMethod]
        public void IntegerPowersTest() {
            Assert.AreEqual((qdouble)1d, qdouble.Pow2(0d));
            Assert.AreEqual((qdouble)double.ScaleB(1d, 1023), qdouble.Pow2(1023d));
            Assert.AreEqual((qdouble)double.Epsilon, qdouble.Pow2(-1074d));
            Assert.AreEqual((qdouble)10d, qdouble.Pow10(1d));
            Assert.AreEqual(qdouble.Parse("1e64"), qdouble.Pow10(64d));
            Assert.AreEqual(qdouble.E, qdouble.Exp(1d));
            AssertRelative(qdouble.Exp(-1d), qdouble.RcpE);
        }

        [TestMethod]
        public void PowNearZeroTest() {
            double tiny = double.ScaleB(1d, -220);
            // The leading 1 occupies one component before the offset is recovered.
            const double offset_tolerance = 2e-46;
            foreach (double x in new[] { -tiny, tiny }) {
                AssertRelative(qdouble.Pow2(x) - 1d, x * qdouble.Ln2, offset_tolerance);
                AssertRelative(qdouble.Pow10(x) - 1d, x * (qdouble.Ln2 * qdouble.Lb10), offset_tolerance);
                AssertRelative(qdouble.Exp(x) - 1d, x, offset_tolerance);
            }
        }

        [TestMethod]
        public void PowRangeTest() {
            Assert.AreEqual((qdouble)0d, qdouble.Pow2(-1075d));
            Assert.AreEqual((qdouble)double.Epsilon, qdouble.Pow2(new qdouble(-1075d, double.ScaleB(1d, -220))));
            Assert.AreEqual((qdouble)(2d * double.Epsilon), qdouble.Pow10(-323d));
            Assert.AreEqual((qdouble)0d, qdouble.Pow10(-324d));
            Assert.AreEqual((qdouble)double.Epsilon, qdouble.Exp(-745d));
            Assert.AreEqual((qdouble)0d, qdouble.Exp(-746d));

            Assert.IsTrue(ddouble.IsPositiveInfinity(qdouble.Pow2(1024d).Hi));
            Assert.IsTrue(ddouble.IsPositiveInfinity(qdouble.Pow10(308.5d).Hi));
            Assert.IsTrue(ddouble.IsPositiveInfinity(qdouble.Exp(710d).Hi));
        }

        [TestMethod]
        public void PowSpecialValuesTest() {
            foreach (Func<qdouble, qdouble> power in new Func<qdouble, qdouble>[] { qdouble.Pow2, qdouble.Pow10, qdouble.Exp }) {
                Assert.AreEqual((qdouble)1d, power(0d));
                Assert.AreEqual((qdouble)1d, power(-0d));
                Assert.IsTrue(ddouble.IsNaN(power(double.NaN).Hi));
                Assert.IsTrue(ddouble.IsPositiveInfinity(power(double.PositiveInfinity).Hi));
                Assert.IsTrue(ddouble.IsPlusZero(power(double.NegativeInfinity).Hi));
            }
        }

        private static void AssertRelative(qdouble actual, qdouble expected, double tolerance = 2e-62) {
            Assert.IsTrue(qdouble.Abs(actual - expected) <= qdouble.Abs(expected) * tolerance,
                $"Expected {expected:e63}, actual {actual:e63}");
        }
    }
}
