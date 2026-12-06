using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PrecisionTestTools;
using System;

namespace DoubleDoubleTest.DDouble {
    [TestClass]
    public class KeplerFunctionTests {
        [TestMethod]
        [DataRow(0.5d, 2d, 1d)]
        [DataRow(3d, 0.5d, -0.5d)]
        public void KeplerEWithTinyMeanAnomalyTest(double eccentricity, double expected_slope, double expected_centered_slope) {
            ddouble m = double.ScaleB(1d, -1020);

            PrecisionAssert.AreEqual(expected_slope, ddouble.KeplerE(m, eccentricity) / m, 1e-30);
            PrecisionAssert.AreEqual(expected_centered_slope, ddouble.KeplerE(m, eccentricity, centered: true) / m, 1e-30);

            ddouble positive_zero = ddouble.KeplerE(0d, eccentricity, centered: true);
            ddouble negative_zero = ddouble.KeplerE(ddouble.MinusZero, eccentricity, centered: true);
            Assert.IsTrue(ddouble.IsZero(positive_zero));
            Assert.IsTrue(ddouble.IsZero(negative_zero));
            Assert.AreEqual(expected_centered_slope < 0d, ddouble.IsNegative(positive_zero));
            Assert.AreEqual(expected_centered_slope > 0d, ddouble.IsNegative(negative_zero));
        }

        [TestMethod]
        [DataRow(-159)]
        [DataRow(-160)]
        [DataRow(-999)]
        [DataRow(-1000)]
        [DataRow(-1001)]
        [DataRow(-1020)]
        [DataRow(-1074)]
        public void KeplerEParabolicLimitWithTinyMeanAnomalyTest(int exponent) {
            ddouble m = double.ScaleB(1d, exponent);
            ddouble root = ddouble.Ldexp(ddouble.Cbrt(double.ScaleB(6d, exponent % 3)), exponent / 3);

            PrecisionAssert.AlmostEqual(root, ddouble.KeplerE(m, 1d), 1e-29);
            PrecisionAssert.AlmostEqual(root - m, ddouble.KeplerE(m, 1d, centered: true), 1e-29);
            PrecisionAssert.AlmostEqual(-root, ddouble.KeplerE(-m, 1d), 1e-29);
            PrecisionAssert.AlmostEqual(m - root, ddouble.KeplerE(-m, 1d, centered: true), 1e-29);
            PrecisionAssert.IsPlusZero(ddouble.KeplerE(0d, 1d));
            PrecisionAssert.IsMinusZero(ddouble.KeplerE(ddouble.MinusZero, 1d, centered: true));
        }

        [TestMethod]
        [DataRow(0.25d, 1d, 0.5d, 0d, 15, 56)]
        [DataRow(2d, 1.5d, 0.25d, -0.5d, 3, 2)]
        [DataRow(1d, 1d, 0.5d, 0d, 1, 1)]
        public void KeplerRootFindCorrectionTest(double delta, double g1, double g2, double g3, int numerator, int denominator) {
            double actual_double = ddouble.KeplerEUtil.RootFind.Iter(delta, g1, g2, g3);
            ddouble actual_ddouble = ddouble.KeplerEUtil.RootFind.Iter((ddouble)delta, g1, g2, g3);

            Assert.AreEqual((double)numerator / denominator, actual_double, 1e-15);
            PrecisionAssert.AlmostEqual((ddouble)numerator / denominator, actual_ddouble, 1e-31);
        }

        [TestMethod]
        [DataRow(-9, -12, -1)]
        [DataRow(-9, -12, 1)]
        [DataRow(-12, -20, -1)]
        [DataRow(-12, -20, 1)]
        [DataRow(-14, -18, -1)]
        [DataRow(-14, -18, 1)]
        [DataRow(-16, -100, -1)]
        [DataRow(-16, -100, 0)]
        [DataRow(-16, -100, 1)]
        public void KeplerEFromKnownSmallRootTest(int rootExponent, int eccentricityExponent, int eccentricitySide) {
            ddouble root = double.ScaleB(1d, rootExponent);
            ddouble offset = eccentricitySide * double.ScaleB(1d, eccentricityExponent);
            ddouble eccentricity = 1d + offset;
            ddouble square = ddouble.Square(root);
            ddouble t = eccentricitySide > 0 ? square : -square;

            // Evaluate x - sin(x) or sinh(x) - x by series to retain the small cubic term.
            ddouble correction = root * square * (
                (ddouble)1d / 6d + t * ((ddouble)1d / 120d + t * ((ddouble)1d / 5040d +
                t * ((ddouble)1d / 362880d + t / 39916800d))));
            ddouble mean = ddouble.Abs(offset) * root + eccentricity * correction;

            PrecisionAssert.AlmostEqual(root, ddouble.KeplerE(mean, eccentricity), 1e-28);
            PrecisionAssert.AlmostEqual(root - mean, ddouble.KeplerE(mean, eccentricity, centered: true), 1e-28);
            if (eccentricitySide > 0) {
                // The public entry point can select the series before reaching this solver.
                PrecisionAssert.AlmostEqual(root, ddouble.KeplerEUtil.Hyperbolic.Value(mean, eccentricity), 1e-28);
            }
        }

        [TestMethod]
        [DataRow(-10)]
        [DataRow(-8)]
        public void KeplerEAtParabolicAnomalyAcrossPeriodsTest(int exponent) {
            ddouble root = double.ScaleB(1d, exponent), square = root * root;
            ddouble mean = root * square * (
                1d / (ddouble)6d - square * (1d / (ddouble)120d - square * (1d / (ddouble)5040d
                - square * (1d / (ddouble)362880d - square / 39916800d))));
            ddouble period = 2d * ddouble.Pi;

            // At e = 1, the principal mean anomaly is E - sin(E). Check both sides of a full turn.
            foreach (int sign in new[] { -1, 1 }) {
                ddouble input = period + sign * mean;
                ddouble expected = period + sign * root;
                ddouble centered = sign * (root - mean);
                PrecisionAssert.AlmostEqual(expected, ddouble.KeplerE(input, 1d), 2e-20);
                PrecisionAssert.AlmostEqual(centered, ddouble.KeplerE(input, 1d, centered: true), 2e-20);
            }
        }

        [TestMethod]
        [DataRow(-20, -120)]
        [DataRow(-30, -500)]
        [DataRow(-100, -500)]
        [DataRow(-340, -1000)]
        [DataRow(-340, -1001)]
        [DataRow(-60, -1074)]
        [DataRow(-20, -1074)]
        public void KeplerEInLinearRegimeNearUnitEccentricityTest(int eccentricityExponent, int meanExponent) {
            ddouble offset = double.ScaleB(1d, eccentricityExponent), mean = double.ScaleB(1d, meanExponent);
            ddouble expected = double.ScaleB(1d, meanExponent - eccentricityExponent);

            // The term |e - 1| * x dominates the cubic term at these inputs.
            PrecisionAssert.AlmostEqual(expected, ddouble.KeplerE(mean, 1d - offset), 2e-29);
            PrecisionAssert.AlmostEqual(expected, ddouble.KeplerE(mean, 1d + offset), 2e-29);
            PrecisionAssert.AlmostEqual(expected - mean, ddouble.KeplerE(mean, 1d - offset, centered: true), 2e-29);
            PrecisionAssert.AlmostEqual(expected - mean, ddouble.KeplerE(mean, 1d + offset, centered: true), 2e-29);
        }

        [TestMethod]
        [DataRow(-200, -392)]
        [DataRow(-200, -400)]
        [DataRow(-200, -408)]
        [DataRow(-330, -660)]
        [DataRow(-350, -700)]
        [DataRow(-160, -550)]
        public void KeplerEInLinearToCubicTransitionTest(int rootExponent, int eccentricityExponent) {
            ddouble root = double.ScaleB(3d, rootExponent);
            ddouble offset = double.ScaleB(1d, eccentricityExponent);
            // The quintic and higher terms are below working precision for these roots.
            ddouble cubic = double.ScaleB(4.5d, 3 * rootExponent);

            foreach (int side in new int[] { -1, 1 }) {
                ddouble eccentricity = 1d + side * offset;
                ddouble mean = offset * root + eccentricity * cubic;

                PrecisionAssert.AlmostEqual(root, ddouble.KeplerE(mean, eccentricity), 2e-29);
                PrecisionAssert.AlmostEqual(-root, ddouble.KeplerE(-mean, eccentricity), 2e-29);
                PrecisionAssert.AlmostEqual(root - mean, ddouble.KeplerE(mean, eccentricity, centered: true), 2e-29);
                PrecisionAssert.AlmostEqual(mean - root, ddouble.KeplerE(-mean, eccentricity, centered: true), 2e-29);
            }
        }

        [TestMethod]
        [DataRow(1.25d)]
        [DataRow(2d)]
        [DataRow(4d)]
        [DataRow(256d)]
        public void KeplerHyperbolicAtMaximumMeanAnomalyTest(double eccentricity) {
            ddouble mean = double.MaxValue;
            // At this magnitude sinh(x) is effectively exp(x)/2, and subtracting x is negligible.
            ddouble expected = ddouble.Log(mean) + ddouble.Ln2 - ddouble.Log(eccentricity);

            PrecisionAssert.AlmostEqual(expected, ddouble.KeplerE(mean, eccentricity), 2e-29);
            PrecisionAssert.AlmostEqual(-expected, ddouble.KeplerE(-mean, eccentricity), 2e-29);
            PrecisionAssert.AlmostEqual(expected - mean, ddouble.KeplerE(mean, eccentricity, centered: true), 2e-29);
        }

        [TestMethod]
        public void KeplerHyperbolicIterationKeepsFiniteEstimateOnOverflowTest() {
            const double start = 711d, mean = double.MaxValue, eccentricity = 1.25d;

            Assert.AreEqual(start, ddouble.KeplerEUtil.Hyperbolic.HyperbolicIter(start, mean, eccentricity).x);
            Assert.AreEqual((ddouble)start, ddouble.KeplerEUtil.Hyperbolic.HyperbolicIter((ddouble)start, mean, eccentricity).x);
        }

        [TestMethod]
        public void KeplerEllipticInitializerKeepsFiniteSeedWhenCorrectionUnderflowsTest() {
            double mean = double.ScaleB(1d, -800);
            double expected = double.ScaleB(1d, -400);

            // At e = 1 the seed is sqrt(mean). Both parts of the correction quotient underflow.
            Assert.AreEqual(expected, ddouble.KeplerEUtil.Elliptic.InitValue(mean, 1d));
        }

        [TestMethod]
        public void KeplerEllipticIterationKeepsFiniteEstimateAtZeroDerivativeTest() {
            double mean = double.ScaleB(1d, -600);

            Assert.AreEqual(0d, ddouble.KeplerEUtil.Elliptic.TrigonIter(0d, mean, 1d).x);
            PrecisionAssert.IsPlusZero(ddouble.KeplerEUtil.Elliptic.TrigonIter(ddouble.Zero, mean, 1d).x);
        }

        [TestMethod]
        public void KeplerEEllipticTest() {
            for (ddouble e = 0; e < 1; e += 1d / 16) {
                Console.WriteLine(e);

                for (ddouble m = -16; m <= 16; m += 1d / 32) {
                    ddouble x = ddouble.KeplerE(m, e);
                    ddouble y = x - e * ddouble.Sin(x);

                    PrecisionAssert.AlmostEqual(m, y, 1e-30, $"{m},{e}");
                    Assert.IsTrue(ddouble.Abs(m - x) <= 1, $"{m},{e}");
                }

                for (ddouble m = 1d / 64; m > 0; m /= 16) {
                    ddouble x = ddouble.KeplerE(m, e);
                    ddouble y = x - e * ddouble.Sin(x);

                    PrecisionAssert.AlmostEqual(m, y, 1e-30, 1e-120, $"{m},{e}");
                    Assert.IsTrue(ddouble.Abs(m - x) <= 1, $"{m},{e}");
                }
            }

            for (ddouble e = 1d / 32; e > double.ScaleB(1, -128); e /= 2) {
                Console.WriteLine(e);

                for (ddouble m = -16; m <= 16; m += 1d / 32) {
                    ddouble x = ddouble.KeplerE(m, e);
                    ddouble y = x - e * ddouble.Sin(x);

                    PrecisionAssert.AlmostEqual(m, y, 1e-30, $"{m},{e}");
                    Assert.IsTrue(ddouble.Abs(m - x) <= 1, $"{m},{e}");
                }

                for (ddouble m = 1d / 64; m > 0; m /= 16) {
                    ddouble x = ddouble.KeplerE(m, e);
                    ddouble y = x - e * ddouble.Sin(x);

                    PrecisionAssert.AlmostEqual(m, y, 1e-30, 1e-120, $"{m},{e}");
                    Assert.IsTrue(ddouble.Abs(m - x) <= 1, $"{m},{e}");
                }
            }

            for (ddouble e = 31d / 32; e < (ddouble)1 - double.ScaleB(1, -108); e = (e - 1) / 2 + 1) {
                Console.WriteLine(e);

                for (ddouble m = -16; m <= 16; m += 1d / 32) {
                    ddouble x = ddouble.KeplerE(m, e);
                    ddouble y = x - e * ddouble.Sin(x);

                    PrecisionAssert.AlmostEqual(m, y, 1e-30, $"{m},{e}");
                    Assert.IsTrue(ddouble.Abs(m - x) <= 1, $"{m},{e}");
                }

                for (ddouble m = 1d / 64; m > double.ScaleB(1, -72); m /= 2) {
                    ddouble x = ddouble.KeplerE(m, e);
                    ddouble y = x - e * ddouble.Sin(x);

                    if (e < (ddouble)1 - double.ScaleB(1, -18)) {
                        PrecisionAssert.AlmostEqual(m, y, 1e-25, 1e-120, $"{m},{e}"); // x - e sin(x) digits loss
                        Assert.IsTrue(ddouble.Abs(m - x) <= 1, $"{m},{e}");
                    }
                    else if (e < (ddouble)1 - double.ScaleB(1, -36)) {
                        PrecisionAssert.AlmostEqual(m, y, 1e-20, 1e-120, $"{m},{e}"); // x - e sin(x) digits loss
                        Assert.IsTrue(ddouble.Abs(m - x) <= 1, $"{m},{e}");
                    }
                    else {
                        PrecisionAssert.AlmostEqual(m, y, 1e-15, 1e-120, $"{m},{e}"); // x - e sin(x) digits loss
                        Assert.IsTrue(ddouble.Abs(m - x) <= 1, $"{m},{e}");
                    }
                }

                for (ddouble m = double.ScaleB(1, -72); m > 0; m /= 2) {
                    ddouble x1 = ddouble.KeplerE(m, e);
                    ddouble x2 = ddouble.KeplerE(m * 2, e);

                    Assert.IsTrue(x1 >= 0, $"{m},{e}\n{x1}");
                    Assert.IsTrue(x2 >= x1, $"{m},{e}\n{x1}\n{x2}");
                    Assert.IsTrue(ddouble.Abs(m - x1) <= 1, $"{m},{e}\n{x1}");
                }
            }

            {
                ddouble e = 1;

                Console.WriteLine(e);

                for (ddouble m = -16; m <= 16; m += 1d / 32) {
                    ddouble x = ddouble.KeplerE(m, e);
                    ddouble y = x - e * ddouble.Sin(x);

                    PrecisionAssert.AlmostEqual(m, y, 1e-30, $"{m},{e}");
                    Assert.IsTrue(ddouble.Abs(m - x) <= 1, $"{m},{e}");
                }

                for (ddouble m = 1d / 64; m > 0; m /= 2) {
                    ddouble x1 = ddouble.KeplerE(m, e);
                    ddouble x2 = ddouble.KeplerE(m * 2, e);

                    Assert.IsTrue(x1 >= 0, $"{m},{e}\n{x1}");
                    Assert.IsTrue(x2 >= x1, $"{m},{e}\n{x1}\n{x2}");
                    Assert.IsTrue(ddouble.Abs(m - x1) <= 1, $"{m},{e}\n{x1}");
                }
            }

            for (ddouble m = -32; m <= 32; m += 1d / 32) {
                ddouble x = ddouble.KeplerE(m, 0.5, centered: true) + m;
                ddouble y = x - 0.5 * ddouble.Sin(x);

                PrecisionAssert.AlmostEqual(m, y, 1e-30, $"{m},centered");
                Assert.IsTrue(ddouble.Abs(m - x) <= 1, $"{m},centered");
            }
        }

        [TestMethod]
        public void KeplerEHyperbolicTest() {
            for (ddouble e = 17d / 16; e <= 16; e = (e < 2) ? e + 1d / 16 : e * 2) {
                Console.WriteLine(e);

                for (ddouble m = -16; m <= 64; m += 1d / 8) {
                    ddouble x = ddouble.KeplerE(m, e);
                    ddouble y = e * ddouble.Sinh(x) - x;

                    PrecisionAssert.AlmostEqual(m, y, 1e-30, $"{m},{e}");
                }

                for (ddouble m = 128; m <= 16777216; m *= 2) {
                    ddouble x = ddouble.KeplerE(m, e);
                    ddouble y = e * ddouble.Sinh(x) - x;

                    if (ddouble.IsFinite(y)) {
                        PrecisionAssert.AlmostEqual(m, y, 1e-20, $"{m},{e}"); // e sinh(x) - x digits loss
                    }
                    else {
                        PrecisionAssert.IsNotNaN(x, $"{m},{e}");
                    }
                }

                for (ddouble m = 1d / 64; m > 0; m /= 16) {
                    ddouble x = ddouble.KeplerE(m, e);
                    ddouble y = e * ddouble.Sinh(x) - x;

                    PrecisionAssert.AlmostEqual(m, y, 1e-30, 1e-250, $"{m},{e}");
                }
            }

            for (ddouble e = 16; e <= 256; e *= 2) {
                Console.WriteLine(e);

                for (ddouble m = -16; m <= 64; m += 1d / 8) {
                    ddouble x = ddouble.KeplerE(m, e);
                    ddouble y = e * ddouble.Sinh(x) - x;

                    PrecisionAssert.AlmostEqual(m, y, 1e-20, $"{m},{e}");
                }

                for (ddouble m = 128; m <= 16777216; m *= 2) {
                    ddouble x = ddouble.KeplerE(m, e);
                    ddouble y = e * ddouble.Sinh(x) - x;

                    if (ddouble.IsFinite(y)) {
                        PrecisionAssert.AlmostEqual(m, y, 1e-10, $"{m},{e}"); // e sinh(x) - x digits loss
                    }
                    else {
                        PrecisionAssert.IsNotNaN(x, $"{m},{e}");
                    }
                }

                for (ddouble m = 1d / 64; m > 0; m /= 16) {
                    ddouble x = ddouble.KeplerE(m, e);
                    ddouble y = e * ddouble.Sinh(x) - x;

                    PrecisionAssert.AlmostEqual(m, y, 1e-20, 1e-250, $"{m},{e}");
                }
            }

            for (ddouble e = 33d / 32; e > (ddouble)1 + double.ScaleB(1, -108); e = (e - 1) / 2 + 1) {
                Console.WriteLine(e);

                for (ddouble m = -16; m <= 64; m += 1d / 8) {
                    ddouble x = ddouble.KeplerE(m, e);
                    ddouble y = e * ddouble.Sinh(x) - x;

                    PrecisionAssert.AlmostEqual(m, y, 1e-30, $"{m},{e}");
                }

                for (ddouble m = 128; m <= 16777216; m *= 2) {
                    ddouble x = ddouble.KeplerE(m, e);
                    ddouble y = e * ddouble.Sinh(x) - x;

                    if (ddouble.IsFinite(y)) {
                        PrecisionAssert.AlmostEqual(m, y, 1e-20, $"{m},{e}"); // e sinh(x) - x digits loss
                    }
                    else {
                        PrecisionAssert.IsNotNaN(x, $"{m},{e}");
                    }
                }

                for (ddouble m = 1d / 64; m > double.ScaleB(1, -72); m /= 2) {
                    ddouble x = ddouble.KeplerE(m, e);
                    ddouble y = e * ddouble.Sinh(x) - x;

                    if (e > (ddouble)1 + double.ScaleB(1, -18)) {
                        PrecisionAssert.AlmostEqual(m, y, 1e-25, 1e-250, $"{m},{e}"); // e sinh(x) - x digits loss
                    }
                    else if (e > (ddouble)1 + double.ScaleB(1, -36)) {
                        PrecisionAssert.AlmostEqual(m, y, 1e-20, 1e-250, $"{m},{e}"); // e sinh(x) - x digits loss
                    }
                    else {
                        PrecisionAssert.AlmostEqual(m, y, 1e-15, 1e-250, $"{m},{e}"); // e sinh(x) - x digits loss
                    }
                }

                for (ddouble m = double.ScaleB(1, -72); m > 0; m /= 2) {
                    ddouble x1 = ddouble.KeplerE(m, e);
                    ddouble x2 = ddouble.KeplerE(m * 2, e);

                    Assert.IsTrue(x1 >= 0, $"{m},{e}\n{x1}");
                    Assert.IsTrue(x2 >= x1, $"{m},{e}\n{x1}\n{x2}");
                    Assert.IsTrue(ddouble.Abs(m - x1) <= 1, $"{m},{e}\n{x1}");
                }
            }

            {
                ddouble e = 1 + ddouble.Ldexp(1, -108);

                Console.WriteLine(e);

                for (ddouble m = -16; m <= 16; m += 1d / 32) {
                    ddouble x = ddouble.KeplerE(m, e);
                    ddouble y = e * ddouble.Sinh(x) - x;

                    PrecisionAssert.AlmostEqual(m, y, 1e-30, $"{m},{e}");
                }

                for (ddouble m = 1d / 64; m > 0; m /= 2) {
                    ddouble x1 = ddouble.KeplerE(m, e);
                    ddouble x2 = ddouble.KeplerE(m * 2, e);

                    Assert.IsTrue(x1 >= 0, $"{m},{e}\n{x1}");
                    Assert.IsTrue(x2 >= x1, $"{m},{e}\n{x1}\n{x2}");
                    Assert.IsTrue(ddouble.Abs(m - x1) <= 1, $"{m},{e}\n{x1}");
                }
            }

            for (ddouble m = -32; m <= 32; m += 1d / 32) {
                ddouble x = ddouble.KeplerE(m, 2, centered: true) + m;
                ddouble y = 2 * ddouble.Sinh(x) - x;

                PrecisionAssert.AlmostEqual(m, y, 1e-30, $"{m},centered");
            }
        }

        [TestMethod]
        public void KeplerEAbnormalTest() {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _ = ddouble.KeplerE(1, 257));

            PrecisionAssert.IsNaN(ddouble.KeplerE(ddouble.NaN, 0));
            PrecisionAssert.IsNaN(ddouble.KeplerE(1, -1));
            PrecisionAssert.IsNaN(ddouble.KeplerE(1, ddouble.NaN));
            PrecisionAssert.IsNaN(ddouble.KeplerE(1, ddouble.PositiveInfinity));
        }

        [TestMethod]
        [DataRow(0.5d, double.NaN)]
        [DataRow(1d, double.NaN)]
        [DataRow(2d, double.NegativeInfinity)]
        public void KeplerEAtInfiniteAnomalyTest(double eccentricity, double expected_centered) {
            PrecisionAssert.IsPositiveInfinity(ddouble.KeplerE(ddouble.PositiveInfinity, eccentricity));
            PrecisionAssert.IsNegativeInfinity(ddouble.KeplerE(ddouble.NegativeInfinity, eccentricity));
            Assert.AreEqual((ddouble)expected_centered, ddouble.KeplerE(ddouble.PositiveInfinity, eccentricity, centered: true));
            Assert.AreEqual((ddouble)(-expected_centered), ddouble.KeplerE(ddouble.NegativeInfinity, eccentricity, centered: true));
        }
    }
}
