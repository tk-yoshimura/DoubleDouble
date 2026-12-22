using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PrecisionTestTools;
using System;
using System.Reflection;

namespace DoubleDoubleTest.DDouble {
    [TestClass]
    public class ArithmeticTests {
        [TestMethod]
        public void AddTest() {
            foreach (int n in new int[] { 7, 13, 17 }) {
                ddouble u = ddouble.Rcp(n);
                double v = 1d / n;

                ddouble su = 0;
                double sv = 0;

                for (int i = 0; i < n * 100; i++) {
                    su += u;
                    sv += v;

                    Assert.IsTrue(ddouble.IsRegulared(su));
                }

                Assert.IsLessThanOrEqualTo(double.Abs(100 - sv), double.Abs(100 - (double)su));
                PrecisionAssert.AreEqual(100, su, 2e-28);
            }

            Assert.IsTrue(ddouble.IsInfinity(ddouble.PositiveInfinity + ddouble.PositiveInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.PositiveInfinity + ddouble.NegativeInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NegativeInfinity + ddouble.PositiveInfinity));
            Assert.IsTrue(ddouble.IsInfinity(ddouble.NegativeInfinity + ddouble.NegativeInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.PositiveInfinity + ddouble.NaN));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NegativeInfinity + ddouble.NaN));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NaN + ddouble.PositiveInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NaN + ddouble.NegativeInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NaN + ddouble.NaN));

            Assert.IsTrue(ddouble.IsPositiveInfinity(ddouble.MaxValue + ddouble.MaxValue));
            Assert.IsTrue(ddouble.IsNegativeInfinity(ddouble.MinValue + ddouble.MinValue));
            Assert.IsTrue(ddouble.IsZero(ddouble.MinValue + ddouble.MaxValue));
            Assert.IsTrue(ddouble.IsZero(ddouble.MaxValue + ddouble.MinValue));

            Assert.IsTrue(ddouble.IsPositiveInfinity(ddouble.MaxValue + ddouble.MaxValue));
            Assert.IsTrue(ddouble.IsNegativeInfinity(ddouble.MinValue + ddouble.MinValue));
            Assert.IsTrue(ddouble.IsZero(ddouble.MinValue + ddouble.MaxValue));
            Assert.IsTrue(ddouble.IsZero(ddouble.MaxValue + ddouble.MinValue));

            Assert.IsTrue(ddouble.IsInfinity(ddouble.PositiveInfinity + double.PositiveInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.PositiveInfinity + double.NegativeInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NegativeInfinity + double.PositiveInfinity));
            Assert.IsTrue(ddouble.IsInfinity(ddouble.NegativeInfinity + double.NegativeInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.PositiveInfinity + double.NaN));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NegativeInfinity + double.NaN));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NaN + double.PositiveInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NaN + double.NegativeInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NaN + double.NaN));

            Assert.IsTrue(ddouble.IsPositiveInfinity(ddouble.MaxValue + double.MaxValue));
            Assert.IsTrue(ddouble.IsNegativeInfinity(ddouble.MinValue + double.MinValue));

            Assert.IsTrue(ddouble.IsPositiveInfinity(ddouble.MaxValue + double.MaxValue));
            Assert.IsTrue(ddouble.IsNegativeInfinity(ddouble.MinValue + double.MinValue));

            Assert.IsTrue(ddouble.IsInfinity(double.PositiveInfinity + ddouble.PositiveInfinity));
            Assert.IsTrue(ddouble.IsNaN(double.PositiveInfinity + ddouble.NegativeInfinity));
            Assert.IsTrue(ddouble.IsNaN(double.NegativeInfinity + ddouble.PositiveInfinity));
            Assert.IsTrue(ddouble.IsInfinity(double.NegativeInfinity + ddouble.NegativeInfinity));
            Assert.IsTrue(ddouble.IsNaN(double.PositiveInfinity + ddouble.NaN));
            Assert.IsTrue(ddouble.IsNaN(double.NegativeInfinity + ddouble.NaN));
            Assert.IsTrue(ddouble.IsNaN(double.NaN + ddouble.PositiveInfinity));
            Assert.IsTrue(ddouble.IsNaN(double.NaN + ddouble.NegativeInfinity));
            Assert.IsTrue(ddouble.IsNaN(double.NaN + ddouble.NaN));

            Assert.IsTrue(ddouble.IsPositiveInfinity(double.MaxValue + ddouble.MaxValue));
            Assert.IsTrue(ddouble.IsNegativeInfinity(double.MinValue + ddouble.MinValue));

            Assert.IsTrue(ddouble.IsPositiveInfinity(double.MaxValue + ddouble.MaxValue));
            Assert.IsTrue(ddouble.IsNegativeInfinity(double.MinValue + ddouble.MinValue));

            Assert.AreEqual(double.CopySign(1, 0d + double.NegativeZero), ddouble.CopySign(1, ddouble.PlusZero + ddouble.MinusZero));
            Assert.AreEqual(double.CopySign(1, double.NegativeZero + 0d), ddouble.CopySign(1, ddouble.MinusZero + ddouble.PlusZero));
            Assert.AreEqual(double.CopySign(1, double.NegativeZero + double.NegativeZero), ddouble.CopySign(1, ddouble.MinusZero + ddouble.MinusZero));

            Assert.IsTrue(ddouble.IsInfinity(ddouble.MaxValue + ddouble.Ldexp(ddouble.MaxValue, -100)));
            Assert.IsTrue(ddouble.IsRegulared(ddouble.MaxValue + ddouble.Ldexp(ddouble.MaxValue, -100)));

            Assert.IsTrue(ddouble.IsInfinity(ddouble.MinValue + -ddouble.Ldexp(ddouble.MaxValue, -100)));
            Assert.IsTrue(ddouble.IsRegulared(ddouble.MinValue + -ddouble.Ldexp(ddouble.MaxValue, -100)));

            Assert.IsTrue(ddouble.IsFinite(ddouble.MaxValue + -ddouble.Ldexp(ddouble.MaxValue, -100)));
            Assert.IsTrue(ddouble.IsRegulared(ddouble.MaxValue + -ddouble.Ldexp(ddouble.MaxValue, -100)));
            Assert.IsTrue(double.MaxValue < (ddouble.MaxValue + -ddouble.Ldexp(ddouble.MaxValue, -100)));
            Assert.IsTrue(ddouble.MaxValue > (ddouble.MaxValue + -ddouble.Ldexp(ddouble.MaxValue, -100)));

            Assert.IsTrue(ddouble.IsFinite(ddouble.MinValue + ddouble.Ldexp(ddouble.MaxValue, -100)));
            Assert.IsTrue(ddouble.IsRegulared(ddouble.MinValue + ddouble.Ldexp(ddouble.MaxValue, -100)));
            Assert.IsTrue(double.MinValue > (ddouble.MinValue + ddouble.Ldexp(ddouble.MaxValue, -100)));
            Assert.IsTrue(ddouble.MinValue < (ddouble.MinValue + ddouble.Ldexp(ddouble.MaxValue, -100)));

            foreach (ddouble x in new ddouble[] { long.MinValue, int.MinValue, -10, 1, ddouble.Pi, 65535, 65536, 65537, int.MaxValue, long.MaxValue }) {
                foreach (int y in new int[] { int.MinValue, int.MinValue + 1, -65535, -32, 0, 1, 32, 65535, int.MaxValue - 1, int.MaxValue }) {
                    Assert.AreEqual(x + (ddouble)y, x + y);
                    Assert.AreEqual((ddouble)y + x, y + x);
                }
            }

            foreach (ddouble x in new ddouble[] { long.MinValue, int.MinValue, -10, 1, ddouble.Pi, 65535, 65536, 65537, int.MaxValue, long.MaxValue }) {
                foreach (uint y in new uint[] { 0u, 1u, 32u, 65535u, uint.MaxValue - 1, uint.MaxValue }) {
                    Assert.AreEqual(x + (ddouble)y, x + y);
                    Assert.AreEqual((ddouble)y + x, y + x);
                }
            }

            foreach (ddouble x in new ddouble[] { long.MinValue, int.MinValue, -10, 1, ddouble.Pi, 65535, 65536, 65537, int.MaxValue, long.MaxValue }) {
                foreach (long y in new long[] { long.MinValue, long.MinValue + 1, int.MinValue + 1, -65535, -32, 0, 1, 32, 65535, int.MaxValue - 1, int.MaxValue, long.MaxValue - 1, long.MaxValue }) {
                    Assert.AreEqual(x + (ddouble)y, x + y);
                    Assert.AreEqual((ddouble)y + x, y + x);
                }
            }

            foreach (ddouble x in new ddouble[] { long.MinValue, int.MinValue, -10, 1, ddouble.Pi, 65535, 65536, 65537, int.MaxValue, long.MaxValue }) {
                foreach (ulong y in new ulong[] { 0uL, 1uL, 32uL, 65535uL, uint.MaxValue - 1, uint.MaxValue, ulong.MaxValue - 1, ulong.MaxValue }) {
                    Assert.AreEqual(x + (ddouble)y, x + y);
                    Assert.AreEqual((ddouble)y + x, y + x);
                }
            }

            foreach (ddouble x in new ddouble[] { long.MinValue, int.MinValue, -10, 1, ddouble.Pi, 65535, 65536, 65537, int.MaxValue, long.MaxValue }) {
                foreach (double y in new double[] { int.MinValue, int.MinValue + 1, -65535, -32, 0, 1, 32, 65535, int.MaxValue - 1, int.MaxValue }) {
                    Assert.AreEqual(x + (ddouble)y, x + y);
                    Assert.AreEqual((ddouble)y + x, y + x);
                }
            }

            Assert.AreEqual((ddouble)1, +(ddouble)1);
        }

        [TestMethod]
        public void SubTest() {
            foreach (int n in new int[] { 7, 13, 17 }) {
                ddouble u = ddouble.Rcp(n);
                double v = 1d / n;

                ddouble su = 0;
                double sv = 0;

                for (int i = 0; i < n * 100; i++) {
                    su -= u;
                    sv -= v;

                    Assert.IsTrue(ddouble.IsRegulared(su));
                }

                Assert.IsLessThanOrEqualTo(double.Abs(-100 - sv), double.Abs(-100 - (double)su));
                PrecisionAssert.AreEqual(-100, su, 2e-28);
            }

            Assert.IsTrue(ddouble.IsNaN(ddouble.PositiveInfinity - ddouble.PositiveInfinity));
            Assert.IsTrue(ddouble.IsInfinity(ddouble.PositiveInfinity - ddouble.NegativeInfinity));
            Assert.IsTrue(ddouble.IsInfinity(ddouble.NegativeInfinity - ddouble.PositiveInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NegativeInfinity - ddouble.NegativeInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.PositiveInfinity - ddouble.NaN));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NegativeInfinity - ddouble.NaN));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NaN - ddouble.PositiveInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NaN - ddouble.NegativeInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NaN - ddouble.NaN));

            Assert.IsTrue(ddouble.IsZero(ddouble.MaxValue - ddouble.MaxValue));
            Assert.IsTrue(ddouble.IsZero(ddouble.MinValue - ddouble.MinValue));
            Assert.IsTrue(ddouble.IsNegativeInfinity(ddouble.MinValue - ddouble.MaxValue));
            Assert.IsTrue(ddouble.IsPositiveInfinity(ddouble.MaxValue - ddouble.MinValue));

            Assert.IsTrue(ddouble.IsNaN(ddouble.PositiveInfinity - double.PositiveInfinity));
            Assert.IsTrue(ddouble.IsInfinity(ddouble.PositiveInfinity - double.NegativeInfinity));
            Assert.IsTrue(ddouble.IsInfinity(ddouble.NegativeInfinity - double.PositiveInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NegativeInfinity - double.NegativeInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.PositiveInfinity - double.NaN));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NegativeInfinity - double.NaN));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NaN - double.PositiveInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NaN - double.NegativeInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NaN - double.NaN));

            Assert.IsTrue(ddouble.IsNegativeInfinity(ddouble.MinValue - double.MaxValue));
            Assert.IsTrue(ddouble.IsPositiveInfinity(ddouble.MaxValue - double.MinValue));

            Assert.IsTrue(ddouble.IsNaN(double.PositiveInfinity - ddouble.PositiveInfinity));
            Assert.IsTrue(ddouble.IsInfinity(double.PositiveInfinity - ddouble.NegativeInfinity));
            Assert.IsTrue(ddouble.IsInfinity(double.NegativeInfinity - ddouble.PositiveInfinity));
            Assert.IsTrue(ddouble.IsNaN(double.NegativeInfinity - ddouble.NegativeInfinity));
            Assert.IsTrue(ddouble.IsNaN(double.PositiveInfinity - ddouble.NaN));
            Assert.IsTrue(ddouble.IsNaN(double.NegativeInfinity - ddouble.NaN));
            Assert.IsTrue(ddouble.IsNaN(double.NaN - ddouble.PositiveInfinity));
            Assert.IsTrue(ddouble.IsNaN(double.NaN - ddouble.NegativeInfinity));
            Assert.IsTrue(ddouble.IsNaN(double.NaN - ddouble.NaN));

            Assert.IsTrue(ddouble.IsNegativeInfinity(double.MinValue - ddouble.MaxValue));
            Assert.IsTrue(ddouble.IsPositiveInfinity(double.MaxValue - ddouble.MinValue));

            Assert.AreEqual(double.CopySign(1, 0d - double.NegativeZero), ddouble.CopySign(1, ddouble.PlusZero - ddouble.MinusZero));
            Assert.AreEqual(double.CopySign(1, double.NegativeZero - 0d), ddouble.CopySign(1, ddouble.MinusZero - ddouble.PlusZero));
            Assert.AreEqual(double.CopySign(1, double.NegativeZero - double.NegativeZero), ddouble.CopySign(1, ddouble.MinusZero - ddouble.MinusZero));

            Assert.IsTrue(ddouble.IsInfinity(ddouble.MaxValue - -ddouble.Ldexp(ddouble.MaxValue, -100)));
            Assert.IsTrue(ddouble.IsRegulared(ddouble.MaxValue - -ddouble.Ldexp(ddouble.MaxValue, -100)));

            Assert.IsTrue(ddouble.IsInfinity(ddouble.MinValue - ddouble.Ldexp(ddouble.MaxValue, -100)));
            Assert.IsTrue(ddouble.IsRegulared(ddouble.MinValue - ddouble.Ldexp(ddouble.MaxValue, -100)));

            Assert.IsTrue(ddouble.IsFinite(ddouble.MaxValue - ddouble.Ldexp(ddouble.MaxValue, -100)));
            Assert.IsTrue(ddouble.IsRegulared(ddouble.MaxValue - ddouble.Ldexp(ddouble.MaxValue, -100)));
            Assert.IsTrue(double.MaxValue < (ddouble.MaxValue - ddouble.Ldexp(ddouble.MaxValue, -100)));
            Assert.IsTrue(ddouble.MaxValue > (ddouble.MaxValue - ddouble.Ldexp(ddouble.MaxValue, -100)));

            Assert.IsTrue(ddouble.IsFinite(ddouble.MinValue - -ddouble.Ldexp(ddouble.MaxValue, -100)));
            Assert.IsTrue(ddouble.IsRegulared(ddouble.MinValue - -ddouble.Ldexp(ddouble.MaxValue, -100)));
            Assert.IsTrue(double.MinValue > (ddouble.MinValue - -ddouble.Ldexp(ddouble.MaxValue, -100)));
            Assert.IsTrue(ddouble.MinValue < (ddouble.MinValue - -ddouble.Ldexp(ddouble.MaxValue, -100)));

            foreach (ddouble x in new ddouble[] { long.MinValue, int.MinValue, -10, 1, ddouble.Pi, 65535, 65536, 65537, int.MaxValue, long.MaxValue }) {
                foreach (int y in new int[] { int.MinValue, int.MinValue + 1, -65535, -32, 0, 1, 32, 65535, int.MaxValue - 1, int.MaxValue }) {
                    Assert.AreEqual(x - (ddouble)y, x - y);
                    Assert.AreEqual((ddouble)y - x, y - x);
                }
            }

            foreach (ddouble x in new ddouble[] { long.MinValue, int.MinValue, -10, 1, ddouble.Pi, 65535, 65536, 65537, int.MaxValue, long.MaxValue }) {
                foreach (uint y in new uint[] { 0u, 1u, 32u, 65535u, uint.MaxValue - 1, uint.MaxValue }) {
                    Assert.AreEqual(x - (ddouble)y, x - y);
                    Assert.AreEqual((ddouble)y - x, y - x);
                }
            }

            foreach (ddouble x in new ddouble[] { long.MinValue, int.MinValue, -10, 1, ddouble.Pi, 65535, 65536, 65537, int.MaxValue, long.MaxValue }) {
                foreach (long y in new long[] { long.MinValue, long.MinValue + 1, int.MinValue + 1, -65535, -32, 0, 1, 32, 65535, int.MaxValue - 1, int.MaxValue, long.MaxValue - 1, long.MaxValue }) {
                    Assert.AreEqual(x - (ddouble)y, x - y);
                    Assert.AreEqual((ddouble)y - x, y - x);
                }
            }

            foreach (ddouble x in new ddouble[] { long.MinValue, int.MinValue, -10, 1, ddouble.Pi, 65535, 65536, 65537, int.MaxValue, long.MaxValue }) {
                foreach (ulong y in new ulong[] { 0uL, 1uL, 32uL, 65535uL, uint.MaxValue - 1, uint.MaxValue, ulong.MaxValue - 1, ulong.MaxValue }) {
                    Assert.AreEqual(x - (ddouble)y, x - y);
                    Assert.AreEqual((ddouble)y - x, y - x);
                }
            }

            foreach (ddouble x in new ddouble[] { long.MinValue, int.MinValue, -10, 1, ddouble.Pi, 65535, 65536, 65537, int.MaxValue, long.MaxValue }) {
                foreach (double y in new double[] { int.MinValue, int.MinValue + 1, -65535, -32, 0, 1, 32, 65535, int.MaxValue - 1, int.MaxValue }) {
                    Assert.AreEqual(x - (ddouble)y, x - y);
                    Assert.AreEqual((ddouble)y - x, y - x);
                }
            }
        }

        [TestMethod]
        public void MulTest() {
            foreach (int n in new int[] { -7, -13, -17, -257, 7, 13, 17, 257 }) {
                ddouble u = (ddouble.Rcp(n)) * (ddouble)n;
                double v = (1d / n) * n;

                Assert.IsLessThanOrEqualTo(double.Abs(1 - v), double.Abs((double)(1 - u)));
                PrecisionAssert.AreEqual(0, 1 - u, 1e-30);
                Assert.IsTrue(ddouble.IsRegulared(u));
            }

            Assert.IsTrue(ddouble.IsInfinity(ddouble.PositiveInfinity * ddouble.PositiveInfinity));
            Assert.IsTrue(ddouble.IsInfinity(ddouble.PositiveInfinity * ddouble.NegativeInfinity));
            Assert.IsTrue(ddouble.IsInfinity(ddouble.NegativeInfinity * ddouble.PositiveInfinity));
            Assert.IsTrue(ddouble.IsInfinity(ddouble.NegativeInfinity * ddouble.NegativeInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.PositiveInfinity * ddouble.NaN));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NegativeInfinity * ddouble.NaN));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NaN * ddouble.PositiveInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NaN * ddouble.NegativeInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NaN * ddouble.NaN));

            Assert.IsTrue(ddouble.IsPlusZero(ddouble.PlusZero * ddouble.PlusZero));
            Assert.IsTrue(ddouble.IsMinusZero(ddouble.PlusZero * ddouble.MinusZero));
            Assert.IsTrue(ddouble.IsMinusZero(ddouble.MinusZero * ddouble.PlusZero));
            Assert.IsTrue(ddouble.IsPlusZero(ddouble.MinusZero * ddouble.MinusZero));

            Assert.IsTrue(ddouble.IsPlusZero(ddouble.PlusZero * 1d));
            Assert.IsTrue(ddouble.IsMinusZero(ddouble.MinusZero * 1d));

            Assert.IsTrue(ddouble.IsPlusZero(1d * ddouble.PlusZero));
            Assert.IsTrue(ddouble.IsMinusZero(1d * ddouble.MinusZero));

            Assert.IsTrue(ddouble.IsPlusZero(ddouble.PlusZero * ddouble.Pi));
            Assert.IsTrue(ddouble.IsMinusZero(ddouble.MinusZero * ddouble.Pi));

            Assert.IsTrue(ddouble.IsPlusZero(ddouble.Pi * ddouble.PlusZero));
            Assert.IsTrue(ddouble.IsMinusZero(ddouble.Pi * ddouble.MinusZero));

            Assert.AreEqual(double.CopySign(1, 0d * double.NegativeZero), ddouble.CopySign(1, ddouble.PlusZero * ddouble.MinusZero));
            Assert.AreEqual(double.CopySign(1, double.NegativeZero * 0d), ddouble.CopySign(1, ddouble.MinusZero * ddouble.PlusZero));
            Assert.AreEqual(double.CopySign(1, double.NegativeZero * double.NegativeZero), ddouble.CopySign(1, ddouble.MinusZero * ddouble.MinusZero));

            foreach (int n in new int[] { -7, -13, -17, -257, 7, 13, 17, 257 }) {
                ddouble u = (ddouble.Rcp(n)) * (double)n;
                double v = (1d / n) * n;

                Assert.IsLessThanOrEqualTo(double.Abs(1 - v), double.Abs((double)(1 - u)));
                PrecisionAssert.AreEqual(0, 1 - u, 1e-30);
                Assert.IsTrue(ddouble.IsRegulared(u));
            }

            Assert.IsTrue(ddouble.IsInfinity(ddouble.PositiveInfinity * double.PositiveInfinity));
            Assert.IsTrue(ddouble.IsInfinity(ddouble.PositiveInfinity * double.NegativeInfinity));
            Assert.IsTrue(ddouble.IsInfinity(ddouble.NegativeInfinity * double.PositiveInfinity));
            Assert.IsTrue(ddouble.IsInfinity(ddouble.NegativeInfinity * double.NegativeInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.PositiveInfinity * double.NaN));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NegativeInfinity * double.NaN));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NaN * double.PositiveInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NaN * double.NegativeInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NaN * double.NaN));

            foreach (int n in new int[] { -7, -13, -17, -257, 7, 13, 17, 257 }) {
                ddouble u = (double)n * (ddouble.Rcp(n));
                double v = (1d / n) * n;

                Assert.IsLessThanOrEqualTo(double.Abs(1 - v), double.Abs((double)(1 - u)));
                PrecisionAssert.AreEqual(0, 1 - u, 1e-30);
                Assert.IsTrue(ddouble.IsRegulared(u));
            }

            Assert.IsTrue(ddouble.IsInfinity(double.PositiveInfinity * ddouble.PositiveInfinity));
            Assert.IsTrue(ddouble.IsInfinity(double.PositiveInfinity * ddouble.NegativeInfinity));
            Assert.IsTrue(ddouble.IsInfinity(double.NegativeInfinity * ddouble.PositiveInfinity));
            Assert.IsTrue(ddouble.IsInfinity(double.NegativeInfinity * ddouble.NegativeInfinity));
            Assert.IsTrue(ddouble.IsNaN(double.PositiveInfinity * ddouble.NaN));
            Assert.IsTrue(ddouble.IsNaN(double.NegativeInfinity * ddouble.NaN));
            Assert.IsTrue(ddouble.IsNaN(double.NaN * ddouble.PositiveInfinity));
            Assert.IsTrue(ddouble.IsNaN(double.NaN * ddouble.NegativeInfinity));
            Assert.IsTrue(ddouble.IsNaN(double.NaN * ddouble.NaN));

            foreach (int n in new int[] { 1, 2, 3, 4, 5, 15, 16, 17, 255, 256, 257, 65535, 65536, 65537, int.MaxValue,
                                          -1, -2, -3, -4, -5, -15, -16, -17, -255, -256, -257, -65535, -65536, -65537, int.MinValue }) {

                ddouble u = (ddouble.Rcp(n)) * n;

                PrecisionAssert.AreEqual(0, 1 - u, 1e-30);
                Assert.IsTrue(ddouble.IsRegulared(u));
            }

            foreach (uint n in new uint[] { 1, 2, 3, 4, 5, 15, 16, 17, 255, 256, 257, 65535, 65536, 65537, uint.MaxValue }) {

                ddouble u = (ddouble.Rcp(n)) * n;

                PrecisionAssert.AreEqual(0, 1 - u, 1e-30);
                Assert.IsTrue(ddouble.IsRegulared(u));
            }

            foreach (long n in new long[] { 1, 2, 3, 4, 5, 15, 16, 17, 255, 256, 257, 65535, 65536, 65537, 4294967295L, 4294967296L, 4294967297L, long.MaxValue,
                                          -1, -2, -3, -4, -5, -15, -16, -17, -255, -256, -257, -65535, -65536, -65537, -4294967295L, -4294967296L, -4294967297L, long.MinValue }) {

                ddouble u = (ddouble.Rcp(n)) * n;

                PrecisionAssert.AreEqual(0, 1 - u, 1e-30);
                Assert.IsTrue(ddouble.IsRegulared(u));
            }

            foreach (ulong n in new ulong[] { 1, 2, 3, 4, 5, 15, 16, 17, 255, 256, 257, 65535, 65536, 65537, 4294967295uL, 4294967296uL, 4294967297uL, ulong.MaxValue }) {

                ddouble u = (ddouble.Rcp(n)) * n;

                PrecisionAssert.AreEqual(0, 1 - u, 1e-30);
                Assert.IsTrue(ddouble.IsRegulared(u));
            }

            foreach (ddouble x in new ddouble[] { long.MinValue, int.MinValue, -10, 1, ddouble.Pi, 65535, 65536, 65537, int.MaxValue, long.MaxValue }) {
                foreach (int y in new int[] { int.MinValue, int.MinValue + 1, -65535, -32, 0, 1, 32, 65535, int.MaxValue - 1, int.MaxValue }) {
                    Assert.AreEqual(x * (ddouble)y, x * y);
                    Assert.AreEqual((ddouble)y * x, y * x);
                }
            }

            foreach (ddouble x in new ddouble[] { long.MinValue, int.MinValue, -10, 1, ddouble.Pi, 65535, 65536, 65537, int.MaxValue, long.MaxValue }) {
                foreach (uint y in new uint[] { 0u, 1u, 32u, 65535u, uint.MaxValue - 1, uint.MaxValue }) {
                    Assert.AreEqual(x * (ddouble)y, x * y);
                    Assert.AreEqual((ddouble)y * x, y * x);
                }
            }

            foreach (ddouble x in new ddouble[] { long.MinValue, int.MinValue, -10, 1, ddouble.Pi, 65535, 65536, 65537, int.MaxValue, long.MaxValue }) {
                foreach (long y in new long[] { long.MinValue, long.MinValue + 1, int.MinValue + 1, -65535, -32, 0, 1, 32, 65535, int.MaxValue - 1, int.MaxValue, long.MaxValue - 1, long.MaxValue }) {
                    Assert.AreEqual(x * (ddouble)y, x * y);
                    Assert.AreEqual((ddouble)y * x, y * x);
                }
            }

            foreach (ddouble x in new ddouble[] { long.MinValue, int.MinValue, -10, 1, ddouble.Pi, 65535, 65536, 65537, int.MaxValue, long.MaxValue }) {
                foreach (ulong y in new ulong[] { 0uL, 1uL, 32uL, 65535uL, uint.MaxValue - 1, uint.MaxValue, ulong.MaxValue - 1, ulong.MaxValue }) {
                    Assert.AreEqual(x * (ddouble)y, x * y);
                    Assert.AreEqual((ddouble)y * x, y * x);
                }
            }

            foreach (ddouble x in new ddouble[] { long.MinValue, int.MinValue, -10, 1, ddouble.Pi, 65535, 65536, 65537, int.MaxValue, long.MaxValue }) {
                foreach (double y in new double[] { int.MinValue, int.MinValue + 1, -65535, -32, 0, 1, 32, 65535, int.MaxValue - 1, int.MaxValue }) {
                    Assert.AreEqual(x * (ddouble)y, x * y);
                    Assert.AreEqual((ddouble)y * x, y * x);
                }
            }

            for (ddouble x = ddouble.Ldexp(1, -250); x > 0; x *= 0.15) {
                for (ddouble y = ddouble.Ldexp(1, -250); y > 0; y *= 0.17) {
                    Assert.IsTrue(ddouble.IsPositive(x * y));
                }
            }

            for (ddouble x = -ddouble.Ldexp(1, -250); x < 0; x *= 0.15) {
                for (ddouble y = ddouble.Ldexp(1, -250); y > 0; y *= 0.17) {
                    Assert.IsTrue(ddouble.IsNegative(x * y));
                }
            }

            for (ddouble x = ddouble.Ldexp(1, -250); x > 0; x *= 0.15) {
                for (ddouble y = -ddouble.Ldexp(1, -250); y < 0; y *= 0.17) {
                    Assert.IsTrue(ddouble.IsNegative(x * y));
                }
            }

            for (ddouble x = -ddouble.Ldexp(1, -250); x < 0; x *= 0.15) {
                for (ddouble y = -ddouble.Ldexp(1, -250); y < 0; y *= 0.17) {
                    Assert.IsTrue(ddouble.IsPositive(x * y));
                }
            }

            for (ddouble x = -ddouble.Ldexp(1, -250); x < 0; x *= 0.15) {
                for (ddouble y = -ddouble.Ldexp(1, -250); y < 0; y *= 0.17) {
                    Assert.IsTrue(!ddouble.IsFinite(x * y) || ddouble.IsPositive(x * y));
                }
            }

            for (ddouble x = ddouble.Ldexp(1, 250); ddouble.IsFinite(x); x *= 15) {
                for (ddouble y = ddouble.Ldexp(1, 250); ddouble.IsFinite(y); y *= 17) {
                    Assert.IsTrue(!ddouble.IsFinite(x * y) || ddouble.IsPositive(x * y));
                }
            }

            for (ddouble x = -ddouble.Ldexp(1, 250); ddouble.IsFinite(x); x *= 15) {
                for (ddouble y = ddouble.Ldexp(1, 250); ddouble.IsFinite(y); y *= 17) {
                    Assert.IsTrue(!ddouble.IsFinite(x * y) || ddouble.IsNegative(x * y));
                }
            }

            for (ddouble x = ddouble.Ldexp(1, 250); ddouble.IsFinite(x); x *= 15) {
                for (ddouble y = -ddouble.Ldexp(1, 250); ddouble.IsFinite(y); y *= 17) {
                    Assert.IsTrue(!ddouble.IsFinite(x * y) || ddouble.IsNegative(x * y));
                }
            }

            for (ddouble x = -ddouble.Ldexp(1, 250); ddouble.IsFinite(x); x *= 15) {
                for (ddouble y = -ddouble.Ldexp(1, 250); ddouble.IsFinite(y); y *= 17) {
                    Assert.IsTrue(!ddouble.IsFinite(x * y) || ddouble.IsPositive(x * y));
                }
            }
        }

        [TestMethod]
        public void MultiplyWithCompensationTest() {
            double x = double.BitIncrement(1d);
            (ddouble hi, ddouble lo) = MultiplyWithCompensation(x, x);
            Assert.AreEqual(new ddouble(1d + double.ScaleB(1d, -51), double.ScaleB(1d, -104)), hi);
            Assert.AreEqual(ddouble.Zero, lo);

            double t = double.ScaleB(1d, -54);
            double u = double.ScaleB(1d, -55);
            (hi, lo) = MultiplyWithCompensation(new ddouble(1d, t), new ddouble(1d, t));
            Assert.AreEqual(new ddouble(1d, 2d * t), hi);
            Assert.AreEqual((ddouble)double.ScaleB(1d, -108), lo);

            (hi, lo) = MultiplyWithCompensation(new ddouble(1d, t), new ddouble(1d, -u));
            Assert.AreEqual(new ddouble(1d, u), hi);
            Assert.AreEqual((ddouble)(-double.ScaleB(1d, -109)), lo);

            (hi, lo) = MultiplyWithCompensation(new ddouble(1d, t), new ddouble(1d, -t));
            Assert.AreEqual(new ddouble(1d, -double.ScaleB(1d, -108)), hi);
            Assert.AreEqual(ddouble.Zero, lo);
        }

        [TestMethod]
        public void MultiplyWithCompensationCarryTest() {
            // Each cross term is too small to change the running sum on its own.
            double t = double.ScaleB(1d, -108);
            ddouble a = new ddouble(1.5d, t), b = new ddouble(double.BitIncrement(1d), t);

            (ddouble hi, ddouble lo) = MultiplyWithCompensation(a, b);

            ddouble expected_hi = new ddouble(1.5d + double.ScaleB(1d, -51), -double.ScaleB(1d, -53) + double.ScaleB(1d, -106));
            ddouble expected_lo = new ddouble(-double.ScaleB(3d, -109) + double.ScaleB(1d, -160), double.ScaleB(1d, -216));
            Assert.AreEqual(expected_hi, hi);
            Assert.AreEqual(expected_lo, lo);
        }

        [TestMethod]
        public void MultiplyWithScalarCompensationTest() {
            MethodInfo method = typeof(ddouble).GetMethod(
                "Multiply", BindingFlags.NonPublic | BindingFlags.Static, null, [typeof(ddouble), typeof(double)], null);
            Assert.IsNotNull(method);

            double x = double.BitIncrement(1d), tail = double.ScaleB(1d, -108);
            (ddouble hi, ddouble lo) = Multiply(new ddouble(x, tail), x);

            // Expanding (1 + 2^-52 + 2^-108) * (1 + 2^-52) leaves a 2^-160 cross term.
            Assert.AreEqual(new ddouble(1d + double.ScaleB(1d, -51), double.ScaleB(1d, -104) + tail), hi);
            Assert.AreEqual((ddouble)double.ScaleB(1d, -160), lo);

            (hi, lo) = Multiply(ddouble.MaxValue, 2d);
            PrecisionAssert.IsPositiveInfinity(hi);
            Assert.AreEqual(ddouble.Zero, lo);

            (hi, lo) = Multiply(-double.Epsilon, 0.5d);
            PrecisionAssert.IsMinusZero(hi);
            Assert.AreEqual(ddouble.Zero, lo);

            (ddouble hi, ddouble lo) Multiply(ddouble a, double b) {
                return ((ddouble hi, ddouble lo))method.Invoke(null, [a, b]);
            }
        }

        [TestMethod]
        public void MultiplyWithCompensationSpecialValuesTest() {
            (ddouble hi, ddouble lo) = MultiplyWithCompensation(ddouble.MinusZero, 2d);
            Assert.IsTrue(ddouble.IsMinusZero(hi));
            Assert.AreEqual(ddouble.Zero, lo);

            (hi, lo) = MultiplyWithCompensation(ddouble.PositiveInfinity, -2d);
            Assert.IsTrue(ddouble.IsNegativeInfinity(hi));
            Assert.AreEqual(ddouble.Zero, lo);

            (hi, lo) = MultiplyWithCompensation(ddouble.Zero, ddouble.PositiveInfinity);
            Assert.IsTrue(ddouble.IsNaN(hi));
            Assert.AreEqual(ddouble.Zero, lo);

            (hi, lo) = MultiplyWithCompensation(ddouble.MaxValue, 2d);
            Assert.IsTrue(ddouble.IsPositiveInfinity(hi));
            Assert.AreEqual(ddouble.Zero, lo);

            (hi, lo) = MultiplyWithCompensation(ddouble.MaxValue, new ddouble(1d, double.ScaleB(1d, -53)));
            Assert.IsTrue(ddouble.IsPositiveInfinity(hi));
            Assert.AreEqual(ddouble.Zero, lo);
        }

        [TestMethod]
        [DataRow(1d)]
        [DataRow(-1d)]
        public void MultiplyWithCompensationAtOverflowBoundaryTest(double sign) {
            double head = double.ScaleB(1d, 1023), tail = double.ScaleB(1d, 970);
            ddouble factor = double.BitDecrement(2d);

            (ddouble finite, ddouble finite_error) = MultiplyWithCompensation(sign * head, factor);
            Assert.AreEqual((ddouble)(sign * double.MaxValue), finite);
            Assert.AreEqual(ddouble.Zero, finite_error);

            (ddouble overflow, ddouble overflow_error) = MultiplyWithCompensation(new ddouble(sign * head, sign * tail), factor);
            Assert.AreEqual((ddouble)(sign * double.PositiveInfinity), overflow);
            Assert.AreEqual(ddouble.Zero, overflow_error);
        }

        [TestMethod]
        [DataRow(1d)]
        [DataRow(-1d)]
        public void MultiplyWithCompensationRetainsFiniteProductAtOverflowMidpointTest(double sign) {
            ddouble a = new(sign * double.ScaleB(1d, 1023), sign * double.BitIncrement(double.ScaleB(1d, 968)));
            double b_tail = double.BitDecrement(double.BitDecrement(double.ScaleB(1d, -54)));
            ddouble b = new(double.BitDecrement(2d), b_tail);

            // The product is MaxValue plus 2^970 - 2^916 + 2^914 - 2^864 - 2^810.
            (ddouble hi, ddouble lo) = MultiplyWithCompensation(a, b);
            ddouble expected_hi = new(sign * double.MaxValue, sign * double.BitDecrement(double.ScaleB(1d, 970)));
            ddouble expected_lo = new(sign * double.BitDecrement(double.ScaleB(5d, 914)), -sign * double.ScaleB(1d, 810));
            Assert.AreEqual(expected_hi, hi);
            Assert.AreEqual(expected_lo, lo);
            Assert.AreEqual(new qdouble(expected_hi, expected_lo), (qdouble)a * (qdouble)b);

            (ddouble overflow, ddouble error) = MultiplyWithCompensation(a, new ddouble(b.Hi, double.BitIncrement(b_tail)));
            Assert.AreEqual((ddouble)(sign * double.PositiveInfinity), overflow);
            Assert.AreEqual(ddouble.Zero, error);
        }

        [TestMethod]
        [DataRow(1d)]
        [DataRow(-1d)]
        public void TwoSumRetainsFiniteExpansionWhenHeadsOverflowTest(double sign) {
            double head = sign * double.MaxValue, quarter_ulp = sign * double.ScaleB(1d, 969);
            ddouble a = new(head, -quarter_ulp), expected = new(head, quarter_ulp);
            double b = 2d * quarter_ulp;

            Assert.AreEqual((expected, ddouble.Zero), ddouble.TwoSum(a, b));
            Assert.AreEqual((expected, ddouble.Zero), ddouble.TwoSum((ddouble)b, a));
            Assert.AreEqual((qdouble)expected, new qdouble(a, b));
            Assert.AreEqual((qdouble)expected, (qdouble)a + b);
            Assert.AreEqual((qdouble)expected, (qdouble)b + (qdouble)a);
        }

        [TestMethod]
        [DataRow(1d)]
        [DataRow(-1d)]
        public void TwoSumRoundsFullExpansionAtOverflowMidpointTest(double sign) {
            double head = sign * double.MaxValue, quarter_ulp = sign * double.ScaleB(1d, 969);
            double offset = sign * double.ScaleB(1d, 900);
            ddouble a = new(head, -quarter_ulp);
            double midpoint_head = 3d * quarter_ulp;
            ddouble below = new(midpoint_head, -offset), above = new(midpoint_head, offset);
            ddouble expected_hi = new(head, sign * double.BitDecrement(double.ScaleB(1d, 970)));
            ddouble expected_lo = sign * double.ScaleB(1d, 917) - offset;
            ddouble overflow = sign * double.PositiveInfinity;

            Assert.AreEqual((expected_hi, expected_lo), ddouble.TwoSum(a, below));
            Assert.AreEqual((overflow, ddouble.Zero), ddouble.TwoSum(a, (ddouble)midpoint_head));
            Assert.AreEqual((overflow, ddouble.Zero), ddouble.TwoSum(a, above));
            qdouble finite = new(a, below);
            Assert.AreEqual(expected_hi, finite.Hi);
            Assert.AreEqual(expected_lo, finite.Lo);
            Assert.AreEqual((qdouble)overflow, new qdouble(a, midpoint_head));
            Assert.AreEqual((qdouble)overflow, new qdouble(a, above));
        }

        [TestMethod]
        public void TwoSumPreservesNonfiniteOperandResultsTest() {
            Assert.AreEqual((ddouble.PositiveInfinity, ddouble.Zero), ddouble.TwoSum(ddouble.PositiveInfinity, 1d));
            Assert.AreEqual((ddouble.NegativeInfinity, ddouble.Zero), ddouble.TwoSum(1d, ddouble.NegativeInfinity));

            (ddouble result, ddouble residual) = ddouble.TwoSum(ddouble.PositiveInfinity, ddouble.NegativeInfinity);
            Assert.IsTrue(ddouble.IsNaN(result));
            Assert.AreEqual(ddouble.Zero, residual);
        }

        [TestMethod]
        public void FusedMultiplyAddTest() {
            Assert.AreEqual((ddouble)10d, ddouble.FusedMultiplyAdd(2d, 3d, 4d));

            double t = double.ScaleB(1d, -54);
            double u = double.ScaleB(1d, -55);
            ddouble a = new ddouble(1d, t);

            Assert.AreEqual((ddouble)double.ScaleB(1d, -108),
                ddouble.FusedMultiplyAdd(a, a, new ddouble(-1d, -2d * t)));
            Assert.AreEqual((ddouble)(-double.ScaleB(1d, -109)),
                ddouble.FusedMultiplyAdd(a, new ddouble(1d, -u), new ddouble(-1d, -u)));
            Assert.AreEqual(a, ddouble.FusedMultiplyAdd(0d, 2d, a));
        }

        [TestMethod]
        public void FusedMultiplyAddScaleTest() {
            const int gap = FloatSplitter.MantissaBits + 16;
            double t = double.ScaleB(1d, -gap);
            ddouble a = ddouble.Ldexp(new ddouble(1d, t), 400);
            ddouble b = ddouble.Ldexp(new ddouble(1d, t), -300);
            ddouble c = ddouble.Ldexp(new ddouble(-1d, -2d * t), 100);
            ddouble expected = double.ScaleB(1d, 100 - 2 * gap);

            Assert.AreEqual(expected, ddouble.FusedMultiplyAdd(a, b, c));
            Assert.AreEqual(expected, ddouble.FusedMultiplyAdd(b, a, c));
            Assert.AreEqual((ddouble)(double.ScaleB(1d, 120) + double.ScaleB(1d, 100)),
                ddouble.FusedMultiplyAdd(double.ScaleB(1d, 200), double.ScaleB(1d, -100), double.ScaleB(1d, 120)));
            Assert.AreEqual((ddouble)double.ScaleB(1d, -300),
                ddouble.FusedMultiplyAdd(double.ScaleB(1d, -600), double.ScaleB(1d, 300), 0d));
        }

        private static (ddouble hi, ddouble lo) MultiplyWithCompensation(ddouble a, ddouble b) {
            MethodInfo method = typeof(ddouble).GetMethod(
                "Multiply", BindingFlags.NonPublic | BindingFlags.Static, null, [typeof(ddouble), typeof(ddouble)], null);
            Assert.IsNotNull(method);

            return ((ddouble hi, ddouble lo))method.Invoke(null, [a, b]);
        }

        [TestMethod]
        public void DivTest() {
            foreach (int m in new int[] { -1, -3, -5, -7, -9, 1, 3, 5, 7, 9 }) {
                foreach (int n in new int[] { -3, -7, -13, -17, -257, 3, 7, 13, 17, 257 }) {
                    ddouble v = (ddouble)m / (ddouble)n;
                    ddouble u = v * n;

                    PrecisionAssert.AreEqual(0, m - u, 1e-30);
                    Assert.IsTrue(ddouble.IsRegulared(u));
                    Assert.IsTrue(ddouble.IsRegulared(v));
                }
            }

            foreach (int m in new int[] { -1, -3, -5, -7, -9, 1, 3, 5, 7, 9 }) {
                foreach (ddouble n in new ddouble[] { "1e+100", "1e+150", "1e+200", "1e+250" }) {
                    ddouble v = (ddouble)m / (ddouble)n;
                    ddouble u = v * n;

                    PrecisionAssert.AreEqual(0, m - u, double.Abs(m) * 1e-30);
                }
            }

            Assert.IsTrue(ddouble.IsNaN(ddouble.PositiveInfinity / ddouble.PositiveInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.PositiveInfinity / ddouble.NegativeInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NegativeInfinity / ddouble.PositiveInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NegativeInfinity / ddouble.NegativeInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.PositiveInfinity / ddouble.NaN));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NegativeInfinity / ddouble.NaN));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NaN / ddouble.PositiveInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NaN / ddouble.NegativeInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NaN / ddouble.NaN));

            Assert.IsTrue(ddouble.IsPlusZero(ddouble.PlusZero / 1));
            Assert.IsTrue(ddouble.IsMinusZero(ddouble.MinusZero / 1));

            foreach (int m in new int[] { -1, -3, -5, -7, -9, 1, 3, 5, 7, 9 }) {
                foreach (int n in new int[] { -3, -7, -13, -17, -257, 3, 7, 13, 17, 257 }) {
                    ddouble v = (double)m / (ddouble)n;
                    ddouble u = v * n;

                    PrecisionAssert.AreEqual(0, m - u, 1e-30);
                    Assert.IsTrue(ddouble.IsRegulared(u));
                    Assert.IsTrue(ddouble.IsRegulared(v));
                }
            }

            Assert.IsTrue(ddouble.IsNaN(double.PositiveInfinity / ddouble.PositiveInfinity));
            Assert.IsTrue(ddouble.IsNaN(double.PositiveInfinity / ddouble.NegativeInfinity));
            Assert.IsTrue(ddouble.IsNaN(double.NegativeInfinity / ddouble.PositiveInfinity));
            Assert.IsTrue(ddouble.IsNaN(double.NegativeInfinity / ddouble.NegativeInfinity));
            Assert.IsTrue(ddouble.IsNaN(double.PositiveInfinity / ddouble.NaN));
            Assert.IsTrue(ddouble.IsNaN(double.NegativeInfinity / ddouble.NaN));
            Assert.IsTrue(ddouble.IsNaN(double.NaN / ddouble.PositiveInfinity));
            Assert.IsTrue(ddouble.IsNaN(double.NaN / ddouble.NegativeInfinity));
            Assert.IsTrue(ddouble.IsNaN(double.NaN / ddouble.NaN));

            foreach (int m in new int[] { -1, -3, -5, -7, -9, 1, 3, 5, 7, 9 }) {
                foreach (int n in new int[] { -3, -7, -13, -17, -257, 3, 7, 13, 17, 257 }) {
                    ddouble v = (ddouble)m / (double)n;
                    ddouble u = v * n;

                    PrecisionAssert.AreEqual(0, m - u, 1e-30);
                    Assert.IsTrue(ddouble.IsRegulared(u));
                    Assert.IsTrue(ddouble.IsRegulared(v));
                }
            }

            Assert.IsTrue(ddouble.IsNaN(ddouble.PositiveInfinity / double.PositiveInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.PositiveInfinity / double.NegativeInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NegativeInfinity / double.PositiveInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NegativeInfinity / double.NegativeInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.PositiveInfinity / double.NaN));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NegativeInfinity / double.NaN));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NaN / double.PositiveInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NaN / double.NegativeInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NaN / double.NaN));

            foreach (int n in new int[] { 1, 2, 3, 4, 5, 15, 16, 17, 255, 256, 257, 65535, 65536, 65537, int.MaxValue,
                                          -1, -2, -3, -4, -5, -15, -16, -17, -255, -256, -257, -65535, -65536, -65537, int.MinValue }) {

                ddouble u = ((ddouble)0.25d / n) * n;

                PrecisionAssert.AreEqual(0, 0.25d - u, 1e-30);
                Assert.IsTrue(ddouble.IsRegulared(u));
            }

            foreach (uint n in new uint[] { 1, 2, 3, 4, 5, 15, 16, 17, 255, 256, 257, 65535, 65536, 65537, uint.MaxValue }) {

                ddouble u = ((ddouble)0.25d / n) * n;

                PrecisionAssert.AreEqual(0, 0.25d - u, 1e-30);
                Assert.IsTrue(ddouble.IsRegulared(u));
            }

            foreach (long n in new long[] { 1, 2, 3, 4, 5, 15, 16, 17, 255, 256, 257, 65535, 65536, 65537, 4294967295L, 4294967296L, 4294967297L, long.MaxValue,
                                          -1, -2, -3, -4, -5, -15, -16, -17, -255, -256, -257, -65535, -65536, -65537, -4294967295L, -4294967296L, -4294967297L, long.MinValue }) {

                ddouble u = ((ddouble)0.25d / n) * n;

                PrecisionAssert.AreEqual(0, 0.25d - u, 1e-30);
                Assert.IsTrue(ddouble.IsRegulared(u));
            }

            foreach (ulong n in new ulong[] { 1, 2, 3, 4, 5, 15, 16, 17, 255, 256, 257, 65535, 65536, 65537, 4294967295uL, 4294967296uL, 4294967297uL, ulong.MaxValue }) {

                ddouble u = ((ddouble)0.25d / n) * n;

                PrecisionAssert.AreEqual(0, 0.25d - u, 1e-30);
                Assert.IsTrue(ddouble.IsRegulared(u));
            }

            foreach (ddouble x in new[] { ddouble.Pi, ddouble.E, ddouble.EulerGamma, ddouble.One + ddouble.Ldexp(1, -900) }) {
                Assert.AreEqual(ddouble.One, x / x);
                Assert.AreEqual(ddouble.One, -x / -x);
                Assert.AreEqual(ddouble.MinusOne, -x / x);
                Assert.AreEqual(ddouble.MinusOne, x / -x);

                Assert.IsTrue(ddouble.One < x / (x - 1e-30));
                Assert.IsTrue(ddouble.One > x / (x + 1e-30));
                Assert.IsTrue(ddouble.One > (x - 1e-30) / x);
                Assert.IsTrue(ddouble.One < (x + 1e-30) / x);
            }

            foreach (ddouble x in new ddouble[] { long.MinValue, int.MinValue, -10, 1, ddouble.Pi, 65535, 65536, 65537, int.MaxValue, long.MaxValue }) {
                foreach (int y in new int[] { int.MinValue, int.MinValue + 1, -65535, -32, 0, 1, 32, 65535, int.MaxValue - 1, int.MaxValue }) {
                    Assert.AreEqual(x / (ddouble)y, x / y);
                    Assert.AreEqual((ddouble)y / x, y / x);
                }
            }

            foreach (ddouble x in new ddouble[] { long.MinValue, int.MinValue, -10, 1, ddouble.Pi, 65535, 65536, 65537, int.MaxValue, long.MaxValue }) {
                foreach (uint y in new uint[] { 0u, 1u, 32u, 65535u, uint.MaxValue - 1, uint.MaxValue }) {
                    Assert.AreEqual(x / (ddouble)y, x / y);
                    Assert.AreEqual((ddouble)y / x, y / x);
                }
            }

            foreach (ddouble x in new ddouble[] { long.MinValue, int.MinValue, -10, 1, ddouble.Pi, 65535, 65536, 65537, int.MaxValue, long.MaxValue }) {
                foreach (long y in new long[] { long.MinValue, long.MinValue + 1, int.MinValue + 1, -65535, -32, 0, 1, 32, 65535, int.MaxValue - 1, int.MaxValue, long.MaxValue - 1, long.MaxValue }) {
                    Assert.AreEqual(x / (ddouble)y, x / y);
                    Assert.AreEqual((ddouble)y / x, y / x);
                }
            }

            foreach (ddouble x in new ddouble[] { long.MinValue, int.MinValue, -10, 1, ddouble.Pi, 65535, 65536, 65537, int.MaxValue, long.MaxValue }) {
                foreach (ulong y in new ulong[] { 0uL, 1uL, 32uL, 65535uL, uint.MaxValue - 1, uint.MaxValue, ulong.MaxValue - 1, ulong.MaxValue }) {
                    Assert.AreEqual(x / (ddouble)y, x / y);
                    Assert.AreEqual((ddouble)y / x, y / x);
                }
            }

            foreach (ddouble x in new ddouble[] { long.MinValue, int.MinValue, -10, 1, ddouble.Pi, 65535, 65536, 65537, int.MaxValue, long.MaxValue }) {
                foreach (double y in new double[] { int.MinValue, int.MinValue + 1, -65535, -32, 0, 1, 32, 65535, int.MaxValue - 1, int.MaxValue }) {
                    Assert.AreEqual(x / (ddouble)y, x / y);
                    Assert.AreEqual((ddouble)y / x, y / x);
                }
            }

            for (ddouble x = ddouble.Ldexp(1, -250); x > 0; x *= 0.15) {
                for (ddouble y = ddouble.Ldexp(1, -250); y > 0; y *= 0.17) {
                    Assert.IsTrue(!ddouble.IsFinite(x / y) || ddouble.IsPositive(x / y));
                }
            }

            for (ddouble x = -ddouble.Ldexp(1, -250); x < 0; x *= 0.15) {
                for (ddouble y = ddouble.Ldexp(1, -250); y > 0; y *= 0.17) {
                    Assert.IsTrue(!ddouble.IsFinite(x / y) || ddouble.IsNegative(x / y));
                }
            }

            for (ddouble x = ddouble.Ldexp(1, -250); x > 0; x *= 0.15) {
                for (ddouble y = -ddouble.Ldexp(1, -250); y < 0; y *= 0.17) {
                    Assert.IsTrue(!ddouble.IsFinite(x / y) || ddouble.IsNegative(x / y));
                }
            }

            for (ddouble x = -ddouble.Ldexp(1, -250); x < 0; x *= 0.15) {
                for (ddouble y = -ddouble.Ldexp(1, -250); y < 0; y *= 0.17) {
                    Assert.IsTrue(!ddouble.IsFinite(x / y) || ddouble.IsPositive(x / y));
                }
            }

            for (ddouble x = ddouble.Ldexp(1, 250); ddouble.IsFinite(x); x *= 15) {
                for (ddouble y = ddouble.Ldexp(1, 250); ddouble.IsFinite(y); y *= 17) {
                    Assert.IsTrue(!ddouble.IsFinite(x / y) || ddouble.IsPositive(x / y));
                }
            }

            for (ddouble x = -ddouble.Ldexp(1, 250); ddouble.IsFinite(x); x *= 15) {
                for (ddouble y = ddouble.Ldexp(1, 250); ddouble.IsFinite(y); y *= 17) {
                    Assert.IsTrue(!ddouble.IsFinite(x / y) || ddouble.IsNegative(x / y));
                }
            }

            for (ddouble x = ddouble.Ldexp(1, 250); ddouble.IsFinite(x); x *= 15) {
                for (ddouble y = -ddouble.Ldexp(1, 250); ddouble.IsFinite(y); y *= 17) {
                    Assert.IsTrue(!ddouble.IsFinite(x / y) || ddouble.IsNegative(x / y));
                }
            }

            for (ddouble x = -ddouble.Ldexp(1, 250); ddouble.IsFinite(x); x *= 15) {
                for (ddouble y = -ddouble.Ldexp(1, 250); ddouble.IsFinite(y); y *= 17) {
                    Assert.IsTrue(!ddouble.IsFinite(x / y) || ddouble.IsPositive(x / y));
                }
            }

            PrecisionAssert.IsPositiveInfinity(ddouble.MaxValue / double.Epsilon);
            PrecisionAssert.IsPositiveInfinity(ddouble.MaxValue / ddouble.Epsilon);
        }

        [TestMethod]
        [DataRow(1d)]
        [DataRow(-1d)]
        public void DivideDoubleByDDoubleAtOverflowBoundaryTest(double sign) {
            double half_max = double.ScaleB(double.MaxValue, -1);
            ddouble divisor = 0.5d;

            double below = double.BitDecrement(half_max);
            Assert.AreEqual((ddouble)(sign * double.ScaleB(below, 1)), (sign * below) / divisor);
            Assert.AreEqual((ddouble)(sign * double.MaxValue), (sign * half_max) / divisor);
            Assert.AreEqual((ddouble)(sign * double.PositiveInfinity), (sign * double.BitIncrement(half_max)) / divisor);
        }

        [TestMethod]
        [DataRow(0)]
        [DataRow(1)]
        [DataRow(2)]
        public void FastModPower2PreservesSignAndLowComponentTest(int exponent) {
            double period = double.ScaleB(1d, exponent), offset = double.ScaleB(1d, exponent - 120);
            double head = double.ScaleB(1d, 105);
            ddouble below = new ddouble(period, -offset);

            Assert.AreEqual(below, ddouble.FastModPower2(below, exponent, period));
            Assert.AreEqual(below, ddouble.FastModPower2(new ddouble(head, -offset), exponent, period));
            Assert.AreEqual(-below, ddouble.FastModPower2(new ddouble(-head, offset), exponent, period));
            Assert.AreEqual((ddouble)offset, ddouble.FastModPower2(new ddouble(head, offset), exponent, period));
            Assert.AreEqual((ddouble)(period / 4d), ddouble.FastModPower2(new ddouble(head, -5.75d * period), exponent, period));
            PrecisionAssert.IsPlusZero(ddouble.FastModPower2(head, exponent, period));
            PrecisionAssert.IsMinusZero(ddouble.FastModPower2(-head, exponent, period));
        }

        [TestMethod]
        public void RemTest() {
            foreach (double m in new double[] { -0d, -1, -2, -3, -5, -6, -7, -9, -10, 0d, 1, 2, 3, 5, 6, 7, 9, 10 }) {
                foreach (double n in new double[] { -3, -7, -13, -17, -257, 3, 7, 13, 17, 257 }) {
                    ddouble v = (ddouble)m % (ddouble)n;
                    double u = m % n;

                    Console.WriteLine($"{(double.CopySign(1, m) >= 0 ? m : "-" + double.Abs(m))} % {(double.CopySign(1, n) >= 0 ? n : "-" + double.Abs(n))}");

                    Console.WriteLine($"= sign {ddouble.Sign(v)}");
                    Console.WriteLine($"= sign {double.CopySign(1, u)}");

                    PrecisionAssert.AreEqual(0, u - v, 1e-30);
                    Assert.AreEqual(double.IsPositive(u), ddouble.IsPositive(v));
                    Assert.IsTrue(ddouble.IsRegulared(v));

                    if (m == 0) {
                        continue;
                    }

                    ddouble mdec = ddouble.BitDecrement(m), minc = ddouble.BitIncrement(m);
                    ddouble ndec = ddouble.BitDecrement(n), ninc = ddouble.BitIncrement(n);

                    Assert.AreEqual(double.IsPositive(u), ddouble.IsPositive(mdec % ndec));
                    Assert.AreEqual(double.IsPositive(u), ddouble.IsPositive(mdec % ninc));
                    Assert.AreEqual(double.IsPositive(u), ddouble.IsPositive(minc % ndec));
                    Assert.AreEqual(double.IsPositive(u), ddouble.IsPositive(minc % ninc));

                    ddouble dd = mdec % ndec;
                    ddouble di = mdec % ninc;
                    ddouble id = minc % ndec;
                    ddouble ii = minc % ninc;

                    Assert.IsTrue(ddouble.Abs(dd) < ddouble.Abs(ndec));
                    Assert.IsTrue(ddouble.Abs(di) < ddouble.Abs(ninc));
                    Assert.IsTrue(ddouble.Abs(id) < ddouble.Abs(ndec));
                    Assert.IsTrue(ddouble.Abs(ii) < ddouble.Abs(ninc));
                }
            }

            Assert.IsTrue(ddouble.IsNaN(ddouble.PositiveInfinity % ddouble.PositiveInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.PositiveInfinity % ddouble.NegativeInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NegativeInfinity % ddouble.PositiveInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NegativeInfinity % ddouble.NegativeInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.PositiveInfinity % ddouble.NaN));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NegativeInfinity % ddouble.NaN));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NaN % ddouble.PositiveInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NaN % ddouble.NegativeInfinity));
            Assert.IsTrue(ddouble.IsNaN(ddouble.NaN % ddouble.NaN));

            foreach (ddouble x in new ddouble[] { long.MinValue, int.MinValue, -10, 1, ddouble.Pi, 65535, 65536, 65537, int.MaxValue, long.MaxValue }) {
                foreach (int y in new int[] { int.MinValue, int.MinValue + 1, -65535, -32, 0, 1, 32, 65535, int.MaxValue - 1, int.MaxValue }) {
                    Assert.AreEqual(x % (ddouble)y, x % y);
                    Assert.AreEqual((ddouble)y % x, y % x);
                }
            }

            foreach (ddouble x in new ddouble[] { long.MinValue, int.MinValue, -10, 1, ddouble.Pi, 65535, 65536, 65537, int.MaxValue, long.MaxValue }) {
                foreach (uint y in new uint[] { 0u, 1u, 32u, 65535u, uint.MaxValue - 1, uint.MaxValue }) {
                    Assert.AreEqual(x % (ddouble)y, x % y);
                    Assert.AreEqual((ddouble)y % x, y % x);
                }
            }

            foreach (ddouble x in new ddouble[] { long.MinValue, int.MinValue, -10, 1, ddouble.Pi, 65535, 65536, 65537, int.MaxValue, long.MaxValue }) {
                foreach (long y in new long[] { long.MinValue, long.MinValue + 1, int.MinValue + 1, -65535, -32, 0, 1, 32, 65535, int.MaxValue - 1, int.MaxValue, long.MaxValue - 1, long.MaxValue }) {
                    Assert.AreEqual(x % (ddouble)y, x % y);
                    Assert.AreEqual((ddouble)y % x, y % x);
                }
            }

            foreach (ddouble x in new ddouble[] { long.MinValue, int.MinValue, -10, 1, ddouble.Pi, 65535, 65536, 65537, int.MaxValue, long.MaxValue }) {
                foreach (ulong y in new ulong[] { 0uL, 1uL, 32uL, 65535uL, uint.MaxValue - 1, uint.MaxValue, ulong.MaxValue - 1, ulong.MaxValue }) {
                    Assert.AreEqual(x % (ddouble)y, x % y);
                    Assert.AreEqual((ddouble)y % x, y % x);
                }
            }

            foreach (ddouble x in new ddouble[] { long.MinValue, int.MinValue, -10, 1, ddouble.Pi, 65535, 65536, 65537, int.MaxValue, long.MaxValue }) {
                foreach (double y in new double[] { int.MinValue, int.MinValue + 1, -65535, -32, 0, 1, 32, 65535, int.MaxValue - 1, int.MaxValue }) {
                    Assert.AreEqual(x % (ddouble)y, x % y);
                    Assert.AreEqual((ddouble)y % x, y % x);
                }
            }
        }

        [TestMethod]
        public void IncrementTest() {
            foreach (ddouble x in new ddouble[] { long.MinValue, int.MinValue, -10, 1, ddouble.Pi, 65535, 65536, 65537, int.MaxValue, long.MaxValue }) {
                ddouble y = x;
                y++;

                Assert.AreEqual(x + 1d, y);
                Assert.AreEqual(x + 2d, ++y);
            }

            checked {
                Assert.ThrowsExactly<ArithmeticException>(() => {
                    ddouble x = ddouble.Ldexp(1, 103);
                    x++;
                });
                Assert.ThrowsExactly<ArithmeticException>(() => {
                    ddouble x = ddouble.Ldexp(1, 103) - ddouble.Ldexp(1, 49);
                    x++;
                });
                {
                    ddouble x = ddouble.Ldexp(1, 103) - ddouble.Ldexp(1, 50);
                    x++;
                }

                Assert.ThrowsExactly<ArithmeticException>(() => {
                    ddouble x = -ddouble.Ldexp(1, 103);
                    x++;
                });
                Assert.ThrowsExactly<ArithmeticException>(() => {
                    ddouble x = -(ddouble.Ldexp(1, 103) - ddouble.Ldexp(1, 49));
                    x++;
                });
                {
                    ddouble x = -(ddouble.Ldexp(1, 103) - ddouble.Ldexp(1, 50));
                    x++;
                }
            }
        }

        [TestMethod]
        public void DecrementTest() {
            foreach (ddouble x in new ddouble[] { long.MinValue, int.MinValue, -10, 1, ddouble.Pi, 65535, 65536, 65537, int.MaxValue, long.MaxValue }) {
                ddouble y = x;
                y--;

                Assert.AreEqual(x - 1d, y);
                Assert.AreEqual(x - 2d, --y);
            }

            checked {
                Assert.ThrowsExactly<ArithmeticException>(() => {
                    ddouble x = ddouble.Ldexp(1, 103);
                    x--;
                });
                Assert.ThrowsExactly<ArithmeticException>(() => {
                    ddouble x = ddouble.Ldexp(1, 103) - ddouble.Ldexp(1, 49);
                    x--;
                });
                {
                    ddouble x = ddouble.Ldexp(1, 103) - ddouble.Ldexp(1, 50);
                    x--;
                }

                Assert.ThrowsExactly<ArithmeticException>(() => {
                    ddouble x = -ddouble.Ldexp(1, 103);
                    x--;
                });
                Assert.ThrowsExactly<ArithmeticException>(() => {
                    ddouble x = -(ddouble.Ldexp(1, 103) - ddouble.Ldexp(1, 49));
                    x--;
                });
                {
                    ddouble x = -(ddouble.Ldexp(1, 103) - ddouble.Ldexp(1, 50));
                    x--;
                }
            }
        }
    }
}
