using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Globalization;
using System.Numerics;

namespace DoubleDoubleTest.QDouble {
    [TestClass]
    public class StringTests {
        [TestMethod]
        public void ToStringTest() {
            Assert.AreEqual("0", ((qdouble)0d).ToString());
            Assert.AreEqual("-0", ((qdouble)(-0d)).ToString());
            Assert.AreEqual("-42.125", ((qdouble)(-42.125d)).ToString());
            Assert.AreEqual("0.001953125", ((qdouble)double.ScaleB(1d, -9)).ToString());
            Assert.AreEqual("9.765625e-4", ((qdouble)double.ScaleB(1d, -10)).ToString());
            Assert.AreEqual("10000000", ((qdouble)1e7).ToString());
            Assert.AreEqual("1e8", ((qdouble)1e8).ToString());

            qdouble value = 1.25d;
            Assert.AreEqual("1.25", value.ToString(null));
            Assert.AreEqual("1.25", value.ToString("   "));
        }

        [TestMethod]
        public void ToStringExponentTest() {
            qdouble value = 1.25d;
            Assert.AreEqual("1.250e0", value.ToString("e3"));
            Assert.AreEqual("1.250E0", $"{value:E3}");
            Assert.AreEqual("1.250E0", value.ToString(" E3 ", CultureInfo.GetCultureInfo("fr-FR")));
            Assert.AreEqual("1.13e0", ((qdouble)1.125d).ToString("e2"));
            Assert.AreEqual("-1.13e0", ((qdouble)(-1.125d)).ToString("e2"));
            Assert.AreEqual("1.00e1", ((qdouble)9.99609375d).ToString("e2"));
            Assert.AreEqual("0.00e0", ((qdouble)0d).ToString("e2"));
            Assert.AreEqual("-0.00E0", ((qdouble)(-0d)).ToString("E2"));
            Assert.AreEqual("4.94e-324", ((qdouble)double.Epsilon).ToString("e2"));
            Assert.AreEqual("1.80e308", ((qdouble)double.MaxValue).ToString("e2"));

            qdouble one = 1d;
            Assert.AreEqual("1." + new string('0', qdouble.DecimalDigits) + "e0", one.ToString($"e{qdouble.DecimalDigits}"));
        }

        [TestMethod]
        public void ToStringQuadPrecisionTest() {
            qdouble one = 1d;
            qdouble third = one / 3d;
            Assert.AreEqual("0." + new string('3', qdouble.DecimalDigits), third.ToString());
            Assert.AreEqual("3." + new string('3', qdouble.DecimalDigits - 1) + "e-1",
                third.ToString($"e{qdouble.DecimalDigits - 1}"));
        }

        [TestMethod]
        public void ConstantToStringTest() {
            foreach (var (name, value, expected, expected_exponent) in new[] {
                (nameof(qdouble.Pi), qdouble.Pi,
                    "3.14159265358979323846264338327950288419716939937510582097494459",
                    "3.141592653589793238462643383279502884197169399375105820974944592e0"),
                (nameof(qdouble.RcpPi), qdouble.RcpPi,
                    "0.318309886183790671537767526745028724068919291480912897495334688",
                    "3.183098861837906715377675267450287240689192914809128974953346881e-1"),
                (nameof(qdouble.E), qdouble.E,
                    "2.71828182845904523536028747135266249775724709369995957496696763",
                    "2.718281828459045235360287471352662497757247093699959574966967628e0"),
                (nameof(qdouble.RcpE), qdouble.RcpE,
                    "0.367879441171442321595523770161460867445811131031767834507836802",
                    "3.678794411714423215955237701614608674458111310317678345078368017e-1"),
                (nameof(qdouble.EulerGamma), qdouble.EulerGamma,
                    "0.577215664901532860606512090082402431042159335939923598805767235",
                    "5.772156649015328606065120900824024310421593359399235988057672349e-1"),
                (nameof(qdouble.Ln2), qdouble.Ln2,
                    "0.693147180559945309417232121458176568075500134360255254120680009",
                    "6.931471805599453094172321214581765680755001343602552541206800095e-1"),
                (nameof(qdouble.LbE), qdouble.LbE,
                    "1.44269504088896340735992468100189213742664595415298593413544941",
                    "1.442695040888963407359924681001892137426645954152985934135449407e0"),
                (nameof(qdouble.Lg2), qdouble.Lg2,
                    "0.301029995663981195213738894724493026768189881462108541310427461",
                    "3.010299956639811952137388947244930267681898814621085413104274611e-1"),
                (nameof(qdouble.Lb10), qdouble.Lb10,
                    "3.3219280948873623478703194294893901758648313930245806120547564",
                    "3.321928094887362347870319429489390175864831393024580612054756396e0"),
                (nameof(qdouble.Sqrt2), qdouble.Sqrt2,
                    "1.41421356237309504880168872420969807856967187537694807317667974",
                    "1.414213562373095048801688724209698078569671875376948073176679738e0"),
                (nameof(qdouble.Point5), qdouble.Point5,
                    "0.5",
                    "5.000000000000000000000000000000000000000000000000000000000000000e-1"),
            }) {
                Assert.AreEqual(expected, value.ToString(), name);
                Assert.AreEqual(expected_exponent, value.ToString("e63"), name);
                Assert.AreEqual(expected_exponent.ToUpperInvariant(), value.ToString("E63"), name);
                Assert.AreEqual(expected, qdouble.Parse(expected).ToString(), name);
                Assert.AreEqual(expected_exponent, qdouble.Parse(expected_exponent).ToString("e63"), name);
            }
        }

        [TestMethod]
        public void ToStringFormatValidationTest() {
            qdouble value = 1d;
            foreach (string format in new[] { "e", "E1", "f2", "G", "e-1" }) {
                Assert.ThrowsExactly<FormatException>(() => value.ToString(format));
            }
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => value.ToString($"e{qdouble.DecimalDigits + 1}"));

            foreach (double special in new[] { double.NaN, double.PositiveInfinity, double.NegativeInfinity }) {
                qdouble converted = special;
                Assert.AreEqual(special.ToString(), converted.ToString());
                Assert.AreEqual(special.ToString(), converted.ToString("e2"));
            }
        }

        [TestMethod]
        public void ParseTest() {
            Assert.IsTrue(qdouble.TryParse("1.25", out qdouble value));
            Assert.AreEqual((qdouble)1.25, value);
            Assert.AreEqual((qdouble)(-12.5), qdouble.Parse("-001.2500E+1"));
            Assert.AreEqual((qdouble)0.125, qdouble.Parse("000125e-3"));
            qdouble converted = "+125e-2";
            Assert.AreEqual(value, converted);

            foreach (string invalid in new[] { null, "", "abc", "1,25", ".5", "1.", " 1", "1e", "1e2147483648" }) {
                Assert.ThrowsExactly<FormatException>(() => qdouble.Parse(invalid), invalid ?? "null");
                Assert.IsFalse(qdouble.TryParse(invalid, out qdouble result), invalid ?? "null");
                Assert.AreEqual((qdouble)0d, result);
            }
        }

        [TestMethod]
        [DataRow("--1")]
        [DataRow("+")]
        [DataRow("1.+2")]
        [DataRow("1.25E-")]
        [DataRow("1e+-2")]
        [DataRow("12e")]
        [DataRow("12.34e-5x")]
        [DataRow("1e2.0")]
        [DataRow("1e+2\n")]
        [DataRow("1.25\n")]
        [DataRow("1.2e3\0")]
        [DataRow("\u0661.25")]
        [DataRow("1e\u0662")]
        public void ParseRejectsMalformedNumericSyntaxTest(string text) {
            Assert.IsFalse(qdouble.TryParse(text, out qdouble result));
            Assert.IsTrue(qdouble.IsPlusZero(result));
            Assert.ThrowsExactly<FormatException>(() => qdouble.Parse(text));
        }

        [TestMethod]
        public void ParseSpecialValuesTest() {
            foreach (string text in new[] { "NaN", double.NaN.ToString() }) {
                Assert.IsTrue(double.IsNaN((double)qdouble.Parse(text)));
            }
            foreach (string text in new[] { "inf", "+INF", double.PositiveInfinity.ToString(), "1e2147483647" }) {
                Assert.AreEqual(double.PositiveInfinity, (double)qdouble.Parse(text));
            }
            foreach (string text in new[] { "-INF", double.NegativeInfinity.ToString(), "-1e309" }) {
                Assert.AreEqual(double.NegativeInfinity, (double)qdouble.Parse(text));
            }
            foreach (string text in new[] { "-0", "-0.000e8", "-1.0e-2147483648", "-2e-324" }) {
                Assert.AreEqual("-0", qdouble.Parse(text).ToString());
            }
            Assert.IsTrue(qdouble.IsPlusZero(qdouble.Parse("+0.000e8")));
            Assert.IsTrue(qdouble.IsPlusZero(qdouble.Parse("1e-325")));
            Assert.AreEqual((qdouble)double.Epsilon, qdouble.Parse("3e-324"));
        }

        [TestMethod]
        public void ParseQuadPrecisionTest() {
            const string pi = "3.141592653589793238462643383279502884197169399375105820974944592307816406286";
            Assert.AreEqual(qdouble.Pi.ToString("e63"), qdouble.Parse(pi).ToString("e63"));

            ddouble upper = new ddouble(1d, double.ScaleB(1d, -54));
            double low = double.ScaleB(1d, -109), tail = double.ScaleB(1d, -164);
            qdouble even = new qdouble(upper, new ddouble(low, tail));
            qdouble next = new qdouble(upper, new ddouble(low, double.BitIncrement(tail)));
            const int bits = 218;
            BigInteger midpoint = (BigInteger.One << bits) + (BigInteger.One << (bits - 54)) +
                                   (BigInteger.One << (bits - 109)) + (BigInteger.One << (bits - 164)) + 2;

            Assert.AreEqual(even, qdouble.Parse(ExactDecimal(midpoint - 1, bits)));
            Assert.AreEqual(even, qdouble.Parse(ExactDecimal(midpoint, bits)));
            Assert.AreEqual(next, qdouble.Parse(ExactDecimal(midpoint + 1, bits)));
        }

        [TestMethod]
        public void ParseOverflowBoundaryTest() {
            const int bits = 1074;
            BigInteger midpoint = (BigInteger.One << (bits + 1024)) - (BigInteger.One << (bits + 970));
            qdouble below = qdouble.Parse(ExactDecimal(midpoint - 1, bits));

            Assert.IsTrue(below > double.MaxValue);
            Assert.AreEqual(double.MaxValue, (double)below);
            Assert.AreEqual(double.PositiveInfinity, (double)qdouble.Parse(ExactDecimal(midpoint, bits)));
            Assert.AreEqual(double.NegativeInfinity, (double)qdouble.Parse("-" + ExactDecimal(midpoint, bits)));
        }

        [TestMethod]
        [DataRow(0, 0)]
        [DataRow(1, 2)]
        [DataRow(2, 2)]
        [DataRow(3, 4)]
        public void ParseRoundsAtSubnormalMidpointTest(int lowerUnits, int tiedUnits) {
            const int bits = 1100;
            BigInteger midpoint = (BigInteger)(2 * lowerUnits + 1) << (bits - 1075);

            foreach ((int offset, int expected_units) in new[] { (-1, lowerUnits), (0, tiedUnits), (1, lowerUnits + 1) }) {
                string text = ExactDecimal(midpoint + offset, bits);
                double expected = expected_units * double.Epsilon;
                qdouble positive = qdouble.Parse(text), negative = qdouble.Parse("-" + text);

                Assert.AreEqual((qdouble)expected, positive, $"Offset {offset}");
                Assert.AreEqual((qdouble)(-expected), negative, $"Offset {offset}");
                Assert.IsTrue(qdouble.IsPositive(positive));
                Assert.IsTrue(qdouble.IsNegative(negative));
            }
        }

        private static string ExactDecimal(BigInteger mantissa, int bits) {
            return (mantissa * BigInteger.Pow(5, bits)).ToString(CultureInfo.InvariantCulture) + $"e-{bits}";
        }
    }
}
