using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PrecisionTestTools;
using System;
using System.Collections.Generic;

namespace DoubleDoubleTest.DDouble {
    [TestClass]
    public class BetaFunctionTests {
        readonly ddouble[] tests_ab = new ddouble[] {
            1d / 64, 1d / 32, 1d / 16, 1d / 8, 1d / 4, 1d / 2, 1,
            3d / 2, 2, 9d / 4, 5d / 2, 11d / 4, 3,
            4, 7.5, 7.75, 8, 15.5, 15.75, 16, 31.5, 31.75,
            32, 63.5, 63.75, 64, 127.5, 127.75, 128
        };

        [TestMethod]
        public void BetaTest() {
            foreach (ddouble b in tests_ab) {
                foreach (ddouble a in tests_ab) {
                    Console.WriteLine($"{a},{b}");

                    ddouble f = ddouble.Beta(a, b);
                    ddouble g = ddouble.Beta(a + 1, b);
                    ddouble h = ddouble.Beta(a, b + 1);

                    PrecisionAssert.AlmostEqual(a * h, b * g, 8e-29);
                    PrecisionAssert.AlmostEqual(f, g + h, 8e-29);
                }

                PrecisionAssert.AlmostEqual(1d / b, ddouble.Beta(b, 1), 8e-29);
                PrecisionAssert.AlmostEqual(1d / b, ddouble.Beta(1, b), 8e-29);
            }

            PrecisionAssert.IsNaN(ddouble.Beta(0, 1));
            PrecisionAssert.IsNaN(ddouble.Beta(1, 0));
        }

        [TestMethod]
        public void IncompleteBetaTest() {

            foreach (ddouble b in tests_ab) {
                foreach (ddouble a in tests_ab) {
                    for (ddouble x = 0; x <= 1; x += 1d / 8) {
                        Console.WriteLine($"{x},{a},{b}");

                        ddouble f = ddouble.IncompleteBeta(x, a, b);
                        ddouble g = ddouble.IncompleteBeta(x, a + 1, b);
                        ddouble h = ddouble.IncompleteBeta(x, a, b + 1);

                        ddouble p = ddouble.Pow(x, a) * ddouble.Pow(1d - x, b);

                        PrecisionAssert.AlmostEqual(g, (a * f - p) / (a + b), 8e-29, $"beta({x},{a},{b})");
                        PrecisionAssert.AlmostEqual(h, (b * f + p) / (a + b), 8e-29, $"beta({x},{a},{b})");
                    }
                }
            }

            foreach (ddouble a in tests_ab) {
                for (ddouble x = 1d / 16; x <= 1; x += 1d / 16) {
                    Console.WriteLine($"{x},{a}");

                    ddouble v = ddouble.Pow(x, a) / a;
                    ddouble y = ddouble.IncompleteBeta(x, a, 1);

                    ddouble err = ddouble.Abs(v / y - 1);

                    Console.WriteLine(err);

                    PrecisionAssert.AlmostEqual(v, y, 8e-29, $"beta({x},{a},1)");
                }
            }

            foreach (ddouble b in tests_ab) {
                for (ddouble x = 1d / 16; x <= 1; x += 1d / 16) {
                    Console.WriteLine($"{x},{b}");

                    ddouble v = (1 - ddouble.Pow(1 - x, b)) / b;
                    ddouble y = ddouble.IncompleteBeta(x, 1, b);

                    ddouble err = ddouble.Abs(v / y - 1);
                    Console.WriteLine(err);

                    PrecisionAssert.AlmostEqual(v, y, 8e-29, $"beta({x},1,{b})");
                }
            }

            PrecisionAssert.AlmostEqual(
                "0.0107206939812333955315378535295139067594857737069262075239118707",
                ddouble.IncompleteBeta(1 / 8d, 15 / 8d, 35 / 32d), 1e-30);

            for (ddouble ab = 500; ab <= 512; ab += 0.125) {
                ddouble v = ddouble.IncompleteBeta(0.5, ab, ab);

                Console.WriteLine(v);
                PrecisionAssert.IsFinite(v);
            }

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _ = ddouble.IncompleteBeta(0.5, 513, 513));

            PrecisionAssert.IsNaN(ddouble.IncompleteBeta(-0.1, 1, 1));
            PrecisionAssert.IsNaN(ddouble.IncompleteBeta(1.1, 1, 1));
            PrecisionAssert.IsNaN(ddouble.IncompleteBeta(0.5, 0, 1));
            PrecisionAssert.IsNaN(ddouble.IncompleteBeta(0.5, 1, 0));
        }

        [TestMethod]
        public void LogBetaTest() {
            foreach (ddouble b in tests_ab) {
                foreach (ddouble a in tests_ab) {
                    ddouble expected = ddouble.Log(ddouble.Beta(a, b));
                    ddouble actual = ddouble.LogBeta(a, b);

                    PrecisionAssert.AlmostEqual(expected, actual, 2e-29, $"{a}, {b}");
                }
            }

            PrecisionAssert.IsNaN(ddouble.LogBeta(0, 1));
            PrecisionAssert.IsNaN(ddouble.LogBeta(1, 0));
        }

        [TestMethod]
        public void LogBetaRejectsInfiniteShapeTest() {
            foreach (double shape in new[] { 0.5d, 1d, 2d }) {
                PrecisionAssert.IsNaN(ddouble.LogBeta(double.PositiveInfinity, shape));
                PrecisionAssert.IsNaN(ddouble.LogBeta(shape, double.PositiveInfinity));
                PrecisionAssert.IsNaN(ddouble.Beta(double.PositiveInfinity, shape));
                PrecisionAssert.IsNaN(ddouble.Beta(shape, double.PositiveInfinity));
            }
        }

        [TestMethod]
        public void IncompleteBetaRegularizedTest() {
            foreach (ddouble b in tests_ab) {
                foreach (ddouble a in tests_ab) {
                    for (ddouble x = 0; x <= 1; x += 0.125) {
                        ddouble expected = ddouble.IncompleteBeta(x, a, b) / ddouble.Beta(a, b);
                        ddouble actual = ddouble.IncompleteBetaRegularized(x, a, b);

                        PrecisionAssert.AlmostEqual(expected, actual, 2e-29, $"{x},{a},{b}");
                    }
                }
            }

            for (ddouble ab = 4000; ab <= 4096; ab += 0.5) {
                ddouble v = ddouble.IncompleteBetaRegularized(0.5, ab, ab);

                Console.WriteLine(v);
                PrecisionAssert.IsFinite(v);
            }

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _ = ddouble.IncompleteBetaRegularized(0.5, 8193, 8193));

            PrecisionAssert.IsNaN(ddouble.IncompleteBetaRegularized(-0.1, 1, 1));
            PrecisionAssert.IsNaN(ddouble.IncompleteBetaRegularized(1.1, 1, 1));
            PrecisionAssert.IsNaN(ddouble.IncompleteBetaRegularized(0.5, 0, 1));
            PrecisionAssert.IsNaN(ddouble.IncompleteBetaRegularized(0.5, 1, 0));
        }

        [TestMethod]
        [DataRow(-2)]
        [DataRow(-120)]
        [DataRow(-300)]
        [DataRow(-600)]
        [DataRow(-1000)]
        public void InverseIncompleteBetaSmallProbabilityTest(int exponent) {
            ddouble probability = double.ScaleB(1d, exponent);
            ddouble expected_21 = ddouble.Sqrt(probability);
            ddouble expected_12 = probability / (1d + ddouble.Sqrt(1d - probability));

            PrecisionAssert.AlmostEqual(expected_21, ddouble.InverseIncompleteBeta(probability, 2d, 1d), 2e-29);
            PrecisionAssert.AlmostEqual(expected_12, ddouble.InverseIncompleteBeta(probability, 1d, 2d), 2e-29);
        }

        [TestMethod]
        [DataRow(128)]
        [DataRow(180)]
        public void BetaWithHighlyUnequalShapesTest(int exponent) {
            ddouble a = double.ScaleB(1d, exponent);
            foreach (int b in new int[] { 1, 2, 3 }) {
                ddouble expected = ddouble.Factorial[b - 1];
                for (int k = 0; k < b; k++) {
                    expected /= a + k;
                }

                PrecisionAssert.AlmostEqual(expected, ddouble.Beta(a, b), 2e-29);
                PrecisionAssert.AlmostEqual(expected, ddouble.Beta(b, a), 2e-29);
                PrecisionAssert.AlmostEqual(ddouble.Log(expected), ddouble.LogBeta(a, b), 2e-29);
            }

            ddouble quantile = ddouble.InverseIncompleteBeta(0.5d, a, 1d);
            // The complement occupies the single low binary64 component of the quantile.
            PrecisionAssert.AlmostEqual(ddouble.Ln2, (1d - quantile) * a, 2e-16);
            PrecisionAssert.AlmostEqual(0.5d, ddouble.IncompleteBetaRegularized(quantile, a, 1d), 2e-16);
        }

        [TestMethod]
        [DataRow(-100)]
        [DataRow(-300)]
        [DataRow(-1000)]
        public void InverseIncompleteBetaGeneralShapeExtremeTailsTest(int exponent) {
            ddouble p = double.ScaleB(1d, exponent);
            ddouble lower = ddouble.InverseIncompleteBeta(p, 2d, 3d);
            ddouble complement = 1d - ddouble.InverseIncompleteBeta(1d - p, 3d, 2d);
            // I_x(2,3) = x^2(6 - 8x + 3x^2).
            int scale = -exponent / 2;
            ddouble lower_scaled = ddouble.Ldexp(lower, scale), upper_scaled = ddouble.Ldexp(complement, scale);
            PrecisionAssert.AlmostEqual(1d, lower_scaled * lower_scaled * (6d + lower * (-8d + 3d * lower)), 3e-29);
            PrecisionAssert.AlmostEqual(1d, upper_scaled * upper_scaled * (6d + complement * (-8d + 3d * complement)), 3e-16);
        }

        [TestMethod]
        [DataRow(-537, 2)]
        [DataRow(-538, 1)]
        [DataRow(-539, 0)]
        [DataRow(-540, 0)]
        [DataRow(-541, 0)]
        public void InverseIncompleteBetaArcsineAtSubnormalLimitTest(int exponent, int expected_units) {
            ddouble p = double.ScaleB(1d, exponent);
            ddouble expected = expected_units * double.Epsilon;

            // The arcsine quantile is sin(pi*p/2)^2. Here (pi*p/2)^2 suffices to round to binary64 subnormal units.
            ddouble lower = ddouble.InverseIncompleteBeta(p, 0.5d, 0.5d);
            Assert.AreEqual(expected, lower);
            Assert.IsFalse(ddouble.IsNegative(lower));
            Assert.AreEqual(1d - expected, ddouble.InverseIncompleteBeta(1d - p, 0.5d, 0.5d));
        }

        [TestMethod]
        [DataRow(-2)]
        [DataRow(-64)]
        [DataRow(-120)]
        public void InverseIncompleteBetaUpperTailTest(int exponent) {
            ddouble tail = double.ScaleB(1d, exponent);
            ddouble complement = 1d - ddouble.InverseIncompleteBeta(1d - tail, 1d, 2d);

            PrecisionAssert.AlmostEqual(ddouble.Sqrt(tail), complement, 2e-29);
        }

        [TestMethod]
        [DataRow(-300)]
        [DataRow(-1000)]
        public void InverseIncompleteBetaExtremeUpperTailStaysInsideDomainTest(int exponent) {
            ddouble tail = double.ScaleB(1d, exponent);
            ddouble value = ddouble.InverseIncompleteBeta(1d - tail, 1d, 2d);

            Assert.IsTrue(value > 0d && value < 1d);
            PrecisionAssert.AlmostEqual(ddouble.Sqrt(tail), 1d - value, 2e-29);
        }

        [TestMethod]
        [DataRow(-16)]
        [DataRow(-160)]
        public void IncompleteBetaRegularizedSmallShapeTest(int exponent) {
            ddouble b = double.ScaleB(1d, exponent);
            ddouble expected = -ddouble.Expm1(-b * ddouble.Ln2); // 1 - (1 - x)^b at x = 1/2

            PrecisionAssert.AlmostEqual(expected, ddouble.IncompleteBetaRegularized(0.5d, 1d, b), 2e-29);
        }

        [TestMethod]
        public void InverseIncompleteBetaTest() {
            List<ddouble> xs = new();

            xs.Add(0.5);
            for (ddouble x = 0.25; x > ddouble.Ldexp(1, -100); x = (x > 0.125) ? x / 2 : (x > 0.03125) ? x / 4 : x / 8) {
                xs.Add(x);

                if (x >= 1d / 1024) {
                    xs.Add(1d - x);
                }
            }
            xs.Sort();

            foreach (ddouble b in new ddouble[] { 1d / 4, 1d / 2, 1, 2, 3, 4, 6, 8, 12, 16, 24, 32, 64, 128 }) {
                foreach (ddouble a in new ddouble[] { 1d / 4, 1d / 2, 1, 2, 3, 4, 6, 8, 12, 16, 24, 32, 64, 128 }) {
                    foreach (ddouble x in xs) {
                        ddouble y = ddouble.InverseIncompleteBeta(x, a, b);
                        ddouble z = ddouble.IncompleteBetaRegularized(y, a, b);

                        Console.WriteLine($"{a},{b},{x},{y},{z}");

                        if (ddouble.Log2(a / b) > 6) {
                            continue;
                        }

                        PrecisionAssert.AlmostEqual(x, z, 2e-25, $"{a},{b},{x}");
                    }
                }
            }

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _ = ddouble.InverseIncompleteBeta(0.5, 8193, 8193));

            PrecisionAssert.IsNaN(ddouble.InverseIncompleteBeta(-0.1, 1, 1));
            PrecisionAssert.IsNaN(ddouble.InverseIncompleteBeta(1.1, 1, 1));
            PrecisionAssert.IsNaN(ddouble.InverseIncompleteBeta(0.5, 0, 1));
            PrecisionAssert.IsNaN(ddouble.InverseIncompleteBeta(0.5, 1, 0));
            PrecisionAssert.IsPlusZero(ddouble.InverseIncompleteBeta(0, 1, 1));
            PrecisionAssert.AreEqual(1, ddouble.InverseIncompleteBeta(1, 1, 1));
        }
    }
}
