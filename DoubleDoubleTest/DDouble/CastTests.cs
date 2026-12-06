using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PrecisionTestTools;
using System;
using System.Numerics;

namespace DoubleDoubleTest.DDouble {
    [TestClass]
    public class CastTests {
        [TestMethod]
        public void QuadDoubleTest() {
            ddouble original = ddouble.Pi;
            qdouble widened = original;
            Assert.AreEqual(original, widened.Hi);
            Assert.AreEqual(ddouble.Zero, widened.Lo);
            Assert.AreEqual(original, (ddouble)widened);
            Assert.IsTrue(ddouble.IsMinusZero((ddouble)(qdouble)ddouble.MinusZero));

            ddouble correction = double.ScaleB(1d, -108);
            qdouble value = new qdouble(1d, correction);
            ddouble expected = new ddouble(1d, (double)correction);
            Assert.AreEqual(expected, value.Hi);
            Assert.AreEqual(ddouble.Zero, value.Lo);
            Assert.AreEqual(expected, (ddouble)value);
        }

        [TestMethod]
        public void QuadDoubleDoubleTest() {
            foreach (double value in new[] { -3.25d, 0d, -0d, double.Epsilon, double.MaxValue,
                                             double.PositiveInfinity, double.NegativeInfinity, double.NaN }) {
                qdouble widened = value;
                long bits = BitConverter.DoubleToInt64Bits(value);
                Assert.AreEqual(bits, BitConverter.DoubleToInt64Bits((double)widened.Hi));
                Assert.AreEqual(ddouble.Zero, widened.Lo);
                Assert.AreEqual(bits, BitConverter.DoubleToInt64Bits((double)widened));
            }
        }

        [TestMethod]
        public void QuadDoubleDoubleRoundingTest() {
            ddouble midpoint = new ddouble(1d, double.ScaleB(1d, -53));
            double offset = double.ScaleB(1d, -108);

            Assert.AreEqual(1d, (double)(qdouble)midpoint);
            Assert.AreEqual(1d, (double)new qdouble(midpoint, -offset));
            Assert.AreEqual(double.BitIncrement(1d), (double)new qdouble(midpoint, offset));
            Assert.AreEqual(double.BitDecrement(-1d), (double)new qdouble(-midpoint, -offset));

            double near_max = double.ScaleB(1d, 969);
            Assert.AreEqual(double.MaxValue, (double)new qdouble(new ddouble(double.MaxValue, -near_max), 2d * near_max));
            Assert.AreEqual(double.PositiveInfinity, (double)new qdouble(double.MaxValue, 2d * near_max));
            ddouble just_below_midpoint = new ddouble(2d * near_max, -double.Epsilon);
            Assert.AreEqual(double.MaxValue, (double)new qdouble(double.MaxValue, just_below_midpoint));
            Assert.AreEqual(double.MinValue, (double)new qdouble(double.MinValue, -just_below_midpoint));
        }

        [TestMethod]
        public void QuadDoubleBitsTest() {
            const ulong b0 = 0x8000_0000_0000_0200uL, b1 = 1uL << 46, b2 = 1uL << 59, b3 = 1uL << 55;
            ddouble hi = new ddouble(1d, double.ScaleB(1d, -54) + double.ScaleB(1d, -81));
            ddouble lo = new ddouble(double.ScaleB(1d, -132), double.ScaleB(1d, -200));

            qdouble positive = (1, 0, b0, b1, b2, b3);
            Assert.AreEqual(hi, positive.Hi);
            Assert.AreEqual(lo, positive.Lo);

            qdouble negative = (-1, 3, b0, b1, b2, b3);
            Assert.AreEqual(-ddouble.Ldexp(hi, 3), negative.Hi);
            Assert.AreEqual(-ddouble.Ldexp(lo, 3), negative.Lo);
        }

        [TestMethod]
        public void QuadDoubleBitsRoundingTest() {
            const ulong b0 = 0x8000_0000_0000_0200uL, b1 = 1uL << 18, b2 = 1uL << 27;
            const ulong midpoint = 1uL << 38;
            ddouble hi = new ddouble(1d, double.ScaleB(1d, -54));
            double low = double.ScaleB(1d, -109), tail = double.ScaleB(1d, -164);
            qdouble even = new qdouble(hi, new ddouble(low, tail));
            qdouble next = new qdouble(hi, new ddouble(low, double.BitIncrement(tail)));

            Assert.AreEqual(even, (qdouble)(+1, 0, b0, b1, b2, midpoint - 1));
            Assert.AreEqual(even, (qdouble)(+1, 0, b0, b1, b2, midpoint));
            Assert.AreEqual(next, (qdouble)(+1, 0, b0, b1, b2, midpoint + 1));
            Assert.AreEqual(qdouble.CopySign(next, -1d), (qdouble)(-1, 0, b0, b1, b2, midpoint + 1));

            qdouble all_ones = (+1, 0, ulong.MaxValue, ulong.MaxValue, ulong.MaxValue, ulong.MaxValue);
            Assert.AreEqual(new qdouble(2d, -double.ScaleB(1d, -255)), all_ones);
        }

        [TestMethod]
        public void QuadDoubleBitsExponentTest() {
            const ulong top = 0x8000_0000_0000_0000uL, overflow = 0xFFFF_FFFF_FFFF_FC00uL;

            qdouble underflow = (-1, int.MinValue, top, 0uL, 0uL, 0uL);
            Assert.IsTrue(ddouble.IsMinusZero(underflow.Hi));
            Assert.AreEqual((qdouble)0d, (qdouble)(+1, -1075, top, 0uL, 0uL, 0uL));
            Assert.AreEqual((qdouble)(-double.Epsilon), (qdouble)(-1, -1075, top, 0uL, 0uL, 1uL));

            qdouble below = (+1, 1023, overflow - 1, ulong.MaxValue, ulong.MaxValue, ulong.MaxValue);
            qdouble midpoint = (+1, 1023, overflow, 0uL, 0uL, 0uL);
            qdouble above = (-1, int.MaxValue, top, 0uL, 0uL, 0uL);
            Assert.IsTrue(below > double.MaxValue);
            Assert.AreEqual(double.MaxValue, (double)below);
            Assert.AreEqual(double.PositiveInfinity, (double)midpoint);
            Assert.AreEqual(double.NegativeInfinity, (double)above);
        }

        [TestMethod]
        public void QuadDoubleBitsValidationTest() {
            qdouble zero = (0, 0, 0uL, 0uL, 0uL, 0uL);
            Assert.AreEqual(ddouble.Zero, zero.Hi);
            Assert.AreEqual(ddouble.Zero, zero.Lo);

            Assert.ThrowsExactly<ArgumentException>(() => { _ = (qdouble)(0, 1, 0uL, 0uL, 0uL, 0uL); });
            Assert.ThrowsExactly<ArgumentException>(() => { _ = (qdouble)(0, 0, 0uL, 0uL, 0uL, 1uL); });
            Assert.ThrowsExactly<ArgumentException>(() => { _ = (qdouble)(1, 0, 1uL, 0uL, 0uL, 0uL); });
        }

        [TestMethod]
        public void FloatCastNearMidpointTest() {
            double midpoint = 1d + double.ScaleB(1d, -24);

            Assert.AreEqual(1f, (float)(ddouble)double.BitDecrement(midpoint));
            Assert.AreEqual(1f, (float)(ddouble)midpoint);
            Assert.AreEqual(float.BitIncrement(1f), (float)(ddouble)double.BitIncrement(midpoint));
            AssertFloatMidpoint(midpoint, 1f, float.BitIncrement(1f), 1f);
            AssertFloatMidpoint(double.ScaleB(1d, -150), 0f, float.Epsilon, 0f);
            AssertFloatMidpoint(double.ScaleB(1d, 128) - double.ScaleB(1d, 103), float.MaxValue, float.PositiveInfinity, float.PositiveInfinity);

            static void AssertFloatMidpoint(double midpoint, float lower, float upper, float tie) {
                double offset = double.ScaleB(1d, double.ILogB(midpoint) - 80);
                ddouble below = new ddouble(midpoint, -offset), above = new ddouble(midpoint, offset);
                Assert.AreEqual(BitConverter.SingleToInt32Bits(lower), BitConverter.SingleToInt32Bits((float)below));
                Assert.AreEqual(BitConverter.SingleToInt32Bits(upper), BitConverter.SingleToInt32Bits((float)above));
                Assert.AreEqual(BitConverter.SingleToInt32Bits(tie), BitConverter.SingleToInt32Bits((float)(ddouble)midpoint));
                Assert.AreEqual(BitConverter.SingleToInt32Bits(-lower), BitConverter.SingleToInt32Bits((float)-below));
                Assert.AreEqual(BitConverter.SingleToInt32Bits(-upper), BitConverter.SingleToInt32Bits((float)-above));
            }
        }

        [TestMethod]
        public void BigIntegerTest() {
            Assert.AreEqual(0d, (double)(ddouble)(BigInteger)(0));
            Assert.AreEqual(1d, (double)(ddouble)(BigInteger)(1));
            Assert.AreEqual(-1d, (double)(ddouble)(BigInteger)(-1));
            Assert.AreEqual(1000d, (double)(ddouble)(BigInteger)(1000));
            Assert.AreEqual(-1000d, (double)(ddouble)(BigInteger)(-1000));

            Assert.AreEqual((ddouble)0x0000FFFFFFFFFFFFuL, (ddouble)(BigInteger)(0x0000FFFFFFFFFFFFuL));
            Assert.AreEqual((ddouble)0x0001000000000000uL, (ddouble)(BigInteger)(0x0001000000000000uL));
            Assert.AreEqual((ddouble)0x000FFFFFFFFFFFFFuL, (ddouble)(BigInteger)(0x000FFFFFFFFFFFFFuL));
            Assert.AreEqual((ddouble)0x0010000000000000uL, (ddouble)(BigInteger)(0x0010000000000000uL));
            Assert.AreEqual((ddouble)0x00FFFFFFFFFFFFFFuL, (ddouble)(BigInteger)(0x00FFFFFFFFFFFFFFuL));
            Assert.AreEqual((ddouble)0x0100000000000000uL, (ddouble)(BigInteger)(0x0100000000000000uL));
            Assert.AreEqual((ddouble)0x0FFFFFFFFFFFFFFFuL, (ddouble)(BigInteger)(0x0FFFFFFFFFFFFFFFuL));
            Assert.AreEqual((ddouble)0x1000000000000000uL, (ddouble)(BigInteger)(0x1000000000000000uL));

            Assert.AreEqual(ddouble.Ldexp((ddouble)0x0000FFFFFFFFFFFFuL, 50), (ddouble)((BigInteger)(0x0000FFFFFFFFFFFFuL) << 50));
            Assert.AreEqual(ddouble.Ldexp((ddouble)0x0001000000000000uL, 50), (ddouble)((BigInteger)(0x0001000000000000uL) << 50));
            Assert.AreEqual(ddouble.Ldexp((ddouble)0x000FFFFFFFFFFFFFuL, 50), (ddouble)((BigInteger)(0x000FFFFFFFFFFFFFuL) << 50));
            Assert.AreEqual(ddouble.Ldexp((ddouble)0x0010000000000000uL, 50), (ddouble)((BigInteger)(0x0010000000000000uL) << 50));
            Assert.AreEqual(ddouble.Ldexp((ddouble)0x00FFFFFFFFFFFFFFuL, 50), (ddouble)((BigInteger)(0x00FFFFFFFFFFFFFFuL) << 50));
            Assert.AreEqual(ddouble.Ldexp((ddouble)0x0100000000000000uL, 50), (ddouble)((BigInteger)(0x0100000000000000uL) << 50));
            Assert.AreEqual(ddouble.Ldexp((ddouble)0x0FFFFFFFFFFFFFFFuL, 50), (ddouble)((BigInteger)(0x0FFFFFFFFFFFFFFFuL) << 50));
            Assert.AreEqual(ddouble.Ldexp((ddouble)0x1000000000000000uL, 50), (ddouble)((BigInteger)(0x1000000000000000uL) << 50));
        }

        [TestMethod]
        public void LongTest() {
            Assert.AreEqual(0d, (double)(ddouble)(0L));
            Assert.AreEqual(1d, (double)(ddouble)(1L));
            Assert.AreEqual(-1d, (double)(ddouble)(-1L));
            Assert.AreEqual(1000d, (double)(ddouble)(1000L));
            Assert.AreEqual(-1000d, (double)(ddouble)(-1000L));

            foreach (long v in new long[] { 0x0000FFFFFFFFFFFFL, 0x000FFFFFFFFFFFFFL, 0x00FFFFFFFFFFFFFFL, 0x0FFFFFFFFFFFFFFFL }) {
                Assert.AreEqual(1d, (ddouble)(v + 1) - (ddouble)v);
                Assert.AreEqual(-1d, (ddouble)(v - 1) - (ddouble)v);
            }

            foreach (long v in new long[] { -0x0000FFFFFFFFFFFFL, -0x000FFFFFFFFFFFFFL, -0x00FFFFFFFFFFFFFFL, -0x0FFFFFFFFFFFFFFFL }) {
                Assert.AreEqual(1d, (ddouble)(v + 1) - (ddouble)v);
                Assert.AreEqual(-1d, (ddouble)(v - 1) - (ddouble)v);
            }

            Assert.AreEqual(long.MaxValue, (long)(ddouble)long.MaxValue);
            Assert.AreEqual(long.MinValue, (long)(ddouble)long.MinValue);
            Assert.AreEqual(0L, (long)(ddouble)0);
            Assert.AreEqual(-1L, (long)(ddouble)(-1));

            Assert.AreEqual((ddouble)0, ((ddouble)long.MaxValue) - ddouble.Floor((ddouble)long.MaxValue));
            Assert.AreEqual((ddouble)0, ((ddouble)long.MinValue) - ddouble.Floor((ddouble)long.MinValue));

            Assert.ThrowsExactly<OverflowException>(() => {
                long n = (long)ddouble.PositiveInfinity;
            });
            Assert.ThrowsExactly<OverflowException>(() => {
                long n = (long)ddouble.NegativeInfinity;
            });
            Assert.ThrowsExactly<InvalidCastException>(() => {
                long n = (long)ddouble.NaN;
            });
            Assert.ThrowsExactly<OverflowException>(() => {
                long n = (long)(((ddouble)long.MaxValue) + 1);
            });
            Assert.ThrowsExactly<OverflowException>(() => {
                long n = (long)(((ddouble)long.MinValue) - 1);
            });
        }

        [TestMethod]
        public void ULongTest() {
            Assert.AreEqual(0d, (double)(ddouble)(0uL));
            Assert.AreEqual(1d, (double)(ddouble)(1uL));
            Assert.AreEqual(1000d, (double)(ddouble)(1000uL));

            foreach (ulong v in new ulong[] { 0x0000FFFFFFFFFFFFuL, 0x000FFFFFFFFFFFFFuL, 0x00FFFFFFFFFFFFFFuL, 0x0FFFFFFFFFFFFFFFuL }) {
                Assert.AreEqual(1d, (ddouble)(v + 1) - (ddouble)v);
                Assert.AreEqual(-1d, (ddouble)(v - 1) - (ddouble)v);
            }

            Assert.AreEqual(ulong.MaxValue, (ulong)(ddouble)ulong.MaxValue);
            Assert.AreEqual(ulong.MinValue, (ulong)(ddouble)ulong.MinValue);

            Assert.AreEqual((ddouble)0, ((ddouble)ulong.MaxValue) - ddouble.Floor((ddouble)ulong.MaxValue));
            Assert.AreEqual((ddouble)0, ((ddouble)ulong.MinValue) - ddouble.Floor((ddouble)ulong.MinValue));

            Assert.ThrowsExactly<OverflowException>(() => {
                ulong n = (ulong)ddouble.PositiveInfinity;
            });
            Assert.ThrowsExactly<OverflowException>(() => {
                ulong n = (ulong)ddouble.NegativeInfinity;
            });
            Assert.ThrowsExactly<InvalidCastException>(() => {
                ulong n = (ulong)ddouble.NaN;
            });
            Assert.ThrowsExactly<OverflowException>(() => {
                ulong n = (ulong)(((ddouble)ulong.MaxValue) + 1);
            });
            Assert.ThrowsExactly<OverflowException>(() => {
                ulong n = (ulong)(((ddouble)ulong.MinValue) - 1);
            });
        }

        [TestMethod]
        public void IntTest() {
            Assert.AreEqual(0d, (double)(ddouble)(0));
            Assert.AreEqual(1d, (double)(ddouble)(1));
            Assert.AreEqual(-1d, (double)(ddouble)(-1));
            Assert.AreEqual(1000d, (double)(ddouble)(1000));
            Assert.AreEqual(-1000d, (double)(ddouble)(-1000));

            foreach (int v in new int[] { 0x0000FFFF, 0x000FFFFF, 0x00FFFFFF, 0x0FFFFFFF }) {
                Assert.AreEqual(1d, (ddouble)(v + 1) - (ddouble)v);
                Assert.AreEqual(-1d, (ddouble)(v - 1) - (ddouble)v);
            }

            foreach (int v in new int[] { -0x0000FFFF, -0x000FFFFF, -0x00FFFFFF, -0x0FFFFFFF }) {
                Assert.AreEqual(1d, (ddouble)(v + 1) - (ddouble)v);
                Assert.AreEqual(-1d, (ddouble)(v - 1) - (ddouble)v);
            }

            Assert.AreEqual(int.MaxValue, (int)(ddouble)int.MaxValue);
            Assert.AreEqual(int.MinValue, (int)(ddouble)int.MinValue);

            Assert.AreEqual((ddouble)0, ((ddouble)int.MaxValue) - ddouble.Floor((ddouble)int.MaxValue));
            Assert.AreEqual((ddouble)0, ((ddouble)int.MinValue) - ddouble.Floor((ddouble)int.MinValue));

            Assert.ThrowsExactly<OverflowException>(() => {
                int n = (int)ddouble.PositiveInfinity;
            });
            Assert.ThrowsExactly<OverflowException>(() => {
                int n = (int)ddouble.NegativeInfinity;
            });
            Assert.ThrowsExactly<InvalidCastException>(() => {
                int n = (int)ddouble.NaN;
            });
            Assert.ThrowsExactly<OverflowException>(() => {
                int n = (int)(((ddouble)int.MaxValue) + 1);
            });
            Assert.ThrowsExactly<OverflowException>(() => {
                int n = (int)(((ddouble)int.MinValue) - 1);
            });

            Assert.AreEqual((ddouble)int.MaxValue, (ddouble)(double)int.MaxValue);
            Assert.AreEqual((ddouble)int.MinValue, (ddouble)(double)int.MinValue);

            Random random = new Random(1234);
            for (int i = 0; i < 4096; i++) {
                int n = random.Next();

                Assert.AreEqual((ddouble)(n), (ddouble)(double)(n), (n).ToString());
                Assert.AreEqual((ddouble)(-n), (ddouble)(double)(-n), (-n).ToString());
            }
        }

        [TestMethod]
        public void UIntTest() {
            Assert.AreEqual(0d, (double)(ddouble)(0u));
            Assert.AreEqual(1d, (double)(ddouble)(1u));
            Assert.AreEqual(1000d, (double)(ddouble)(1000u));

            foreach (int v in new int[] { 0x0000FFFF, 0x000FFFFF, 0x00FFFFFF, 0x0FFFFFFF }) {
                Assert.AreEqual(1d, (ddouble)(v + 1) - (ddouble)v);
                Assert.AreEqual(-1d, (ddouble)(v - 1) - (ddouble)v);
            }

            Assert.AreEqual(uint.MaxValue, (uint)(ddouble)uint.MaxValue);
            Assert.AreEqual(uint.MinValue, (uint)(ddouble)uint.MinValue);

            Assert.AreEqual((ddouble)0, ((ddouble)uint.MaxValue) - ddouble.Floor((ddouble)uint.MaxValue));
            Assert.AreEqual((ddouble)0, ((ddouble)uint.MinValue) - ddouble.Floor((ddouble)uint.MinValue));

            Assert.ThrowsExactly<OverflowException>(() => {
                uint n = (uint)ddouble.PositiveInfinity;
            });
            Assert.ThrowsExactly<OverflowException>(() => {
                uint n = (uint)ddouble.NegativeInfinity;
            });
            Assert.ThrowsExactly<InvalidCastException>(() => {
                uint n = (uint)ddouble.NaN;
            });
            Assert.ThrowsExactly<OverflowException>(() => {
                uint n = (uint)(((ddouble)uint.MaxValue) + 1);
            });
            Assert.ThrowsExactly<OverflowException>(() => {
                uint n = (uint)(((ddouble)uint.MinValue) - 1);
            });
        }

        [TestMethod]
        public void DecimalTest() {
            for (decimal x = -0.01m; x <= 0.01m; x += 0.00001m) {
                ddouble y = (ddouble)x;
                decimal z = (decimal)y;

                Console.WriteLine(y);
                Assert.AreEqual(x, z, x.ToString());
                Assert.IsLessThanOrEqualTo(8, y.ToString().Length);

            }

            for (decimal x = -10.00m; x <= 10.00m; x += 0.01m) {
                ddouble y = (ddouble)x;
                decimal z = (decimal)y;

                Console.WriteLine(y);
                Assert.AreEqual(x, z, x.ToString());
                Assert.IsLessThanOrEqualTo(5, y.ToString().Length);
            }

            for (decimal x = -10000m; x <= 10000m; x += 10m) {
                ddouble y = (ddouble)x;
                decimal z = (decimal)y;

                Console.WriteLine(y);
                Assert.AreEqual(x, z, x.ToString());
                Assert.IsLessThanOrEqualTo(6, y.ToString().Length);
            }

            for (int i = 1; i <= 1000; i++) {
                decimal x = 1m / i;
                ddouble y = (ddouble)x;
                decimal z = (decimal)y;

                Console.WriteLine(x);
                Console.WriteLine(y);

                Assert.AreEqual(x, z, x.ToString());
            }

            double v = 1;
            decimal d = 1;
            for (int i = 0; i < 24; i++) {
                ddouble x = (ddouble)d;
                ddouble zero = x - v;

                PrecisionAssert.AreEqual(0d, zero, $"{d}, {v}, {zero}");

                v /= 2;
                d /= 2;
            }
        }

        [TestMethod]
        public void DecimalConversionAtRangeLimitsTest() {
            Assert.AreEqual(decimal.MaxValue, (decimal)(ddouble)decimal.MaxValue);
            Assert.AreEqual(decimal.MinValue, (decimal)(ddouble)decimal.MinValue);
            ddouble max = decimal.MaxValue;
            Assert.AreEqual(decimal.MaxValue, (decimal)ddouble.BitDecrement(max));
            Assert.AreEqual(decimal.MinValue, (decimal)-ddouble.BitDecrement(max));
            foreach (ddouble magnitude in new ddouble[] { ddouble.BitIncrement(max), double.ScaleB(1d, 96) }) {
                Assert.ThrowsExactly<OverflowException>(() => _ = (decimal)magnitude);
                Assert.ThrowsExactly<OverflowException>(() => _ = (decimal)-magnitude);
            }
        }

        [TestMethod]
        [DataRow(double.NaN)]
        [DataRow(double.PositiveInfinity)]
        [DataRow(double.NegativeInfinity)]
        public void DecimalConversionRejectsNonFiniteValuesTest(double value) {
            Assert.ThrowsExactly<OverflowException>(() => _ = (decimal)(ddouble)value);
        }

        [TestMethod]
        [DataRow(0, 0x8000000000000000ul, 0ul)]
        [DataRow(0, 0ul, 1ul)]
        [DataRow(1, 0x7FFFFFFFFFFFFFFFul, ulong.MaxValue)]
        [DataRow(-1, 0ul, 0ul)]
        public void Bits128InvalidEncodingTest(int sign, ulong high, ulong low) {
            Assert.ThrowsExactly<ArgumentException>(() => _ = (ddouble)(sign, 0, high, low));
        }

        [TestMethod]
        public void Bits128Test() {
            Assert.AreEqual((ddouble)0, (ddouble)(0, 0, 0ul, 0ul));
            Assert.ThrowsExactly<ArgumentException>(() => _ = (ddouble)(0, 1, 0ul, 0ul));

            ddouble v1 = (+1, 0, 0x8000000000000000uL, 0x0000000000000000uL);
            ddouble v2 = (+1, 0, 0x8000000000000000uL, 0x0000000000800000uL);
            ddouble v3 = (+1, 0, 0x8000000000000000uL, 0x00000000007FFFFFuL);
            ddouble v4 = (+1, +1, 0x8000000000000000uL, 0x0000000000000000uL);
            ddouble v5 = (+1, -1, 0xFFFFFFFFFFFFFFFFuL, 0xFFFFFFFFFF000000uL);
            ddouble v6 = (-1, 0, 0x8000000000000000uL, 0x0000000000000000uL);
            ddouble v7 = (+1, 0, 0xC90FDAA22168C234uL, 0xC4C6628B80DC1CD1uL);
            ddouble v8 = (+1, 0, 0x8000000000000000uL, 0x00000000003FFFFFuL);
            ddouble v9 = (+1, -1, 0xFFFFFFFFFFFFFFFFuL, 0xFFFFFFFFFF3FFFFFuL);
            ddouble v10 = (+1, -1, 0xFFFFFFFFFFFFFFFFuL, 0xFFFFFFFFFF4FFFFFuL);
            ddouble v11 = (+1, -1, 0xFFFFFFFFFFFFFFFFuL, 0xFFFFFFFFFF8FFFFFuL);
            ddouble v12 = (+1, -1, 0xFFFFFFFFFFFFFFFFuL, 0xFFFFFFFFFFCFFFFFuL);
            ddouble v13 = (+1, -1, 0xFFFFFFFFFFFFFFFFuL, 0xFFFFFFFFFFFFFFFFuL);

            BigInteger n = ((((BigInteger)(0xC90FDAA22168C234uL) << 40) + 0xC4C6628B80uL) << 1) + 2;
            BigInteger m = FloatSplitter.Split(v7).mantissa;

            Assert.AreEqual(n, m);
            Assert.AreEqual(1u, FloatSplitter.Split(v2).mantissa - FloatSplitter.Split(v1).mantissa);

            Assert.AreEqual(1, v1);
            Assert.AreNotEqual(v2, v1);
            Assert.AreEqual(v2, v3);
            Assert.AreEqual(2, v4);
            Assert.AreNotEqual(v1, v5);
            Assert.AreEqual(-1, v6);
            Assert.AreEqual(1, v8);
            Assert.AreNotEqual(1, v9);
            Assert.AreNotEqual(1, v10);
            Assert.AreNotEqual(1, v11);
            Assert.AreEqual(1, v12);
            Assert.AreEqual(1, v13);
        }
    }
}
