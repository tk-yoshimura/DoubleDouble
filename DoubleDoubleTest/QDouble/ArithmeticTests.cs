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

            qdouble unnormalized_zero = new qdouble(double.MaxValue, -double.MaxValue);
            sum = unnormalized_zero + unnormalized_zero;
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
    }
}
