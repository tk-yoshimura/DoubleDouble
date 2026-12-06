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
            //TODO CHECK At e = 1 and m = 2^-1020 the result is about 2.47e-106. The cubic limit
            // Cbrt(6 * m) gives about 8.11e-103.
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
        }

        [TestMethod]
        [DataRow(-20, -120)]
        [DataRow(-30, -500)]
        [DataRow(-100, -500)]
        public void KeplerEInLinearRegimeNearUnitEccentricityTest(int eccentricityExponent, int meanExponent) {
            ddouble offset = double.ScaleB(1d, eccentricityExponent), mean = double.ScaleB(1d, meanExponent);
            ddouble expected = double.ScaleB(1d, meanExponent - eccentricityExponent);

            // The term |e - 1| * x dominates the cubic term at these inputs.
            PrecisionAssert.AlmostEqual(expected, ddouble.KeplerE(mean, 1d - offset), 2e-29);
            PrecisionAssert.AlmostEqual(expected, ddouble.KeplerE(mean, 1d + offset), 2e-29);
            //TODO CHECK For e = 1 +/- 2^-340 and m = 2^-1000 the result is of order 1e-100. The linear term gives x = 2^-660.
        }

        [TestMethod]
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
        public void KeplerHyperbolicAtMaximumMeanAnomalyWithOverflowingCorrectionTest() {
            const double eccentricity = 1.25d;
            ddouble mean = double.MaxValue;
            ddouble expected = ddouble.Log(mean) + ddouble.Ln2 - ddouble.Log(eccentricity);
            ddouble result = ddouble.KeplerE(mean, eccentricity);

            PrecisionAssert.AlmostEqual(expected, result, 2e-16);
            //TODO CHECK Near double.MaxValue at e = 1.25 the solver keeps the binary64 estimate. The relative error is about 9.3e-18.
        }

        [TestMethod]
        public void KeplerHyperbolicIterationKeepsFiniteEstimateOnOverflowTest() {
            const double start = 711d, mean = double.MaxValue, eccentricity = 1.25d;

            Assert.AreEqual(start, ddouble.KeplerEUtil.Hyperbolic.HyperbolicIter(start, mean, eccentricity).x);
            Assert.AreEqual((ddouble)start, ddouble.KeplerEUtil.Hyperbolic.HyperbolicIter((ddouble)start, mean, eccentricity).x);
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
            PrecisionAssert.IsPositiveInfinity(ddouble.KeplerE(ddouble.PositiveInfinity, 0.5, centered: false));
            PrecisionAssert.IsNaN(ddouble.KeplerE(ddouble.PositiveInfinity, 0.5, centered: true));
            PrecisionAssert.IsPositiveInfinity(ddouble.KeplerE(ddouble.PositiveInfinity, 2, centered: false));
            //TODO CHECK A centered hyperbolic solve at m = +Infinity returns +Infinity. For finite m,
            // the centered result E - m tends to -Infinity as m grows.
        }
    }
}
