using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PrecisionTestTools;
using System;

namespace DoubleDoubleTest.DDouble {
    [TestClass]
    public class MiscFunctionTests {
        [TestMethod]
        public void RcpTest() {
            for (decimal d = -10m; d <= +10m; d += 0.01m) {
                if (d == 0) {
                    continue;
                }

                ddouble v = (ddouble)d;
                ddouble u = ddouble.Rcp(v) * v - 1;

                PrecisionAssert.AreEqual(0, u, ddouble.Abs((double)d) * 1e-30, $"{d}");
                Assert.IsTrue(ddouble.IsRegulared(v));
                Assert.IsTrue(ddouble.IsRegulared(u));
            }

            for (decimal d = -10000m; d <= +10000m; d += 10m) {
                if (d == 0) {
                    continue;
                }

                ddouble v = (ddouble)d;
                ddouble u = ddouble.Rcp(v) * (ddouble)d - 1;

                PrecisionAssert.AreEqual(0, u, ddouble.Abs((double)d) * 1e-32, $"{d}");
                Assert.IsTrue(ddouble.IsRegulared(v));
                Assert.IsTrue(ddouble.IsRegulared(u));
            }

            ddouble rcp_pzero = ddouble.Rcp(0d);
            ddouble rcp_mzero = ddouble.Rcp(-0d);
            ddouble rcp_pinf = ddouble.Rcp(double.PositiveInfinity);
            ddouble rcp_ninf = ddouble.Rcp(double.NegativeInfinity);
            ddouble rcp_nan = ddouble.Rcp(double.NaN);
            ddouble rcp_pval = ddouble.Rcp(double.MaxValue);
            ddouble rcp_mval = ddouble.Rcp(double.MinValue);
            ddouble rcp_peps = ddouble.Rcp(double.Epsilon);
            ddouble rcp_meps = ddouble.Rcp(-double.Epsilon);

            PrecisionAssert.IsPositiveInfinity(rcp_pzero, nameof(rcp_pzero));
            PrecisionAssert.IsNegativeInfinity(rcp_mzero, nameof(rcp_mzero));
            PrecisionAssert.IsPlusZero(rcp_pinf, nameof(rcp_pinf));
            PrecisionAssert.IsMinusZero(rcp_ninf, nameof(rcp_ninf));
            PrecisionAssert.IsNaN(rcp_nan, nameof(rcp_nan));
            PrecisionAssert.AreEqual(1 / double.MaxValue, (double)rcp_pval, double.Epsilon, nameof(rcp_pval));
            PrecisionAssert.AreEqual(1 / double.MinValue, (double)rcp_mval, double.Epsilon, nameof(rcp_mval));
            PrecisionAssert.IsPositiveInfinity(rcp_peps, nameof(rcp_peps));
            PrecisionAssert.IsNegativeInfinity(rcp_meps, nameof(rcp_meps));
        }

        [TestMethod]
        public void AbsTest() {
            foreach (ddouble v in new ddouble[] { 1, 2,
                ddouble.Rcp(3), ddouble.Rcp(5), ddouble.Rcp(7), ddouble.Rcp(9), ddouble.Rcp(11) }) {

                ddouble v_dec = ddouble.BitDecrement(v), v_inc = ddouble.BitIncrement(v);

                Assert.IsTrue(v_dec < v && v < v_inc);

                Assert.IsTrue(ddouble.Abs(v_dec) < ddouble.Abs(v) && ddouble.Abs(v) < ddouble.Abs(v_inc));
                Assert.IsTrue(ddouble.Abs(-v_dec) < ddouble.Abs(-v) && ddouble.Abs(-v) < ddouble.Abs(-v_inc));

                Assert.AreEqual(ddouble.Abs(v_dec), ddouble.Abs(-v_dec));
                Assert.AreEqual(ddouble.Abs(v), ddouble.Abs(-v));
                Assert.AreEqual(ddouble.Abs(v_inc), ddouble.Abs(-v_inc));
            }

            foreach (ddouble v in new ddouble[] { -1, -2,
                -ddouble.Rcp(3), -ddouble.Rcp(5), -ddouble.Rcp(7), -ddouble.Rcp(9), -ddouble.Rcp(11) }) {

                ddouble v_dec = ddouble.BitDecrement(v), v_inc = ddouble.BitIncrement(v);

                Assert.IsTrue(v_dec < v && v < v_inc);

                Assert.IsTrue(ddouble.Abs(v_dec) > ddouble.Abs(v) && ddouble.Abs(v) > ddouble.Abs(v_inc));
                Assert.IsTrue(ddouble.Abs(-v_dec) > ddouble.Abs(-v) && ddouble.Abs(-v) > ddouble.Abs(-v_inc));

                Assert.AreEqual(ddouble.Abs(v_dec), ddouble.Abs(-v_dec));
                Assert.AreEqual(ddouble.Abs(v), ddouble.Abs(-v));
                Assert.AreEqual(ddouble.Abs(v_inc), ddouble.Abs(-v_inc));
            }

            Assert.AreEqual(ddouble.Abs(ddouble.BitDecrement(0)), ddouble.Abs(ddouble.BitIncrement(0)));
        }

        [TestMethod]
        public void CopySignTest() {
            ddouble[] tests = new ddouble[] {
                ddouble.NegativeInfinity, -10, -1, -ddouble.Rcp(10), -0d, 0d, ddouble.Rcp(10), 1, 10, ddouble.PositiveInfinity, ddouble.NaN
            };

            foreach (ddouble value in tests) {
                foreach (ddouble sign in tests) {
                    double expected = double.CopySign(value.Hi, sign.Hi);
                    ddouble actual = ddouble.CopySign(value, sign);

                    Assert.AreEqual(double.IsPositive(expected), ddouble.IsPositive(actual), $"{value},{sign}");
                    Assert.AreEqual(double.IsNegative(expected), ddouble.IsNegative(actual), $"{value},{sign}");
                    Assert.AreEqual(ddouble.IsPositive(sign) ? ddouble.Abs(value) : -ddouble.Abs(value), actual);
                }
            }
        }

        [TestMethod]
        public void SquareTest() {
            PrecisionAssert.AreEqual(4, ddouble.Square(2));
            PrecisionAssert.AreEqual(9, ddouble.Square(3));
        }

        [TestMethod]
        public void CubeTest() {
            PrecisionAssert.AreEqual(8, ddouble.Cube(2));
            PrecisionAssert.AreEqual(27, ddouble.Cube(3));
        }

        [TestMethod]
        public void FrexpTest() {
            Assert.AreEqual((-2, 1), ddouble.Frexp(0.25d));
            Assert.AreEqual(1, ddouble.Frexp(2).exp);
            Assert.AreEqual(0, ddouble.Frexp(1).exp);

            Assert.AreEqual(1, ddouble.Frexp(ddouble.BitDecrement(2)).exp);
            Assert.IsTrue(ddouble.Frexp(ddouble.BitDecrement(2)).value < 2);

            Assert.AreEqual(-1, ddouble.Frexp(ddouble.BitDecrement(1)).exp);
            Assert.IsTrue(ddouble.Frexp(ddouble.BitDecrement(1)).value < 2);

            (int exp, ddouble value) = ddouble.Frexp(ddouble.BitDecrement(1));
            Assert.AreEqual(ddouble.BitDecrement(1), ddouble.Ldexp(value, exp));

            (exp, value) = ddouble.Frexp(ddouble.NaN);
            Assert.AreEqual(0, exp);
            PrecisionAssert.IsNaN(value);
            (exp, value) = ddouble.Frexp(ddouble.PositiveInfinity);
            Assert.AreEqual(0, exp);
            PrecisionAssert.IsNaN(value);
            (exp, value) = ddouble.Frexp(0d);
            Assert.AreEqual(0, exp);
            PrecisionAssert.IsPlusZero(value);
            (exp, value) = ddouble.Frexp(-0d);
            Assert.AreEqual(0, exp);
            PrecisionAssert.IsMinusZero(value);
        }

        [TestMethod]
        [DataRow(1, -1, 2)]
        [DataRow(1, 0, 3)]
        [DataRow(1, 1, 3)]
        [DataRow(-1, -1, 2)]
        [DataRow(-1, 0, 3)]
        [DataRow(-1, 1, 3)]
        public void FrexpNearPowerOfTwoTest(int sign, int side, int expectedExponent) {
            ddouble value = new ddouble(sign * 8d, sign * side * double.ScaleB(1d, -72));
            (int exponent, ddouble fraction) = ddouble.Frexp(value);

            Assert.AreEqual(expectedExponent, exponent);
            Assert.AreEqual(value, ddouble.Ldexp(fraction, exponent));
            Assert.IsTrue(ddouble.Abs(fraction) >= 1d && ddouble.Abs(fraction) < 2d);
        }

        [TestMethod]
        [DataRow(1d, 0d)]
        [DataRow(3d, 2d)]
        [DataRow(5d, 2d)]
        [DataRow(7d, 4d)]
        public void LdexpSubnormalMidpointTest(double value, double expectedUnits) {
            double expected = expectedUnits * double.Epsilon;
            ddouble positive = ddouble.Ldexp(value, -1075), negative = ddouble.Ldexp(-value, -1075);

            Assert.AreEqual((ddouble)expected, positive);
            Assert.AreEqual((ddouble)(-expected), negative);
            Assert.IsTrue(ddouble.IsPositive(positive));
            Assert.IsTrue(ddouble.IsNegative(negative));
        }

        [TestMethod]
        public void AjdustScaleTest() {
            Assert.AreEqual((-1, 0.125d), ddouble.AdjustScale(-3, 0.25d));
            Assert.AreEqual((5, 8d), ddouble.AdjustScale(3, 0.25d));

            Assert.AreEqual((-2, (0.0625d, 0.125d)), ddouble.AdjustScale(-3, (0.25d, 0.5d)));
            Assert.AreEqual((4, (4d, 8d)), ddouble.AdjustScale(3, (0.25d, 0.5d)));

            Assert.AreEqual((-2, (-0.0625d, 0.125d)), ddouble.AdjustScale(-3, (-0.25d, 0.5d)));
            Assert.AreEqual((4, (-4d, 8d)), ddouble.AdjustScale(3, (-0.25d, 0.5d)));

            Assert.AreEqual((-2, (0.0625d, -0.125d)), ddouble.AdjustScale(-3, (0.25d, -0.5d)));
            Assert.AreEqual((4, (4d, -8d)), ddouble.AdjustScale(3, (0.25d, -0.5d)));

            Assert.AreEqual((-2, (0.125d, -0.0625d)), ddouble.AdjustScale(-3, (0.5d, -0.25d)));
            Assert.AreEqual((4, (8d, -4d)), ddouble.AdjustScale(3, (0.5d, -0.25d)));

            Assert.AreEqual((-2, (-0.125d, 0.0625d)), ddouble.AdjustScale(-3, (-0.5d, 0.25d)));
            Assert.AreEqual((4, (-8d, 4d)), ddouble.AdjustScale(3, (-0.5d, 0.25d)));

            Assert.AreEqual((-3, (0.03125d, 0.0625d, 0.125d)), ddouble.AdjustScale(-3, (0.25d, 0.5d, 1)));
            Assert.AreEqual((3, (2d, 4d, 8d)), ddouble.AdjustScale(3, (0.25d, 0.5d, 1)));

            Assert.AreEqual((-3, (0.03125d, 0.0625d, -0.125d)), ddouble.AdjustScale(-3, (0.25d, 0.5d, -1)));
            Assert.AreEqual((3, (2d, 4d, -8d)), ddouble.AdjustScale(3, (0.25d, 0.5d, -1)));

            Assert.AreEqual((-3, (0.03125d, -0.0625d, 0.125d)), ddouble.AdjustScale(-3, (0.25d, -0.5d, 1)));
            Assert.AreEqual((3, (2d, -4d, 8d)), ddouble.AdjustScale(3, (0.25d, -0.5d, 1)));

            Assert.AreEqual((-3, (-0.03125d, 0.0625d, 0.125d)), ddouble.AdjustScale(-3, (-0.25d, 0.5d, 1)));
            Assert.AreEqual((3, (-2d, 4d, 8d)), ddouble.AdjustScale(3, (-0.25d, 0.5d, 1)));

            Assert.AreEqual((-3, (0.03125d, -0.125d, 0.0625d)), ddouble.AdjustScale(-3, (0.25d, -1, 0.5d)));
            Assert.AreEqual((3, (2d, -8d, 4d)), ddouble.AdjustScale(3, (0.25d, -1, 0.5d)));

            Assert.AreEqual((-3, (-0.125d, 0.03125d, 0.0625d)), ddouble.AdjustScale(-3, (-1, 0.25d, 0.5d)));
            Assert.AreEqual((3, (-8d, 2d, 4d)), ddouble.AdjustScale(3, (-1, 0.25d, 0.5d)));

            Assert.AreEqual((-4, (0.015625d, 0.03125d, 0.0625d, 0.125d)), ddouble.AdjustScale(-3, (0.25d, 0.5d, 1, 2)));
            Assert.AreEqual((2, (1d, 2d, 4d, 8d)), ddouble.AdjustScale(3, (0.25d, 0.5d, 1, 2)));

            Assert.AreEqual((-4, (0.015625d, 0.03125d, 0.0625d, -0.125d)), ddouble.AdjustScale(-3, (0.25d, 0.5d, 1, -2)));
            Assert.AreEqual((2, (1d, 2d, 4d, -8d)), ddouble.AdjustScale(3, (0.25d, 0.5d, 1, -2)));

            Assert.AreEqual((-4, (0.015625d, 0.03125d, -0.0625d, 0.125d)), ddouble.AdjustScale(-3, (0.25d, 0.5d, -1, 2)));
            Assert.AreEqual((2, (1d, 2d, -4d, 8d)), ddouble.AdjustScale(3, (0.25d, 0.5d, -1, 2)));

            Assert.AreEqual((-4, (0.015625d, -0.03125d, 0.0625d, 0.125d)), ddouble.AdjustScale(-3, (0.25d, -0.5d, 1, 2)));
            Assert.AreEqual((2, (1d, -2d, 4d, 8d)), ddouble.AdjustScale(3, (0.25d, -0.5d, 1, 2)));

            Assert.AreEqual((-4, (-0.015625d, 0.03125d, 0.0625d, 0.125d)), ddouble.AdjustScale(-3, (-0.25d, 0.5d, 1, 2)));
            Assert.AreEqual((2, (-1d, 2d, 4d, 8d)), ddouble.AdjustScale(3, (-0.25d, 0.5d, 1, 2)));

            Assert.AreEqual((-4, (0.015625d, 0.03125d, -0.125d, 0.0625d)), ddouble.AdjustScale(-3, (0.25d, 0.5d, -2, 1)));
            Assert.AreEqual((2, (1d, 2d, -8d, 4d)), ddouble.AdjustScale(3, (0.25d, 0.5d, -2, 1)));

            Assert.AreEqual((-4, (0.015625d, -0.125d, 0.03125d, 0.0625d)), ddouble.AdjustScale(-3, (0.25d, -2, 0.5d, 1)));
            Assert.AreEqual((2, (1d, -8d, 2d, 4d)), ddouble.AdjustScale(3, (0.25d, -2, 0.5d, 1)));

            Assert.AreEqual((-4, (-0.125d, 0.015625d, 0.03125d, 0.0625d)), ddouble.AdjustScale(-3, (-2, 0.25d, 0.5d, 1)));
            Assert.AreEqual((2, (-8d, 1d, 2d, 4d)), ddouble.AdjustScale(3, (-2, 0.25d, 0.5d, 1)));

            Assert.AreEqual((-1, 0.125d), ddouble.AdjustScale(-3, 0.25d));
            Assert.AreEqual((5, 8d), ddouble.AdjustScale(3, 0.25d));

            Assert.AreEqual((-2, (0.0625d, 0.1875d)), ddouble.AdjustScale(-3, (0.25d, 0.75d)));
            Assert.AreEqual((4, (4d, 12d)), ddouble.AdjustScale(3, (0.25d, 0.75d)));

            Assert.AreEqual((-3, (0.03125d, 0.0625d, 0.1875d)), ddouble.AdjustScale(-3, (0.25d, 0.5d, 1.5d)));
            Assert.AreEqual((3, (2d, 4d, 12d)), ddouble.AdjustScale(3, (0.25d, 0.5d, 1.5d)));

            Assert.AreEqual((-4, (0.015625d, 0.03125d, 0.0625d, 0.1875d)), ddouble.AdjustScale(-3, (0.25d, 0.5d, 1, 3)));
            Assert.AreEqual((2, (1d, 2d, 4d, 12d)), ddouble.AdjustScale(3, (0.25d, 0.5d, 1, 3)));

            Assert.AreEqual((-2, (0.1875d, 0.0625d)), ddouble.AdjustScale(-3, (0.75d, 0.25d)));
            Assert.AreEqual((4, (12d, 4d)), ddouble.AdjustScale(3, (0.75d, 0.25d)));

            Assert.AreEqual((-3, (0.0625d, 0.03125d, 0.1875d)), ddouble.AdjustScale(-3, (0.5d, 0.25d, 1.5d)));
            Assert.AreEqual((3, (4d, 2d, 12d)), ddouble.AdjustScale(3, (0.5d, 0.25d, 1.5d)));

            Assert.AreEqual((-4, (0.015625d, 0.1875d, 0.03125d, 0.0625d)), ddouble.AdjustScale(-3, (0.25d, 3, 0.5d, 1)));
            Assert.AreEqual((2, (1d, 12d, 2d, 4d)), ddouble.AdjustScale(3, (0.25d, 3, 0.5d, 1)));

            Assert.AreEqual((-4, 0.1875d), ddouble.AdjustScale(-3, 3));
            Assert.AreEqual((2, 12), ddouble.AdjustScale(3, 3));

            Assert.AreEqual((-5, (0.09375d, 0.1875d)), ddouble.AdjustScale(-3, (3, 6)));
            Assert.AreEqual((1, (6d, 12d)), ddouble.AdjustScale(3, (3, 6)));

            Assert.AreEqual((-6, (0.046875d, 0.1875d, 0.09375d)), ddouble.AdjustScale(-3, (3, 12, 6)));
            Assert.AreEqual((0, (3d, 12d, 6d)), ddouble.AdjustScale(3, (3, 12, 6)));

            Assert.AreEqual((-7, (0.1875d, 0.0234375d, 0.09375d, 0.046875d)), ddouble.AdjustScale(-3, (24, 3, 12, 6d)));
            Assert.AreEqual((-1, (12d, 1.5d, 6d, 3d)), ddouble.AdjustScale(3, (24, 3, 12, 6d)));

            (int exp, ddouble value) = ddouble.AdjustScale(1, ddouble.NaN);
            Assert.AreEqual(0, exp);
            PrecisionAssert.IsNaN(value);
            (exp, value) = ddouble.AdjustScale(1, -0d);
            Assert.AreEqual(0, exp);
            PrecisionAssert.IsMinusZero(value);

            (int exp2, (ddouble a, ddouble b) scaled2) = ddouble.AdjustScale(1, (ddouble.NaN, 1));
            Assert.AreEqual(0, exp2);
            PrecisionAssert.IsNaN(scaled2.a);
            PrecisionAssert.IsNaN(scaled2.b);
            (exp2, scaled2) = ddouble.AdjustScale(1, (0d, -0d));
            Assert.AreEqual(0, exp2);
            PrecisionAssert.IsPlusZero(scaled2.a);
            PrecisionAssert.IsMinusZero(scaled2.b);

            (int exp3, (ddouble a, ddouble b, ddouble c) scaled3) = ddouble.AdjustScale(1, (ddouble.NaN, 1, 2));
            Assert.AreEqual(0, exp3);
            PrecisionAssert.IsNaN(scaled3.a);
            PrecisionAssert.IsNaN(scaled3.b);
            PrecisionAssert.IsNaN(scaled3.c);

            (int exp4, (ddouble a, ddouble b, ddouble c, ddouble d) scaled4) = ddouble.AdjustScale(1, (0d, -0d, 0d, -0d));
            Assert.AreEqual(0, exp4);
            PrecisionAssert.IsPlusZero(scaled4.a);
            PrecisionAssert.IsMinusZero(scaled4.b);
            PrecisionAssert.IsPlusZero(scaled4.c);
            PrecisionAssert.IsMinusZero(scaled4.d);
        }

        [TestMethod]
        [DataRow(0d)]
        [DataRow(-0d)]
        public void AdjustScalePreservesZeroSignsTest(double zero) {
            var (exp1, scalar) = ddouble.AdjustScale(7, zero);
            var (exp2, pair) = ddouble.AdjustScale(7, (zero, zero));
            var (exp3, triple) = ddouble.AdjustScale(7, (zero, zero, zero));
            var (exp4, quadruple) = ddouble.AdjustScale(7, (zero, zero, zero, zero));

            Assert.AreEqual((0, 0, 0, 0), (exp1, exp2, exp3, exp4));
            long expected = BitConverter.DoubleToInt64Bits(zero);
            foreach (ddouble value in new[] {
                scalar, pair.a, pair.b, triple.a, triple.b, triple.c,
                quadruple.a, quadruple.b, quadruple.c, quadruple.d,
            }) {
                Assert.AreEqual(expected, BitConverter.DoubleToInt64Bits(value.Hi));
            }
        }

        [TestMethod]
        public void AdjustScaleFourArgumentsWithInfinityTest() {
            var (exponent, scaled) = ddouble.AdjustScale(7, (1d, 2d, 3d, ddouble.PositiveInfinity));

            Assert.AreEqual(0, exponent);
            PrecisionAssert.IsNaN(scaled.a);
            PrecisionAssert.IsNaN(scaled.b);
            PrecisionAssert.IsNaN(scaled.c);
            PrecisionAssert.IsNaN(scaled.d);
        }

        [TestMethod]
        public void AgmTest() {
            PrecisionAssert.AlmostEqual(3 * ddouble.Pi / (4 * ddouble.EllipticK(ddouble.Rcp(9))), ddouble.Agm(1, 2), 1e-31);
            PrecisionAssert.AlmostEqual(5 * ddouble.Pi / (2 * ddouble.EllipticK(4 * ddouble.Rcp(25))), ddouble.Agm(3, 7), 1e-31);
            PrecisionAssert.AlmostEqual(7 * ddouble.Pi / (40 * ddouble.EllipticK(9 * ddouble.Rcp(49))), ddouble.Agm(0.5m, 0.2m), 1e-31);
            PrecisionAssert.AlmostEqual(65 * ddouble.Pi / (4 * ddouble.EllipticK(3969 * ddouble.Rcp(4225))), ddouble.Agm(64, 1), 1e-31);
            Assert.IsTrue(ddouble.Agm(1, double.Epsilon) > 0);
            PrecisionAssert.AreEqual(0d, ddouble.Agm(1, 0));
            PrecisionAssert.IsPlusZero(ddouble.Agm(0, 1));
            PrecisionAssert.IsNaN(ddouble.Agm(-1, 1));
            PrecisionAssert.IsNaN(ddouble.Agm(1, -1));
            PrecisionAssert.IsNaN(ddouble.Agm(ddouble.NaN, 1));
            PrecisionAssert.IsNaN(ddouble.Agm(1, ddouble.NaN));
            PrecisionAssert.IsPositiveInfinity(ddouble.Agm(ddouble.PositiveInfinity, 1));
            PrecisionAssert.IsPositiveInfinity(ddouble.Agm(1, ddouble.PositiveInfinity));
        }

        [TestMethod]
        public void AgmEpsTest() {
            PrecisionAssert.AlmostEqual("7.724737532873698053890693725440486996398e7", ddouble.Agm(ddouble.Ldexp(1, 31), ddouble.Ldexp(1, -30)), 1e-31);
            PrecisionAssert.AlmostEqual("3.924665036863249817702529876635086134726e7", ddouble.Agm(ddouble.Ldexp(1, 30), ddouble.Ldexp(1, -30)), 1e-31);
            PrecisionAssert.AlmostEqual("1.994501903979684333586531576650617542779e7", ddouble.Agm(ddouble.Ldexp(1, 29), ddouble.Ldexp(1, -30)), 1e-31);
            PrecisionAssert.AlmostEqual("7.964319464851089611979312045036568096161e-11", ddouble.Agm(ddouble.Ldexp(1, -29), ddouble.Ldexp(1, -80)), 1e-31);
            PrecisionAssert.AlmostEqual("7.823252484312648106986420400979712841355e177", ddouble.Agm(ddouble.Ldexp(1, 600), ddouble.Ldexp(1, -600)), 1e-31);

            PrecisionAssert.AlmostEqual("1.153892954570716465764042724415288679914e8", ddouble.Agm(ddouble.Ldexp(1.5, 31), ddouble.Ldexp(1.25, -30)), 1e-31);
            PrecisionAssert.AlmostEqual("5.862127535404599387443480555139158673166e7", ddouble.Agm(ddouble.Ldexp(1.5, 30), ddouble.Ldexp(1.25, -30)), 1e-31);
            PrecisionAssert.AlmostEqual("2.978907688528774265530246706698780772569e7", ddouble.Agm(ddouble.Ldexp(1.5, 29), ddouble.Ldexp(1.25, -30)), 1e-31);
            PrecisionAssert.AlmostEqual("1.188748265131346893680343742846339241105e-10", ddouble.Agm(ddouble.Ldexp(1.5, -29), ddouble.Ldexp(1.25, -80)), 1e-31);
            PrecisionAssert.AlmostEqual("1.173231133749915837166334201968467631439e178", ddouble.Agm(ddouble.Ldexp(1.5, 600), ddouble.Ldexp(1.25, -600)), 1e-31);
        }

        [TestMethod]
        public void AgmRoundsTheMeanOfPositiveSubnormalsTest() {
            ddouble small = double.Epsilon, large = 3d * double.Epsilon;
            // AGM(1, 3) = pi / K(1/4), which lies between 1.5 and 2.5.
            Assert.AreEqual(2d * small, ddouble.Agm(small, large));
            Assert.AreEqual(2d * small, ddouble.Agm(large, small));
        }

        [TestMethod]
        [DataRow(59)]
        [DataRow(60)]
        [DataRow(61)]
        public void AgmAtTheApproximationCutoffWithSubnormalOperandTest(int gap) {
            ddouble small = double.Epsilon, large = double.ScaleB(1d, gap - 1074);
            ddouble limiting_mean = ddouble.Pi / (2d * (gap + 2) * ddouble.Ln2);

            // The omitted correction to the logarithmic approximation is of order 2^(-2 * gap).
            PrecisionAssert.AlmostEqual(limiting_mean, ddouble.Ldexp(ddouble.Agm(large, small), 1074 - gap), 2e-15);
        }

        [TestMethod]
        public void LdexpTest() {
            PrecisionAssert.AreEqual(4, ddouble.Ldexp(2, 1));
            PrecisionAssert.AreEqual(4, ddouble.Ldexp(2, 1L));
            PrecisionAssert.AreEqual(4, ddouble.ScaleB(2, 1));
            PrecisionAssert.AreEqual(4, ddouble.ScaleB(2, 1L));

            PrecisionAssert.AreEqual(0, ddouble.Ldexp(2, long.MinValue));
            PrecisionAssert.IsPositiveInfinity(ddouble.Ldexp(2, long.MaxValue));
            PrecisionAssert.IsPositiveInfinity(ddouble.Ldexp(1, (long)int.MaxValue + 1));
            PrecisionAssert.IsPlusZero(ddouble.Ldexp(1, (long)int.MinValue - 1));

            Assert.IsTrue(ddouble.IsRegulared(ddouble.Ldexp(ddouble.Pi, 4)));
            Assert.IsTrue(ddouble.IsRegulared(ddouble.Ldexp(ddouble.Pi, -4)));
            Assert.IsTrue(ddouble.IsRegulared(ddouble.Ldexp(ddouble.Pi, -1000)));
            Assert.IsTrue(ddouble.IsRegulared(ddouble.Ldexp(ddouble.Pi, 1000)));

            Assert.IsTrue(ddouble.IsRegulared(ddouble.Ldexp(ddouble.Pi, -2000)));
            Assert.IsTrue(ddouble.IsRegulared(ddouble.Ldexp(ddouble.Pi, 2000)));

            PrecisionAssert.IsPositiveInfinity(ddouble.Ldexp(ddouble.PositiveInfinity, 2));
            PrecisionAssert.IsPositiveInfinity(ddouble.Ldexp(ddouble.PositiveInfinity, -2));
            PrecisionAssert.IsPositiveInfinity(ddouble.Ldexp(ddouble.MaxValue, 2));
            Assert.IsTrue(ddouble.IsRegulared(ddouble.Ldexp(ddouble.MaxValue, -2)));

            PrecisionAssert.IsNegativeInfinity(ddouble.Ldexp(ddouble.NegativeInfinity, 2));
            PrecisionAssert.IsNegativeInfinity(ddouble.Ldexp(ddouble.NegativeInfinity, -2));
            PrecisionAssert.IsNegativeInfinity(ddouble.Ldexp(ddouble.MinValue, 2));
            Assert.IsTrue(ddouble.IsRegulared(ddouble.Ldexp(ddouble.MinValue, -2)));

            PrecisionAssert.IsPlusZero(ddouble.Ldexp(+0d, 2));
            PrecisionAssert.IsMinusZero(ddouble.Ldexp(-0d, 2));

            PrecisionAssert.IsPlusZero(ddouble.Ldexp(+0d, -2));
            PrecisionAssert.IsMinusZero(ddouble.Ldexp(-0d, -2));


            Assert.IsTrue(ddouble.IsRegulared(ddouble.Ldexp(ddouble.Pi / ddouble.MaxValue, -2)));
            Assert.IsTrue(ddouble.IsRegulared(ddouble.Ldexp(ddouble.Pi / ddouble.MaxValue, 2)));

            Assert.IsTrue(ddouble.IsRegulared(ddouble.Ldexp(ddouble.Pi * ddouble.Epsilon, -2)));
            Assert.IsTrue(ddouble.IsRegulared(ddouble.Ldexp(ddouble.Pi * ddouble.Epsilon, 2)));

            Assert.IsTrue(ddouble.IsRegulared(ddouble.Ldexp(ddouble.Pi / ddouble.Epsilon, -2)));
            Assert.IsTrue(ddouble.IsRegulared(ddouble.Ldexp(ddouble.Pi / ddouble.Epsilon, 2)));

            Assert.IsTrue(ddouble.IsRegulared(ddouble.Ldexp(ddouble.Pi / ddouble.MaxValue, -20)));
            Assert.IsTrue(ddouble.IsRegulared(ddouble.Ldexp(ddouble.Pi / ddouble.MaxValue, 20)));

            Assert.IsTrue(ddouble.IsRegulared(ddouble.Ldexp(ddouble.Pi * ddouble.Epsilon, -20)));
            Assert.IsTrue(ddouble.IsRegulared(ddouble.Ldexp(ddouble.Pi * ddouble.Epsilon, 20)));

            Assert.IsTrue(ddouble.IsRegulared(ddouble.Ldexp(ddouble.Pi / ddouble.Epsilon, -20)));
            Assert.IsTrue(ddouble.IsRegulared(ddouble.Ldexp(ddouble.Pi / ddouble.Epsilon, 20)));

            PrecisionAssert.IsNaN(ddouble.Ldexp(ddouble.NaN, 2));
            PrecisionAssert.IsNaN(ddouble.Ldexp(ddouble.NaN, -2));
        }

        [TestMethod]
        [DataRow(double.NaN, 1d, 2d)]
        [DataRow(1d, double.NaN, 2d)]
        [DataRow(1d, 2d, double.NaN)]
        public void ThreeArgumentGeometricMeanWithNaNTest(double a, double b, double c) {
            PrecisionAssert.IsNaN(ddouble.GeometricMean(a, b, c));
        }

        [TestMethod]
        [DataRow(0d, 1d, 2d)]
        [DataRow(1d, 0d, 2d)]
        [DataRow(1d, 2d, 0d)]
        public void ThreeArgumentGeometricMeanWithZeroTest(double a, double b, double c) {
            PrecisionAssert.IsPlusZero(ddouble.GeometricMean(a, b, c));
        }

        [TestMethod]
        public void GeometricMeanTest() {
            for (ddouble a = 0.125; a < 20; a *= 1.5) {
                for (ddouble b = 0.125; b < 20; b *= 1.5) {
                    PrecisionAssert.AreEqual(ddouble.Sqrt(a * b), ddouble.GeometricMean(a, b), 4e-32);
                }
            }

            PrecisionAssert.AreEqual(double.ScaleB(1, 950), ddouble.GeometricMean(double.ScaleB(1, 950), double.ScaleB(1, 950)));
            PrecisionAssert.AreEqual(double.ScaleB(1, -950), ddouble.GeometricMean(double.ScaleB(1, -950), double.ScaleB(1, -950)));
            PrecisionAssert.IsNaN(ddouble.GeometricMean(ddouble.NaN, 1));
            PrecisionAssert.IsNaN(ddouble.GeometricMean(1, ddouble.NaN));
            PrecisionAssert.AreEqual(0, ddouble.GeometricMean(0, 1));
            PrecisionAssert.AreEqual(0, ddouble.GeometricMean(1, 0));

            for (ddouble a = 0.125; a < 20; a *= 1.5) {
                for (ddouble b = 0.125; b < 20; b *= 1.5) {
                    for (ddouble c = 0.125; c < 20; c *= 1.5) {
                        PrecisionAssert.AreEqual(ddouble.Cbrt(a * b * c), ddouble.GeometricMean(a, b, c), 4e-32);
                    }
                }
            }

            PrecisionAssert.AreEqual(double.ScaleB(1, 950), ddouble.GeometricMean(double.ScaleB(1, 950), double.ScaleB(1, 950), double.ScaleB(1, 950)));
            PrecisionAssert.AreEqual(double.ScaleB(1, -950), ddouble.GeometricMean(double.ScaleB(1, -950), double.ScaleB(1, -950), double.ScaleB(1, -950)));
        }
    }
}
