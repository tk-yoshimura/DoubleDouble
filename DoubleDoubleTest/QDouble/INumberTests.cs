using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;

namespace DoubleDoubleTest.QDouble {
    [TestClass]
    public class INumberTests {
        [TestMethod]
        public void GenericOperatorsTest() {
            Assert.AreEqual((qdouble)2d, GenericRemainder((qdouble)4d));
            Assert.AreEqual(2, Radix<qdouble>());
            Assert.AreEqual(qdouble.Zero, qdouble.AdditiveIdentity);
            Assert.AreEqual(qdouble.One, qdouble.MultiplicativeIdentity);
            Assert.AreEqual(qdouble.MinusOne, qdouble.NegativeOne);

            qdouble large = new qdouble(double.ScaleB(1d, 1022), 1d);
            Assert.AreEqual((qdouble)2d, large % (qdouble)3d);
            Assert.AreEqual((qdouble)(-2d), -large % (qdouble)3d);
            Assert.IsTrue(qdouble.IsMinusZero((qdouble)(-6d) % (qdouble)3d));
            Assert.AreSame(large, large % qdouble.PositiveInfinity);
            Assert.IsTrue(qdouble.IsNaN(large % qdouble.Zero));

            qdouble sparse = new qdouble(new ddouble(double.ScaleB(1d, 300), double.ScaleB(1d, 240)),
                                       new ddouble(double.ScaleB(1d, 180), double.ScaleB(1d, 120)));
            Assert.ThrowsExactly<ArithmeticException>(() => _ = checked(++sparse));
        }

        [TestMethod]
        public void ClassificationTest() {
            qdouble near_one = new qdouble(1d, -double.ScaleB(1d, -170));
            qdouble odd = new qdouble(double.ScaleB(1d, 300), 1d);
            Assert.IsFalse(qdouble.IsInteger(near_one));
            Assert.IsTrue(qdouble.IsOddInteger(odd));
            Assert.IsTrue(qdouble.IsOddInteger(-odd));
            Assert.IsFalse(qdouble.IsEvenInteger(odd));
            Assert.IsTrue(qdouble.IsEvenInteger(qdouble.MinusZero));
            Assert.IsFalse(qdouble.IsInteger(qdouble.PositiveInfinity));
            Assert.IsFalse(qdouble.IsEvenInteger(qdouble.NaN));
            Assert.IsFalse(qdouble.IsOddInteger(qdouble.NegativeInfinity));

            Assert.IsTrue(qdouble.IsNormal(qdouble.Epsilon));
            Assert.IsFalse(qdouble.IsNormal(qdouble.PositiveInfinity));
            Assert.IsTrue(qdouble.IsSubnormal(qdouble.Epsilon - double.Epsilon));
            Assert.IsTrue(qdouble.IsSubnormal(double.Epsilon));
            Assert.IsFalse(qdouble.IsSubnormal(qdouble.Zero));
            Assert.IsFalse(qdouble.IsSubnormal(qdouble.Epsilon));
            Assert.IsFalse(qdouble.IsSubnormal(qdouble.NaN));
            Assert.IsTrue(qdouble.IsNegative(qdouble.MinusZero));
            Assert.IsTrue(qdouble.IsPositive(qdouble.Zero));
            Assert.IsTrue(qdouble.IsRealNumber(qdouble.PositiveInfinity));
            Assert.IsFalse(qdouble.IsCanonical(qdouble.PositiveInfinity));
            Assert.IsFalse(qdouble.IsRealNumber(qdouble.NaN));

            Assert.IsTrue(qdouble.MaxValue > double.MaxValue);
            Assert.AreEqual(double.MaxValue, (double)qdouble.MaxValue);
            Assert.AreEqual(-qdouble.MaxValue, qdouble.MinValue);
        }

        [TestMethod]
        public void MinMaxAndEqualityTest() {
            Assert.AreEqual((qdouble)4d, qdouble.Clamp(5d, 2d, 4d));
            Assert.ThrowsExactly<ArgumentException>(() => qdouble.Clamp(2d, 4d, 1d));

            IEqualityComparer<qdouble> comparer = qdouble.Zero;
            Assert.IsTrue(comparer.Equals(null, null));
            Assert.IsFalse(comparer.Equals(null, qdouble.One));
            Assert.IsTrue(comparer.Equals(qdouble.NaN, (qdouble)double.NaN));
            Assert.AreEqual(comparer.GetHashCode(qdouble.Zero), comparer.GetHashCode(qdouble.MinusZero));
        }

        [TestMethod]
        [DataRow(2d, -4d)]
        [DataRow(-4d, 2d)]
        public void MagnitudeSelectionTest(double x, double y) {
            Assert.AreEqual((qdouble)(-4d), qdouble.MaxMagnitude(x, y));
            Assert.AreEqual((qdouble)2d, qdouble.MinMagnitude(x, y));
            Assert.AreEqual((qdouble)(-4d), qdouble.MaxMagnitudeNumber(x, y));
            Assert.AreEqual((qdouble)2d, qdouble.MinMagnitudeNumber(x, y));
        }

        [TestMethod]
        [DataRow(double.NaN, 2d)]
        [DataRow(2d, double.NaN)]
        public void MagnitudeSelectionWithNaNTest(double x, double y) {
            Assert.IsTrue(qdouble.IsNaN(qdouble.MaxMagnitude(x, y)));
            Assert.IsTrue(qdouble.IsNaN(qdouble.MinMagnitude(x, y)));
            Assert.AreEqual((qdouble)2d, qdouble.MaxMagnitudeNumber(x, y));
            Assert.AreEqual((qdouble)2d, qdouble.MinMagnitudeNumber(x, y));
        }

        [TestMethod]
        [DataRow(2d, -4d, 2d, -4d)]
        [DataRow(double.NaN, 2d, 2d, 2d)]
        [DataRow(2d, double.NaN, 2d, 2d)]
        public void NumberSelectionTest(double x, double y, double max, double min) {
            Assert.AreEqual((qdouble)max, qdouble.MaxNumber(x, y));
            Assert.AreEqual((qdouble)min, qdouble.MinNumber(x, y));
        }

        [TestMethod]
        public void GenericParsingAndFormattingTest() {
            CultureInfo provider = CultureInfo.GetCultureInfo("fr-FR");
            Assert.AreEqual("1.25", Parse<qdouble>("1.25".AsSpan(), provider).ToString());
            Assert.IsTrue(TryParse<qdouble>("1.25", provider, out qdouble value));
            Assert.IsFalse(TryParse<qdouble>("1,25", provider, out _));
            Assert.AreEqual(value, ParseUtf8<qdouble>("1.25"u8, provider));

            Span<char> buffer = stackalloc char[8];
            Assert.IsTrue(value.TryFormat(buffer, out int written, "E2", provider));
            Assert.AreEqual("1.25E0", buffer[..written].ToString());
            Assert.IsFalse(value.TryFormat(buffer[..2], out written, "E2", provider));
            Assert.AreEqual(0, written);

            Assert.IsTrue(value.TryFormat(buffer[..4], out written, default, provider));
            Assert.AreEqual("1.25", buffer[..written].ToString());

            Span<byte> utf8 = stackalloc byte[8];
            Assert.IsTrue(((IUtf8SpanFormattable)value).TryFormat(utf8, out written, "E2", provider));
            Assert.IsTrue(utf8[..written].SequenceEqual("1.25E0"u8));
        }

        [TestMethod]
        public void GenericConversionsTest() {
            BigInteger source = (BigInteger.One << 190) + (BigInteger.One << 120) + 3;
            qdouble big = CreateChecked<qdouble, BigInteger>(source);
            Assert.AreEqual(source, CreateChecked<BigInteger, qdouble>(big));
            Assert.IsTrue(qdouble.IsOddInteger(big));
            Assert.AreEqual(ulong.MaxValue, CreateChecked<ulong, qdouble>(CreateChecked<qdouble, ulong>(ulong.MaxValue)));
            Assert.AreEqual(Int128.MinValue, CreateChecked<Int128, qdouble>(CreateChecked<qdouble, Int128>(Int128.MinValue)));
            Assert.AreEqual(System.UInt128.MaxValue, CreateChecked<System.UInt128, qdouble>(CreateChecked<qdouble, System.UInt128>(System.UInt128.MaxValue)));
            Assert.AreEqual(3, CreateChecked<int, qdouble>("3.75"));
            Assert.AreEqual(2L, CreateChecked<long, qdouble>(new qdouble(3d, -double.ScaleB(1d, -170))));
            Assert.AreEqual(-2L, CreateChecked<long, qdouble>(new qdouble(-3d, double.ScaleB(1d, -170))));

            decimal dec = 0.1234567890123456789012345678m;
            Assert.AreEqual(dec, CreateChecked<decimal, qdouble>(CreateChecked<qdouble, decimal>(dec)));
            Assert.AreEqual(decimal.MaxValue, CreateChecked<decimal, qdouble>(CreateChecked<qdouble, decimal>(decimal.MaxValue)));
            Assert.AreEqual(decimal.MinValue, CreateSaturating<decimal, qdouble>(qdouble.MinValue));

            ddouble original = new ddouble(1d, double.ScaleB(1d, -80));
            Assert.AreEqual(original, CreateChecked<ddouble, qdouble>(CreateChecked<qdouble, ddouble>(original)));
            Assert.ThrowsExactly<OverflowException>(() => CreateChecked<int, qdouble>(qdouble.MaxValue));
            Assert.ThrowsExactly<OverflowException>(() => CreateChecked<qdouble, BigInteger>(BigInteger.One << 1024));
            Assert.AreEqual(int.MaxValue, CreateSaturating<int, qdouble>(qdouble.PositiveInfinity));
            Assert.AreEqual(byte.MinValue, CreateSaturating<byte, qdouble>("-500"));
            Assert.AreEqual(long.MinValue, CreateTruncating<long, qdouble>(qdouble.MinValue));
            Assert.AreEqual(qdouble.MaxValue, CreateSaturating<qdouble, BigInteger>(BigInteger.One << 1024));
        }

        [TestMethod]
        public void PrimitiveConversionsTest() {
            AssertCheckedRoundTrip(sbyte.MinValue, -128d);
            AssertCheckedRoundTrip(byte.MaxValue, 255d);
            AssertCheckedRoundTrip(short.MinValue, -32_768d);
            AssertCheckedRoundTrip(ushort.MaxValue, 65_535d);
            AssertCheckedRoundTrip(int.MinValue, -2_147_483_648d);
            AssertCheckedRoundTrip(uint.MaxValue, 4_294_967_295d);
            AssertCheckedRoundTrip(long.MaxValue, qdouble.Parse("9223372036854775807"));
            AssertCheckedRoundTrip((nint)(-123), -123d);
            AssertCheckedRoundTrip((nuint)123, 123d);
            AssertCheckedRoundTrip((Half)(-0.5f), -0.5d);
            AssertCheckedRoundTrip(-1.25f, -1.25d);
            AssertCheckedRoundTrip(-1.25d, -1.25d);
            AssertCheckedRoundTrip(-1.25m, -1.25d);
        }

        [TestMethod]
        public void BinaryConversionRoundingTest() {
            double float_midpoint = 1d + double.ScaleB(1d, -24);
            double half_midpoint = 1d + double.ScaleB(1d, -11);
            double offset = double.ScaleB(1d, -170);

            Assert.AreEqual(1f, CreateChecked<float, qdouble>(float_midpoint));
            Assert.AreEqual(float.BitIncrement(1f), CreateChecked<float, qdouble>(new qdouble(float_midpoint, offset)));
            Assert.AreEqual((Half)1f, CreateChecked<Half, qdouble>(new qdouble(half_midpoint, -offset)));
            Assert.AreEqual(Half.BitIncrement((Half)1f), CreateChecked<Half, qdouble>(new qdouble(half_midpoint, offset)));
        }

        [TestMethod]
        [DataRow(0, 0)]
        [DataRow(1, 2)]
        [DataRow(2, 2)]
        [DataRow(-1, 0)]
        public void DecimalConversionAtMidpointTest(int wholeOffset, int roundedOffset) {
            const decimal basis = 10_000_000_000_000_000_000_000_000_000m;
            qdouble midpoint = CreateChecked<qdouble, decimal>(basis + wholeOffset) + 0.5d;

            Assert.AreEqual(basis + roundedOffset, CreateChecked<decimal, qdouble>(midpoint));
            Assert.AreEqual(-(basis + roundedOffset), CreateChecked<decimal, qdouble>(-midpoint));
        }

        [TestMethod]
        public void UnsupportedConversionsTest() {
            Assert.IsFalse(qdouble.TryConvertFromChecked(Complex.ImaginaryOne, out qdouble from_complex));
            Assert.AreEqual(qdouble.Zero, from_complex);

            Assert.IsFalse(qdouble.TryConvertToChecked(qdouble.One, out Complex to_complex));
            Assert.AreEqual(Complex.Zero, to_complex);
        }

        [TestMethod]
        public void IdentityConversionsTest() {
            qdouble value = new qdouble(1d, double.ScaleB(1d, -160));

            Assert.IsTrue(qdouble.TryConvertFromChecked(value, out qdouble converted_from));
            Assert.AreEqual(value, converted_from);
            Assert.IsTrue(qdouble.TryConvertToChecked(value, out qdouble converted_to));
            Assert.AreEqual(value, converted_to);
        }

        [TestMethod]
        public void BigIntegerOverflowAt1024BitsTest() {
            BigInteger magnitude = (BigInteger.One << 1024) - 1;

            Assert.ThrowsExactly<OverflowException>(() => CreateChecked<qdouble, BigInteger>(magnitude));
            Assert.ThrowsExactly<OverflowException>(() => CreateChecked<qdouble, BigInteger>(-magnitude));
            Assert.AreEqual(qdouble.MaxValue, CreateSaturating<qdouble, BigInteger>(magnitude));
            Assert.AreEqual(qdouble.MinValue, CreateSaturating<qdouble, BigInteger>(-magnitude));
        }

        [TestMethod]
        public void NonFiniteConversionsTest() {
            Assert.ThrowsExactly<InvalidCastException>(() => CreateChecked<int, qdouble>(qdouble.NaN));
            Assert.ThrowsExactly<InvalidCastException>(() => CreateChecked<decimal, qdouble>(qdouble.NaN));
            Assert.ThrowsExactly<OverflowException>(() => CreateChecked<int, qdouble>(qdouble.PositiveInfinity));
            Assert.ThrowsExactly<OverflowException>(() => CreateSaturating<BigInteger, qdouble>(qdouble.NegativeInfinity));
            Assert.ThrowsExactly<OverflowException>(() => CreateChecked<decimal, qdouble>(qdouble.PositiveInfinity));

            Assert.AreEqual(decimal.MaxValue, CreateSaturating<decimal, qdouble>(qdouble.PositiveInfinity));
            Assert.AreEqual(decimal.MinValue, CreateSaturating<decimal, qdouble>(qdouble.NegativeInfinity));
            Assert.IsTrue(float.IsPositiveInfinity(CreateChecked<float, qdouble>(qdouble.PositiveInfinity)));
            Assert.IsTrue(Half.IsNaN(CreateChecked<Half, qdouble>(qdouble.NaN)));
        }

        [TestMethod]
        public void BinaryConversionSubnormalTest() {
            double half_min = (double)Half.Epsilon;

            Assert.AreEqual((Half)0, CreateChecked<Half, qdouble>(half_min / 2d));
            Assert.AreEqual(Half.Epsilon, CreateChecked<Half, qdouble>(half_min * 0.75d));
            Assert.AreEqual(-Half.Epsilon, CreateChecked<Half, qdouble>(-half_min));
            Assert.IsTrue(Half.IsNegative(CreateChecked<Half, qdouble>(qdouble.MinusZero)));
        }

        [TestMethod]
        public void GenericMathInterfacesTest() {
            Assert.AreEqual(qdouble.E, Euler<qdouble>());
            Assert.IsTrue(qdouble.Abs(Hypot<qdouble>(3d, 4d) - 5d) < 2e-62);
            qdouble large = qdouble.Hypot(qdouble.ScaleB(3d, 900), qdouble.ScaleB(4d, 900));
            Assert.IsTrue(qdouble.Abs(qdouble.ScaleB(large, -900) - 5d) < 2e-62);
            Assert.IsTrue(qdouble.IsPositiveInfinity(qdouble.Hypot(qdouble.PositiveInfinity, qdouble.NaN)));
            Assert.AreEqual((qdouble)2d, Exp2<qdouble>(1d));
            Assert.IsTrue(qdouble.Abs(LogP1<qdouble>(qdouble.E - qdouble.One) - 1d) < 2e-62);
            Assert.IsTrue(qdouble.IsMinusZero(qdouble.ExpM1(qdouble.MinusZero)));

            double tiny = double.ScaleB(1d, -220);
            qdouble relative_error = qdouble.Abs(qdouble.ExpM1(tiny) - tiny) / tiny;
            Assert.IsTrue(relative_error < 2e-62);
        }

        private static T GenericRemainder<T>(T x) where T : INumber<T> {
            T y = -x;
            y++;
            y--;
            return (+y * y + T.One) % (x + T.One);
        }

        private static int Radix<T>() where T : INumberBase<T> => T.Radix;
        private static T Euler<T>() where T : IFloatingPointConstants<T> => T.E;
        private static T Hypot<T>(T x, T y) where T : IRootFunctions<T> => T.Hypot(x, y);
        private static T Exp2<T>(T x) where T : IExponentialFunctions<T> => T.Exp2(x);
        private static T LogP1<T>(T x) where T : ILogarithmicFunctions<T> => T.LogP1(x);
        private static T Parse<T>(ReadOnlySpan<char> s, IFormatProvider p) where T : INumberBase<T> => T.Parse(s, NumberStyles.Float, p);
        private static T ParseUtf8<T>(ReadOnlySpan<byte> s, IFormatProvider p) where T : INumberBase<T> => T.Parse(s, NumberStyles.Float, p);
        private static bool TryParse<T>(string s, IFormatProvider p, out T result) where T : INumberBase<T> => T.TryParse(s, p, out result);

        private static TTo CreateChecked<TTo, TFrom>(TFrom value) where TTo : INumberBase<TTo> where TFrom : INumberBase<TFrom> =>
            TTo.CreateChecked(value);

        private static void AssertCheckedRoundTrip<T>(T source, qdouble expected) where T : INumberBase<T> {
            Assert.AreEqual(expected, CreateChecked<qdouble, T>(source), typeof(T).Name);
            Assert.AreEqual(source, CreateChecked<T, qdouble>(expected), typeof(T).Name);
        }

        private static TTo CreateSaturating<TTo, TFrom>(TFrom value) where TTo : INumberBase<TTo> where TFrom : INumberBase<TFrom> =>
            TTo.CreateSaturating(value);

        private static TTo CreateTruncating<TTo, TFrom>(TFrom value) where TTo : INumberBase<TTo> where TFrom : INumberBase<TFrom> =>
            TTo.CreateTruncating(value);
    }
}
