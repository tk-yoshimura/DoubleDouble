using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace DoubleDoubleTest.QDouble {
    [TestClass]
    public class ArithmeticTests {
        [TestMethod]
        public void AddTest() {
            double t = double.ScaleB(1d, -54), u = double.ScaleB(1d, -110);
            ddouble head = new ddouble(1d, t);
            qdouble a = new qdouble(head, u), b = new qdouble(head, 2d * u);

            qdouble sum = a + b;
            Assert.AreEqual(new ddouble(2d, 2d * t), sum.Hi);
            Assert.AreEqual((ddouble)(3d * u), sum.Lo);

            qdouble widened = head, small = (ddouble)u;
            sum = widened + small;
            Assert.AreEqual(head, sum.Hi);
            Assert.AreEqual((ddouble)u, sum.Lo);

            qdouble zero = new qdouble(double.MaxValue, -double.MaxValue);
            sum = zero + zero;
            Assert.AreEqual(ddouble.Zero, sum.Hi);
            Assert.AreEqual(ddouble.Zero, sum.Lo);
        }

        [TestMethod]
        public void SubTest() {
            double t = double.ScaleB(1d, -110), u = double.ScaleB(1d, -170);
            qdouble a = new qdouble(1d, new ddouble(t, u)), b = new qdouble(1d, t);

            qdouble difference = a - b;
            Assert.AreEqual((ddouble)u, difference.Hi);
            Assert.AreEqual(ddouble.Zero, difference.Lo);

            difference = b - a;
            Assert.AreEqual((ddouble)(-u), difference.Hi);
            Assert.AreEqual(ddouble.Zero, difference.Lo);
        }

        [TestMethod]
        public void MulTest() {
            double t = double.ScaleB(1d, -54), u = double.ScaleB(1d, -110);
            qdouble widened = new ddouble(1d, t);
            qdouble product = widened * widened;
            Assert.AreEqual(new ddouble(1d, 2d * t), product.Hi);
            Assert.AreEqual((ddouble)(t * t), product.Lo);

            qdouble a = new qdouble(new ddouble(1d, t), u);
            qdouble b = new qdouble(new ddouble(1d, -t), -u);
            product = a * b;
            Assert.AreEqual(new ddouble(1d, -t * t), product.Hi);
            Assert.AreEqual(new ddouble(-2d * t * u, -u * u), product.Lo);

            double half_ulp = double.ScaleB(1d, -53);
            qdouble near_tie = new ddouble(1.5d, double.BitDecrement(half_ulp));
            product = near_tie * near_tie;
            Assert.AreEqual(new ddouble(2.25d + 4d * half_ulp, -half_ulp - double.ScaleB(1d, -105)), product.Hi);
            Assert.AreEqual(new ddouble(-double.ScaleB(1d, -158), double.ScaleB(1d, -212)), product.Lo);
        }

        [TestMethod]
        public void DivTest() {
            qdouble one = ddouble.One, three = (ddouble)3d;

            double third = 1d / 3d;
            ddouble expected_hi = new ddouble(third, double.ScaleB(third, -54));
            qdouble quotient = one / three;
            Assert.AreEqual(expected_hi, quotient.Hi);
            Assert.AreEqual(ddouble.Ldexp(expected_hi, -108), quotient.Lo);

            double t = double.ScaleB(1d, -54), u = double.ScaleB(1d, -110);
            qdouble a = new qdouble(new ddouble(1d, t), u);
            qdouble two = (ddouble)2d;
            quotient = a / two;
            Assert.AreEqual(new ddouble(0.5d, 0.5d * t), quotient.Hi);
            Assert.AreEqual((ddouble)(0.5d * u), quotient.Lo);

            quotient = new qdouble(0d, 6d) / new qdouble(1d, 2d);
            Assert.AreEqual((ddouble)2d, quotient.Hi);
            Assert.AreEqual(ddouble.Zero, quotient.Lo);

            quotient = new qdouble(new ddouble(2d, 2d * t), 2d * u) / a;
            Assert.AreEqual((ddouble)2d, quotient.Hi);
            Assert.AreEqual(ddouble.Zero, quotient.Lo);
        }

        [TestMethod]
        public void RemainderPreservesLowComponentAndDividendSignTest() {
            double offset = double.ScaleB(1d, -150);
            qdouble dividend = new qdouble(7.25d, offset), divisor = 3d;
            qdouble expected = new qdouble(1.25d, offset);

            Assert.AreEqual(expected, dividend % divisor);
            Assert.AreEqual(expected, dividend % -divisor);
            Assert.AreEqual(-expected, -dividend % divisor);
            Assert.AreEqual(-expected, -dividend % -divisor);
            Assert.IsTrue(qdouble.IsPlusZero((qdouble)6d % divisor));
            Assert.IsTrue(qdouble.IsMinusZero((qdouble)(-6d) % divisor));
        }

        [TestMethod]
        public void RemainderReducesLargeLowComponentsWithScalarDivisorTest() {
            const double divisor = 3d;
            double head = double.ScaleB(1d, 80);

            // 2^80 mod 3 is 1. Each delta is preserved exactly in the low word.
            foreach (double component in new[] { double.BitDecrement(divisor), divisor, double.BitIncrement(divisor) }) {
                qdouble dividend = new(head, component);
                qdouble expected = new(1d, component - divisor);
                Assert.AreEqual(expected, dividend % (qdouble)divisor);
                Assert.AreEqual(-expected, -dividend % (qdouble)(-divisor));
            }

            double multiple = divisor * head, tail = double.ScaleB(1d, -120);
            qdouble opposite_sign = new(multiple, -0.25d);
            qdouble exact_multiple = new(multiple, divisor);
            qdouble just_below = new(new ddouble(head, 2d), -tail);
            qdouble below_divisor = new(divisor, -tail);

            Assert.AreEqual((qdouble)2.75d, opposite_sign % (qdouble)divisor);
            Assert.AreEqual((qdouble)(-2.75d), -opposite_sign % (qdouble)divisor);
            Assert.IsTrue(qdouble.IsPlusZero(exact_multiple % (qdouble)divisor));
            Assert.IsTrue(qdouble.IsMinusZero(-exact_multiple % (qdouble)divisor));
            Assert.AreEqual(below_divisor, just_below % (qdouble)divisor);
            Assert.AreEqual(-below_divisor, -just_below % (qdouble)divisor);
        }

        [TestMethod]
        public void RemainderWithZeroAndNonFiniteOperandsTest() {
            qdouble finite = new qdouble(-7.25d, double.ScaleB(1d, -150));

            Assert.AreEqual(finite, finite % qdouble.PositiveInfinity);
            Assert.AreEqual(finite, finite % qdouble.NegativeInfinity);
            Assert.IsTrue(qdouble.IsPlusZero(qdouble.Zero % finite));
            Assert.IsTrue(qdouble.IsMinusZero(qdouble.MinusZero % finite));
            Assert.IsTrue(qdouble.IsNaN(qdouble.MinusZero % qdouble.Zero));
            Assert.IsTrue(qdouble.IsNaN(qdouble.PositiveInfinity % qdouble.PositiveInfinity));
            Assert.IsTrue(qdouble.IsNaN(finite % qdouble.NaN));
        }

        [TestMethod]
        public void FastModPower2RecombinesBothComponentsTest() {
            double tail = double.ScaleB(1d, -160);
            qdouble value = new(new ddouble(double.ScaleB(1d, 300), -0.125d), tail);
            qdouble mod = 2d, expected = new(1.875d, tail);

            Assert.AreEqual(expected, qdouble.FastModPower2(value, 1, 2d));
            Assert.AreEqual(-expected, qdouble.FastModPower2(-value, 1, 2d));
            Assert.AreEqual(expected, value % mod);
            Assert.AreEqual(-expected, -value % -mod);
        }

        [TestMethod]
        public void RemainderWithExtendedDivisorTest() {
            qdouble divisor = new(3.5d, double.ScaleB(1d, -120));
            qdouble remainder = 0.25d;
            qdouble ordinary = divisor * 3d + remainder;
            qdouble large = qdouble.Ldexp(divisor, 120) + remainder;

            Assert.AreEqual(remainder, ordinary % divisor);
            Assert.AreEqual(remainder, large % divisor);
            Assert.AreEqual(-remainder, -large % -divisor);
        }

        [TestMethod]
        public void RemainderRetainsThirdWordOfDivisorAcrossQuotientChunksTest() {
            double middle = double.ScaleB(1d, -60), tail = double.ScaleB(1d, -130);
            qdouble divisor = new(new ddouble(1.75d, middle), tail);
            Assert.IsFalse(ddouble.IsZero(divisor.Lo));

            // Six has quotient three. Each term in the residual is exact.
            qdouble expected = new(new ddouble(0.75d, -3d * middle), -3d * tail);
            Assert.AreEqual(expected, (qdouble)6d % divisor);
            Assert.AreEqual(-expected, (qdouble)(-6d) % -divisor);

            qdouble single = new(new ddouble(0.5d, -middle), -tail);
            Assert.AreEqual(single, (qdouble)2.25d % divisor);
            Assert.AreEqual(-single, (qdouble)(-2.25d) % -divisor);

            // The dividend is 2^70 times the divisor plus one quarter.
            qdouble large = new(new ddouble(double.ScaleB(1.75d, 70), double.ScaleB(middle, 70)),
                new ddouble(0.25d, double.ScaleB(tail, 70)));
            Assert.AreEqual((qdouble)0.25d, large % divisor);
            Assert.AreEqual((qdouble)(-0.25d), -large % -divisor);
        }

        [TestMethod]
        public void RemainderReturnsDividendBelowScalarOrExtendedDivisorTest() {
            double offset = double.ScaleB(1d, -60);
            qdouble small = new(0.5d, offset), extended = new(1d, offset);
            Assert.AreEqual(small, small % (qdouble)1d);
            Assert.AreEqual(-small, -small % -extended);
        }

        [TestMethod]
        public void RemainderCorrectsBothDirectionsOfQuotientRoundingTest() {
            double offset = double.ScaleB(1d, -60);
            qdouble above_one = new(1d, offset), below_one = new(1d, -offset);
            Assert.AreEqual(below_one, (qdouble)2d % above_one);
            Assert.AreEqual(-below_one, (qdouble)(-2d) % -above_one);

            // The binary64 head of three times this divisor rounds down.
            double head = 1.5d + double.ScaleB(6d, -52);
            qdouble divisor = new(head, -offset), exact_multiple = divisor * 3d;
            Assert.IsTrue(qdouble.IsPlusZero(exact_multiple % divisor));
            Assert.IsTrue(qdouble.IsMinusZero(-exact_multiple % divisor));
        }

        [TestMethod]
        public void RemainderRetainsSubnormalTailWhenTrialProductOverflowsTest() {
            double head = double.MaxValue / 3d;
            qdouble dividend = double.MaxValue, divisor = new(head, double.Epsilon);
            // The exact quotient is two, and the subtraction of the two binary64 heads is exact.
            qdouble expected = new(double.MaxValue - 2d * head, -2d * double.Epsilon);
            qdouble positive = dividend % divisor, negative = -dividend % -divisor;
            Assert.AreEqual(expected.Hi, positive.Hi, $"Expected low word {expected.Hi.Lo:R}, actual {positive.Hi.Lo:R}.");
            Assert.AreEqual(expected.Lo, positive.Lo);
            Assert.AreEqual(-expected, negative);
        }

        [TestMethod]
        public void SpecialValuesTest() {
            qdouble zero = ddouble.Zero, minus_zero = ddouble.MinusZero;
            qdouble one = ddouble.One, infinity = ddouble.PositiveInfinity;
            qdouble negative_infinity = ddouble.NegativeInfinity;

            Assert.IsTrue(ddouble.IsMinusZero((minus_zero + minus_zero).Hi));
            Assert.IsTrue(ddouble.IsPositiveInfinity((infinity - one).Hi));
            Assert.IsTrue(ddouble.IsNaN((infinity + negative_infinity).Hi));
            Assert.IsTrue(ddouble.IsNaN((infinity * zero).Hi));
            Assert.IsTrue(ddouble.IsMinusZero((minus_zero * one).Hi));
            Assert.IsTrue(ddouble.IsNegativeInfinity((one / minus_zero).Hi));
            Assert.IsTrue(ddouble.IsNaN((zero / zero).Hi));
        }

        [TestMethod]
        public void MixedMultiplicationSpecialValuesTest() {
            Assert.IsTrue(qdouble.IsNegativeInfinity(qdouble.NegativeInfinity * 2d));
            Assert.IsTrue(qdouble.IsNaN(qdouble.PositiveInfinity * ddouble.Zero));
            Assert.IsTrue(qdouble.IsMinusZero(qdouble.One * -0d));
            Assert.IsTrue(qdouble.IsMinusZero(qdouble.One * ddouble.MinusZero));
        }

        [TestMethod]
        public void CheckedIncrementAndDecrementTest() {
            qdouble fraction = new qdouble(3d, double.ScaleB(1d, -160));
            qdouble value = fraction;

            Assert.AreEqual(new qdouble(4d, double.ScaleB(1d, -160)), checked(++value));
            Assert.AreEqual(fraction, checked(--value));

            qdouble infinity = qdouble.PositiveInfinity;
            Assert.ThrowsExactly<ArithmeticException>(() => _ = checked(++infinity));
        }

        [TestMethod]
        public void MixedOperatorsTest() {
            foreach (string name in new[] { "op_Addition", "op_Subtraction", "op_Multiply", "op_Division" }) {
                foreach (Type scalar in new[] { typeof(ddouble), typeof(double) }) {
                    Assert.IsNotNull(typeof(qdouble).GetMethod(name, [typeof(qdouble), scalar]));
                    Assert.IsNotNull(typeof(qdouble).GetMethod(name, [scalar, typeof(qdouble)]));
                }
            }
        }

        [TestMethod]
        public void MixedAddTest() {
            double t = double.ScaleB(1d, -54), u = double.ScaleB(1d, -110);
            ddouble scalar = new ddouble(1d, t);
            qdouble value = new qdouble(scalar, u);
            ddouble expected_hi = new ddouble(2d, 2d * t);

            AssertParts(expected_hi, u, value + scalar);
            AssertParts(expected_hi, u, scalar + value);
        }

        [TestMethod]
        public void MixedSubTest() {
            ddouble scalar = new ddouble(1d, double.ScaleB(1d, -54));
            ddouble u = double.ScaleB(1d, -110);
            qdouble value = new qdouble(scalar, u);

            AssertParts(u, ddouble.Zero, value - scalar);
            AssertParts(-u, ddouble.Zero, scalar - value);
        }

        [TestMethod]
        public void MixedMulTest() {
            double t = double.ScaleB(1d, -54), u = double.ScaleB(1d, -110);
            ddouble scalar = new ddouble(1d, -t);
            qdouble value = new qdouble(new ddouble(1d, t), u);
            ddouble expected_hi = new ddouble(1d, u - t * t), expected_lo = -t * u;

            AssertParts(expected_hi, expected_lo, value * scalar);
            AssertParts(expected_hi, expected_lo, scalar * value);
            Assert.IsTrue(ddouble.IsMinusZero((value * ddouble.MinusZero).Hi));
            Assert.IsTrue(ddouble.IsMinusZero((ddouble.MinusZero * value).Hi));
        }

        [TestMethod]
        public void MixedDivTest() {
            double t = double.ScaleB(1d, -54), u = double.ScaleB(1d, -110);
            qdouble value = new qdouble(new ddouble(1d, t), u);
            ddouble two = 2d;
            AssertParts(new ddouble(0.5d, 0.5d * t), 0.5d * u, value / two);

            // (1 - t) * (1 + t + t²) = 1 - t³.
            qdouble divisor = new qdouble(new ddouble(1d, t), t * t);
            double t3 = t * t * t;
            AssertParts(new ddouble(1d, -t), new ddouble(t3, -t3 * t), ddouble.One / divisor);

            qdouble minus_zero = ddouble.MinusZero;
            Assert.IsTrue(ddouble.IsNegativeInfinity((value / ddouble.MinusZero).Hi));
            Assert.IsTrue(ddouble.IsNegativeInfinity((ddouble.One / minus_zero).Hi));
        }

        [TestMethod]
        public void DoubleAddTest() {
            double t = double.ScaleB(1d, -54), u = double.ScaleB(1d, -110);
            qdouble value = new qdouble(new ddouble(1d, t), u);
            ddouble expected_hi = new ddouble(2d, t);

            AssertParts(expected_hi, u, value + 1d);
            AssertParts(expected_hi, u, 1d + value);

            Assert.IsTrue(qdouble.IsMinusZero(qdouble.MinusZero + (-0d)));
            Assert.IsTrue(qdouble.IsMinusZero(-0d + qdouble.MinusZero));
            Assert.IsTrue(qdouble.IsNaN(qdouble.PositiveInfinity + double.NegativeInfinity));
        }

        [TestMethod]
        public void DoubleSubTest() {
            double t = double.ScaleB(1d, -54), u = double.ScaleB(1d, -110);
            qdouble value = new qdouble(new ddouble(1d, t), u);

            AssertParts(new ddouble(t, u), ddouble.Zero, value - 1d);
            AssertParts(new ddouble(-t, -u), ddouble.Zero, 1d - value);

            Assert.IsTrue(qdouble.IsMinusZero(qdouble.MinusZero - 0d));
            Assert.IsTrue(qdouble.IsMinusZero(-0d - qdouble.Zero));
            Assert.IsTrue(qdouble.IsPlusZero(1d - qdouble.One));
        }

        [TestMethod]
        public void DoubleMulTest() {
            double t = double.ScaleB(1d, -54), u = double.ScaleB(1d, -110);
            double scalar = double.BitIncrement(1d);
            qdouble value = new qdouble(new ddouble(1d, t), u);
            ddouble expected_hi = new ddouble(scalar, t * scalar), expected_lo = u * scalar;

            AssertParts(expected_hi, expected_lo, value * scalar);
            AssertParts(expected_hi, expected_lo, scalar * value);
            Assert.IsTrue(ddouble.IsMinusZero((value * -0d).Hi));
            Assert.IsTrue(ddouble.IsMinusZero((-0d * value).Hi));
        }

        [TestMethod]
        public void DoubleDivTest() {
            double t = double.ScaleB(1d, -54), u = double.ScaleB(1d, -110);
            qdouble value = new qdouble(new ddouble(1d, t), u);
            AssertParts(new ddouble(0.5d, 0.5d * t), 0.5d * u, value / 2d);

            // (1 - t) * (1 + t + t²) = 1 - t³.
            qdouble divisor = new qdouble(new ddouble(1d, t), t * t);
            double t3 = t * t * t;
            AssertParts(new ddouble(1d, -t), new ddouble(t3, -t3 * t), 1d / divisor);

            qdouble minus_zero = -0d;
            Assert.IsTrue(ddouble.IsNegativeInfinity((value / -0d).Hi));
            Assert.IsTrue(ddouble.IsNegativeInfinity((1d / minus_zero).Hi));
        }

        [TestMethod]
        public void MixedIntegerPrecisionTest() {
            qdouble zero = 0d, one = 1d;
            long signed = (1L << 53) + 1L;
            ulong unsigned = ulong.MaxValue;

            AssertParts(signed, ddouble.Zero, zero + signed);
            AssertParts(unsigned, ddouble.Zero, unsigned - zero);
            AssertParts(unsigned, ddouble.Zero, one * unsigned);
            AssertParts(signed, ddouble.Zero, signed / one);
        }

        private static void AssertParts(ddouble expected_hi, ddouble expected_lo, qdouble actual) {
            Assert.AreEqual(expected_hi, actual.Hi);
            Assert.AreEqual(expected_lo, actual.Lo);
        }
    }
}
