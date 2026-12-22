using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PrecisionTestTools;
using System;
using System.Globalization;
using System.Numerics;

namespace DoubleDoubleTest.DDouble {
    [TestClass]
    public class StringTests {
        [TestMethod]
        public void ToStringTest() {
            Assert.AreEqual("0", ddouble.Zero.ToString());
            Assert.AreEqual("-0", ddouble.MinusZero.ToString());

            Assert.AreEqual("0.3333333333333333333333333333333", ddouble.Rcp(3).ToString());
            Assert.AreEqual("3.333333333333333333333333333333", (ddouble.Rcp(3) * 10).ToString());
            Assert.AreEqual("0.2", ddouble.Rcp(5).ToString());
            Assert.AreEqual("2", (ddouble.Rcp(5) * 10).ToString());
            Assert.AreEqual("0.1666666666666666666666666666667", ddouble.Rcp(6).ToString());
            Assert.AreEqual("1.666666666666666666666666666667", (ddouble.Rcp(6) * 10).ToString());
            Assert.AreEqual("0.1428571428571428571428571428571", ddouble.Rcp(7).ToString());
            Assert.AreEqual("1.428571428571428571428571428571", (ddouble.Rcp(7) * 10).ToString());

            Assert.AreEqual("-0.3333333333333333333333333333333", (-ddouble.Rcp(3)).ToString());
            Assert.AreEqual("-3.333333333333333333333333333333", (-ddouble.Rcp(3) * 10).ToString());
            Assert.AreEqual("-0.2", (-ddouble.Rcp(5)).ToString());
            Assert.AreEqual("-2", (-ddouble.Rcp(5) * 10).ToString());
            Assert.AreEqual("-0.1666666666666666666666666666667", (-ddouble.Rcp(6)).ToString());
            Assert.AreEqual("-1.666666666666666666666666666667", (-ddouble.Rcp(6) * 10).ToString());
            Assert.AreEqual("-0.1428571428571428571428571428571", (-ddouble.Rcp(7)).ToString());
            Assert.AreEqual("-1.428571428571428571428571428571", (-ddouble.Rcp(7) * 10).ToString());

            ddouble p = 1, n = 1, radix = 10;
            for (int i = 1; i < 20; i++) {
                p *= radix;
                n /= radix;

                Assert.AreEqual($"1.00e{i}", p.ToString("e2"));
                Assert.AreEqual($"1.00e-{i}", n.ToString("e2"));
            }

            for (int i = 90; i <= 110; i++) {
                Console.WriteLine($"exp {-i} {(1 - ddouble.Ldexp(1, -i))}");
            }
        }

        [TestMethod]
        public void ToStringFormatTest() {
            ddouble v1 = ddouble.Rcp(3);
            ddouble v2 = ddouble.One - "1e-31";
            ddouble v3 = ddouble.One - "1e-32";

            Console.WriteLine($"{v1:e30}");
            Console.WriteLine($"{v1:E30}");
            Console.WriteLine(v1.ToString("e30"));
            Console.WriteLine(v1.ToString("E30"));

            Console.WriteLine($"{v1:e20}");
            Console.WriteLine($"{v1:E20}");
            Console.WriteLine(v1.ToString("e20"));
            Console.WriteLine(v1.ToString("E20"));

            Assert.AreEqual($"{v1:e30}", v1.ToString("e30"));
            Assert.AreEqual($"{v1:E30}", v1.ToString("E30"));
            Assert.AreEqual($"{v1:e20}", v1.ToString("e20"));
            Assert.AreEqual($"{v1:E20}", v1.ToString("E20"));

            Console.WriteLine($"{v1:e31}");
            Console.WriteLine($"{v1:E31}");
            Console.WriteLine(v1.ToString("e31"));
            Console.WriteLine(v1.ToString("E31"));

            Console.WriteLine($"{v2:e30}");
            Console.WriteLine($"{v2:E30}");
            Console.WriteLine(v2.ToString("e30"));
            Console.WriteLine(v2.ToString("E30"));

            Console.WriteLine($"{v2:e20}");
            Console.WriteLine($"{v2:E20}");
            Console.WriteLine(v2.ToString("e20"));
            Console.WriteLine(v2.ToString("E20"));

            Assert.AreEqual($"{v2:e30}", v2.ToString("e30"));
            Assert.AreEqual($"{v2:E30}", v2.ToString("E30"));
            Assert.AreEqual($"{v2:e20}", v2.ToString("e20"));
            Assert.AreEqual($"{v2:E20}", v2.ToString("E20"));

            Console.WriteLine($"{v2:e31}");
            Console.WriteLine($"{v2:E31}");
            Console.WriteLine(v2.ToString("e31"));
            Console.WriteLine(v2.ToString("E31"));

            Console.WriteLine($"{v3:e30}");
            Console.WriteLine($"{v3:E30}");
            Console.WriteLine(v3.ToString("e30"));
            Console.WriteLine(v3.ToString("E30"));

            Console.WriteLine($"{v3:e20}");
            Console.WriteLine($"{v3:E20}");
            Console.WriteLine(v3.ToString("e20"));
            Console.WriteLine(v3.ToString("E20"));

            Assert.AreEqual($"{v3:e30}", v3.ToString("e30"));
            Assert.AreEqual($"{v3:E30}", v3.ToString("E30"));
            Assert.AreEqual($"{v3:e20}", v3.ToString("e20"));
            Assert.AreEqual($"{v3:E20}", v3.ToString("E20"));
            Assert.AreEqual("0.00e0", ((ddouble)0).ToString("e2"));
            Assert.AreEqual(double.NaN.ToString(), ddouble.NaN.ToString("e2"));
            Assert.AreEqual(double.PositiveInfinity.ToString(), ddouble.PositiveInfinity.ToString("e2"));

            Console.WriteLine($"{v3:e31}");
            Console.WriteLine($"{v3:E31}");
            Console.WriteLine(v3.ToString("e31"));
            Console.WriteLine(v3.ToString("E31"));

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => {
                Console.WriteLine($"{v1:e32}");
            });

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => {
                Console.WriteLine($"{v1:E32}");
            });

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => {
                Console.WriteLine(v1.ToString("e32"));
            });

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => {
                Console.WriteLine(v1.ToString("E32"));
            });

            Assert.ThrowsExactly<FormatException>(() => {
                Console.WriteLine($"{v1:f30}");
            });

            Assert.ThrowsExactly<FormatException>(() => {
                Console.WriteLine($"{v1:f30}");
            });

            Assert.ThrowsExactly<FormatException>(() => {
                Console.WriteLine(((ddouble)1).ToString("e"));
            });

            Assert.ThrowsExactly<FormatException>(() => {
                Console.WriteLine(((ddouble)1).ToString("e1"));
            });

            Span<char> empty = stackalloc char[0];
            Assert.IsFalse(((ddouble)1).TryFormat(empty, out int charsWritten, ReadOnlySpan<char>.Empty, null));
            Assert.AreEqual(0, charsWritten);

            Span<char> shortBuffer = stackalloc char[2];
            Assert.IsFalse(((ddouble)1).TryFormat(shortBuffer, out charsWritten, "e2".AsSpan(), null));
            Assert.AreEqual(0, charsWritten);
        }

        [TestMethod]
        public void ToStringDigitTest() {
            string v1 = "3.14159265358979323846264338327950288";
            string v2 = "5.55555555555555555555555555555555555e-1";
            string v3 = "5.45454545454545454545454545454545454e-2";
            string v4 = "9.99999999999999000000000000000000000e-3";

            Assert.AreEqual("3.1415926535897932384626434e0", $"{((ddouble)v1):e25}");
            Assert.AreEqual("3.14159265358979323846e0", $"{((ddouble)v1):e20}");
            Assert.AreEqual("3.141592653589793e0", $"{((ddouble)v1):e15}");
            Assert.AreEqual("3.1415926536e0", $"{((ddouble)v1):e10}");
            Assert.AreEqual("3.14159e0", $"{((ddouble)v1):e5}");

            Assert.AreEqual("5.5555555555555555555555556e-1", $"{((ddouble)v2):e25}");
            Assert.AreEqual("5.55555555555555555556e-1", $"{((ddouble)v2):e20}");
            Assert.AreEqual("5.555555555555556e-1", $"{((ddouble)v2):e15}");
            Assert.AreEqual("5.5555555556e-1", $"{((ddouble)v2):e10}");
            Assert.AreEqual("5.55556e-1", $"{((ddouble)v2):e5}");

            Assert.AreEqual("5.4545454545454545454545455e-2", $"{((ddouble)v3):e25}");
            Assert.AreEqual("5.45454545454545454545e-2", $"{((ddouble)v3):e20}");
            Assert.AreEqual("5.454545454545455e-2", $"{((ddouble)v3):e15}");
            Assert.AreEqual("5.4545454545e-2", $"{((ddouble)v3):e10}");
            Assert.AreEqual("5.45455e-2", $"{((ddouble)v3):e5}");

            Assert.AreEqual("9.9999999999999900000000000e-3", $"{((ddouble)v4):e25}");
            Assert.AreEqual("9.99999999999999000000e-3", $"{((ddouble)v4):e20}");
            Assert.AreEqual("9.999999999999990e-3", $"{((ddouble)v4):e15}");
            Assert.AreEqual("1.0000000000e-2", $"{((ddouble)v4):e10}");
            Assert.AreEqual("1.00000e-2", $"{((ddouble)v4):e5}");

            for (int i = 7; i <= 100; i++) {
                BigInteger n = BigInteger.One << i;
                string s0 = n.ToString();
                string s1 = (n - 1).ToString();
                string s2 = (n + 1).ToString();

                Assert.AreEqual($"{s0[0]}.{s0[1..]}e{s0.Length - 1}", $"{((ddouble)s0).ToString($"e{s0.Length - 1}")}");
                Assert.AreEqual($"{s1[0]}.{s1[1..]}e{s1.Length - 1}", $"{((ddouble)s1).ToString($"e{s1.Length - 1}")}");
                Assert.AreEqual($"{s2[0]}.{s2[1..]}e{s2.Length - 1}", $"{((ddouble)s2).ToString($"e{s2.Length - 1}")}");

                Assert.AreEqual($"{s0[0]}.{s0[1..]}e{s0.Length - 6}", $"{((ddouble)s0 / 100000).ToString($"e{s0.Length - 1}")}");
                Assert.AreEqual($"{s1[0]}.{s1[1..]}e{s1.Length - 6}", $"{((ddouble)s1 / 100000).ToString($"e{s1.Length - 1}")}");
                Assert.AreEqual($"{s2[0]}.{s2[1..]}e{s2.Length - 6}", $"{((ddouble)s2 / 100000).ToString($"e{s2.Length - 1}")}");

                Assert.AreEqual($"{s0[0]}.{s0[1..]}e{s0.Length - 12}", $"{((ddouble)s0 / 100000000000).ToString($"e{s0.Length - 1}")}");
                Assert.AreEqual($"{s1[0]}.{s1[1..]}e{s1.Length - 12}", $"{((ddouble)s1 / 100000000000).ToString($"e{s1.Length - 1}")}");
                Assert.AreEqual($"{s2[0]}.{s2[1..]}e{s2.Length - 12}", $"{((ddouble)s2 / 100000000000).ToString($"e{s2.Length - 1}")}");
            }

            for (int i = 3; i <= 30; i++) {
                BigInteger n = BigInteger.Parse($"1{new string('0', i)}");
                string s0 = n.ToString();
                string s1 = (n - 1).ToString();
                string s2 = (n + 1).ToString();

                Assert.AreEqual($"{s0[0]}.{s0[1..]}e{s0.Length - 1}", $"{((ddouble)s0).ToString($"e{s0.Length - 1}")}");
                Assert.AreEqual($"{s1[0]}.{s1[1..]}e{s1.Length - 1}", $"{((ddouble)s1).ToString($"e{s1.Length - 1}")}");
                Assert.AreEqual($"{s2[0]}.{s2[1..]}e{s2.Length - 1}", $"{((ddouble)s2).ToString($"e{s2.Length - 1}")}");

                Assert.AreEqual($"{s0[0]}.{s0[1..]}e{s0.Length - 6}", $"{((ddouble)s0 / 100000).ToString($"e{s0.Length - 1}")}");
                Assert.AreEqual($"{s1[0]}.{s1[1..]}e{s1.Length - 6}", $"{((ddouble)s1 / 100000).ToString($"e{s1.Length - 1}")}");
                Assert.AreEqual($"{s2[0]}.{s2[1..]}e{s2.Length - 6}", $"{((ddouble)s2 / 100000).ToString($"e{s2.Length - 1}")}");

                Assert.AreEqual($"{s0[0]}.{s0[1..]}e{s0.Length - 12}", $"{((ddouble)s0 / 100000000000).ToString($"e{s0.Length - 1}")}");
                Assert.AreEqual($"{s1[0]}.{s1[1..]}e{s1.Length - 12}", $"{((ddouble)s1 / 100000000000).ToString($"e{s1.Length - 1}")}");
                Assert.AreEqual($"{s2[0]}.{s2[1..]}e{s2.Length - 12}", $"{((ddouble)s2 / 100000000000).ToString($"e{s2.Length - 1}")}");
            }
        }

        [TestMethod]
        public void ParseFormatTest() {
            ddouble v2 = "1.234567890123456789012345678901234567890123456789e-20";
            ddouble v3 = "0.00000000000000000001234567890123456789012345678901234567890123456789";
            ddouble v4 = "0.0000000001234567890123456789012345678901234567890123456789e-10";
            ddouble v5 = "12345678901.23456789012345678901234567890123456789e-30";
            ddouble v6 = "123456789012345678901.2345678901234567890123456789e-40";

            Assert.AreEqual(v2, v3);
            Assert.AreEqual(v2, v4);
            Assert.AreEqual(v2, v5);
            Assert.AreEqual(v2, v6);
        }

        [TestMethod]
        public void ParseZeroTest() {
            ddouble v2 = "00000";
            ddouble v3 = "0.0000";
            ddouble v4 = "0";
            ddouble v5 = "0.0";
            ddouble v6 = "-0";
            ddouble v7 = "-0.0";
            ddouble v8 = "0e1";
            ddouble v9 = "0.0e1";
            ddouble v10 = "-0e1";
            ddouble v11 = "-0.0e1";
            ddouble v12 = "0e-1";
            ddouble v13 = "0.0e-1";
            ddouble v14 = "-0e-1";
            ddouble v15 = "-0.0e-1";

            ddouble v16 = "+00000";
            ddouble v17 = "+0.0000";
            ddouble v18 = "+0";
            ddouble v19 = "+0.0";
            ddouble v20 = "+0e1";
            ddouble v21 = "+0.0e1";

            Assert.AreEqual(0, v2);
            Assert.AreEqual(0, v3);
            Assert.AreEqual(0, v4);
            Assert.AreEqual(0, v5);
            Assert.AreEqual(0, v6);
            Assert.AreEqual(0, v7);
            Assert.IsTrue(ddouble.IsNegative(v6));
            Assert.IsTrue(ddouble.IsNegative(v7));
            Assert.AreEqual(0, v8);
            Assert.AreEqual(0, v9);
            Assert.AreEqual(0, v10);
            Assert.AreEqual(0, v11);
            Assert.IsTrue(ddouble.IsNegative(v10));
            Assert.IsTrue(ddouble.IsNegative(v11));
            Assert.AreEqual(0, v12);
            Assert.AreEqual(0, v13);
            Assert.AreEqual(0, v14);
            Assert.AreEqual(0, v15);
            Assert.IsTrue(ddouble.IsNegative(v14));
            Assert.IsTrue(ddouble.IsNegative(v15));

            Assert.AreEqual(0, v16);
            Assert.AreEqual(0, v17);
            Assert.IsTrue(ddouble.IsPositive(v16));
            Assert.IsTrue(ddouble.IsPositive(v17));

            Assert.AreEqual(0, v18);
            Assert.AreEqual(0, v19);
            Assert.IsTrue(ddouble.IsPositive(v18));
            Assert.IsTrue(ddouble.IsPositive(v19));

            Assert.AreEqual(0, v20);
            Assert.AreEqual(0, v21);
            Assert.IsTrue(ddouble.IsPositive(v20));
            Assert.IsTrue(ddouble.IsPositive(v21));
        }

        [TestMethod]
        public void TryParseWithNullStringTest() {
            Assert.IsFalse(ddouble.TryParse(null, out ddouble result));
            PrecisionAssert.IsPlusZero(result);
            Assert.IsFalse(ddouble.TryParse((string)null, CultureInfo.InvariantCulture, out ddouble provider_result));
            PrecisionAssert.IsPlusZero(provider_result);
            Assert.IsFalse(ddouble.TryParse((string)null, NumberStyles.Float, CultureInfo.InvariantCulture, out ddouble styled_result));
            PrecisionAssert.IsPlusZero(styled_result);
            Assert.IsFalse(TryParseNumber<ddouble>(null, out ddouble generic_result));
            PrecisionAssert.IsPlusZero(generic_result);

            static bool TryParseNumber<T>(string text, out T value) where T : INumberBase<T> =>
                T.TryParse(text, CultureInfo.InvariantCulture, out value);
        }

        [TestMethod]
        public void ParseTest() {
            Assert.IsTrue(ddouble.TryParse("1.25", out ddouble parsed));
            Assert.AreEqual((ddouble)1.25, parsed);
            Assert.IsFalse(ddouble.TryParse("abc", out ddouble invalid));
            Assert.AreEqual((ddouble)0, invalid);
            Assert.IsFalse(ddouble.TryParse("", out _));
            Assert.AreEqual((ddouble)100, ddouble.Parse("1E2"));
            Assert.ThrowsExactly<FormatException>(() => _ = ddouble.Parse("abc"));
            Assert.ThrowsExactly<FormatException>(() => _ = ddouble.Parse(""));
            Assert.ThrowsExactly<FormatException>(() => _ = ddouble.Parse("1e999999999999999999999"));

            Random random = new Random(1234);
            for (int i = 0; i < 2048; i++) {
                string v =
                    $"{random.Next(1000000000):D9}" +
                    $"{random.Next(1000000000):D9}" +
                    $"{random.Next(1000000000):D9}" +
                    $"{random.Next(1000000000):D9}";

                int pos = random.Next(1, v.Length);

                string w0 = v[..pos] + '.' + v[pos..];
                string w1 = v[..1] + '.' + v[1..] + $"e{random.Next(20)}";
                string w2 = v[..1] + '.' + v[1..] + $"e+{random.Next(20)}";
                string w3 = v[..1] + '.' + v[1..] + $"e-{random.Next(20)}";
                string w4 = '+' + w0;
                string w5 = '-' + w0;

                Assert.AreEqual(double.Parse(v), (double)(ddouble)(v));
                Assert.AreEqual(double.Parse(w0), (double)(ddouble)(w0));
                Assert.AreEqual(double.Parse(w1), (double)(ddouble)(w1));
                Assert.AreEqual(double.Parse(w2), (double)(ddouble)(w2));
                Assert.AreEqual(double.Parse(w3), (double)(ddouble)(w3));
                Assert.AreEqual(double.Parse(w4), (double)(ddouble)(w4));
                Assert.AreEqual(double.Parse(w5), (double)(ddouble)(w5));
            }
        }

        [TestMethod]
        public void SpanConversionTest() {
            (string input, string expected)[] cases = [
                ("-0", "-0"),
                ("0.00125", "0.00125"),
                ("0.000125", "1.25e-4"),
                ("10000000", "10000000"),
                ("100000000", "1e8"),
                ("-1.23456789012345678901234567890123456789E30", "-1.234567890123456789012345678901e30"),
                ("1.25e2\n", "125"),
                ("123456789\n", "1.23456789e8"),
            ];

            Span<char> buffer = stackalloc char[64];
            foreach ((string input, string expected) in cases) {
                string wrapped = "[" + input + "]";
                ReadOnlySpan<char> text = wrapped.AsSpan(1, input.Length);
                Assert.IsTrue(ddouble.TryParse(text, null, out ddouble value));
                Assert.AreEqual(expected, ddouble.Parse(text, null).ToString());

                Assert.IsTrue(value.TryFormat(buffer[..expected.Length], out int written, default, null));
                Assert.AreEqual(expected, new string(buffer[..written]));

                buffer.Fill('#');
                Assert.IsFalse(value.TryFormat(buffer[..(expected.Length - 1)], out written, default, null));
                Assert.AreEqual(0, written);
                Assert.AreEqual('#', buffer[0]);
            }

            Assert.IsTrue(((ddouble)(-0d)).TryFormat(buffer, out int zeroWritten, " E3 ", null));
            Assert.AreEqual("-0.000E0", new string(buffer[..zeroWritten]));
            Assert.IsFalse(ddouble.TryParse("0.0e2147483648".AsSpan(), null, out _));
            Assert.IsTrue(ddouble.TryParse("-0e2147483648".AsSpan(), null, out ddouble zero));
            Assert.IsTrue(ddouble.IsNegative(zero));
            Assert.IsFalse(ddouble.TryParse("1.2\0".AsSpan(), null, out _));
        }

        [TestMethod]
        [DataRow("\u0661.25")]
        [DataRow("1.25e\u0662")]
        [DataRow("\u06611234567890123456789")]
        [DataRow("1123456789012345678\u0661")]
        public void ParseRejectsNonAsciiDigitsTest(string text) {
            Assert.IsFalse(ddouble.TryParse(text, out ddouble result));
            Assert.AreEqual(ddouble.Zero, result);
            Assert.ThrowsExactly<FormatException>(() => ddouble.Parse(text));
        }

        [TestMethod]
        [DataRow(".5")]
        [DataRow("1.")]
        [DataRow("1e+")]
        [DataRow("12e")]
        [DataRow("12.34e+")]
        [DataRow("-")]
        public void ParseRejectsMissingDigitsTest(string text) {
            Assert.IsFalse(ddouble.TryParse(text, out ddouble result));
            Assert.AreEqual(ddouble.Zero, result);
            Assert.ThrowsExactly<FormatException>(() => ddouble.Parse(text));
        }

        [TestMethod]
        [DataRow("1e2147483647", double.PositiveInfinity)]
        [DataRow("-1e2147483647", double.NegativeInfinity)]
        [DataRow("10e2147483646", double.PositiveInfinity)]
        [DataRow("10e2147483647", double.PositiveInfinity)]
        [DataRow("-10e2147483647", double.NegativeInfinity)]
        [DataRow("0.00e2147483647", 0d)]
        [DataRow("-0.00e2147483647", -0d)]
        [DataRow("1e-2147483647", 0d)]
        [DataRow("-1e-2147483647", -0d)]
        [DataRow("1e-2147483648", 0d)]
        [DataRow("-1e-2147483648", -0d)]
        [DataRow("1.2e-2147483647", 0d)]
        [DataRow("-1.2e-2147483647", -0d)]
        [DataRow("0.001e-2147483648", 0d)]
        [DataRow("-0.001e-2147483648", -0d)]
        [DataRow("1e309", double.PositiveInfinity)]
        [DataRow("1e-325", 0d)]
        [DataRow("5e-324", double.Epsilon)]
        [DataRow("-5e-324", -double.Epsilon)]
        public void ParseExtremeExponentTest(string text, double expected) {
            Assert.IsTrue(ddouble.TryParse(text, out ddouble result));
            Assert.IsTrue(ddouble.TryParse(text.AsSpan(), CultureInfo.InvariantCulture, out ddouble span_result));
            foreach (ddouble value in new ddouble[] { result, span_result, ddouble.Parse(text), ddouble.Parse(text.AsSpan(), CultureInfo.InvariantCulture) }) {
                Assert.AreEqual((ddouble)expected, value);
                Assert.AreEqual(double.IsNegative(expected), ddouble.IsNegative(value));
            }
        }

        [TestMethod]
        [DataRow("1e2147483648")]
        [DataRow("-1E+2147483648")]
        [DataRow("1.25e-2147483649")]
        [DataRow("1E+2147483648\n")]
        public void ParseRejectsExponentOutsideInt32Test(string text) {
            Assert.IsFalse(ddouble.TryParse(text, out ddouble result));
            PrecisionAssert.IsPlusZero(result);
            Assert.ThrowsExactly<FormatException>(() => ddouble.Parse(text));
        }

        [TestMethod]
        [DataRow("+1.25E+02\n", 125d)]
        [DataRow("-001.25e-01\n", -0.125d)]
        [DataRow("-125e-0000000003\n", -0.125d)]
        [DataRow("1.25E0\n", 1.25d)]
        [DataRow("0.125\n", 0.125d)]
        [DataRow("0.00125\n", 0.00125d)]
        [DataRow("123456789\n", 123456789d)]
        [DataRow("-0.00\n", -0d)]
        public void ParseNumberWithFinalNewlineTest(string text, double expected) {
            Assert.IsTrue(ddouble.TryParse(text, out ddouble result));
            PrecisionAssert.AlmostEqual((ddouble)expected, result, 1e-15);
            Assert.AreEqual(double.IsNegative(expected), ddouble.IsNegative(result));
            Assert.AreEqual(result, ddouble.Parse(text));
            Assert.AreEqual(result, ddouble.Parse(text.AsSpan(0, text.Length - 1), CultureInfo.InvariantCulture));
        }

        [TestMethod]
        [DataRow("1\n\n")]
        [DataRow("1\r\n")]
        [DataRow("inf\n")]
        [DataRow("12.34e-5x\n")]
        [DataRow("12.34e-5 \n")]
        public void ParseFinalNewlineKeepsNumericGrammarTest(string text) {
            Assert.IsFalse(ddouble.TryParse(text, out ddouble result));
            PrecisionAssert.IsPlusZero(result);
            Assert.ThrowsExactly<FormatException>(() => ddouble.Parse(text));
        }

        [TestMethod]
        [DataRow(1.125d, "1.12E0", "1.13E0")]
        [DataRow(1.375d, "1.37E0", "1.38E0")]
        [DataRow(9.125d, "9.12E0", "9.13E0")]
        [DataRow(1_375_000_000_000d, "1.37E12", "1.38E12")]
        [DataRow(9_995d, "9.99E3", "1.00E4")]
        [DataRow(0.1875d, "1.87E-1", "1.88E-1")]
        public void ToStringRoundsAroundScientificMidpointTest(double midpoint, string below, string above) {
            double offset = double.ScaleB(1d, double.ILogB(midpoint) - 80);
            ddouble lower = new ddouble(midpoint, -offset), upper = new ddouble(midpoint, offset);

            Assert.AreEqual(below, lower.ToString("E2"));
            Assert.AreEqual(above, upper.ToString("E2"));
            Assert.AreEqual(above, ((ddouble)midpoint).ToString("E2"));
            Assert.AreEqual("-" + below, (-lower).ToString("E2"));
            Assert.AreEqual("-" + above, (-upper).ToString("E2"));
            Span<char> buffer = stackalloc char[32];
            Assert.IsTrue(upper.TryFormat(buffer, out int written, "E2", null));
            Assert.AreEqual(above, new string(buffer[..written]));
        }

        [TestMethod]
        public void ToStringRoundsAroundMaximumPrecisionMidpointTest() {
            const string below = "1.0141204801825835211973625643008E31";
            const string above = "1.0141204801825835211973625643009E31";
            double hi = double.ScaleB(1d, 103);

            Assert.AreEqual(below, new ddouble(hi, double.BitDecrement(0.5d)).ToString("E31"));
            Assert.AreEqual(above, new ddouble(hi, 0.5d).ToString("E31"));
            Assert.AreEqual(above, new ddouble(hi, double.BitIncrement(0.5d)).ToString("E31"));
        }

        [TestMethod]
        [DataRow(double.Epsilon, int.MinValue, "4.9406564584124654417656879286822E-324")]
        [DataRow(2.225073858507201e-308, int.MinValue, "2.2250738585072008890245868760859E-308")]
        [DataRow(2.2250738585072014e-308, int.MinValue, "2.2250738585072013830902327173324E-308")]
        [DataRow(double.MaxValue, 969, "1.7976931348623157580412819756850E308")]
        [DataRow(1e308, 970, "1.0000000000000001107710791061764E308")]
        public void ToStringRoundsAtBinaryExponentExtremesTest(double head, int tail_exponent, string expected) {
            // Reference strings come from rounding the exact sum of the binary words as a rational.
            ddouble value = new(head, double.ScaleB(1d, tail_exponent));
            Span<char> buffer = stackalloc char[48];
            foreach (int sign in new[] { 1, -1 }) {
                ddouble signed = sign > 0 ? value : -value;
                string text = sign > 0 ? expected : "-" + expected;
                Assert.AreEqual(text, signed.ToString("E31"));
                Assert.IsTrue(signed.TryFormat(buffer, out int written, "E31", null));
                Assert.AreEqual(text, buffer[..written].ToString());
            }
        }

        [TestMethod]
        public void ToStringWithLongExponentSignTest() {
            CultureInfo original = CultureInfo.CurrentCulture;
            CultureInfo custom = (CultureInfo)CultureInfo.InvariantCulture.Clone();
            custom.NumberFormat.NegativeSign = new string('-', 40);

            try {
                CultureInfo.CurrentCulture = custom;
                ddouble value = 0.125d;
                string expected = "1.25e" + custom.NumberFormat.NegativeSign + "1";

                Assert.AreEqual(expected, value.ToString("e2"));
                Span<char> buffer = stackalloc char[expected.Length];
                Assert.IsTrue(value.TryFormat(buffer, out int written, "e2", null));
                Assert.AreEqual(expected, buffer[..written].ToString());
            }
            finally {
                CultureInfo.CurrentCulture = original;
            }
        }

        [TestMethod]
        [DataRow(double.NaN)]
        [DataRow(double.PositiveInfinity)]
        [DataRow(double.NegativeInfinity)]
        public void TryFormatNonFiniteTest(double value) {
            ddouble number = value;
            string expected = value.ToString();
            Span<char> buffer = stackalloc char[expected.Length];

            Assert.IsTrue(number.TryFormat(buffer, out int written, default, null));
            Assert.AreEqual(expected, buffer[..written].ToString());
            Assert.IsFalse(number.TryFormat(buffer[..^1], out written, default, null));
            Assert.AreEqual(0, written);
        }

        [TestMethod]
        public void ParseDigitBoundariesTest() {
            Assert.AreEqual((ddouble)0.125, ddouble.Parse("1.25E-000000001"));
            Assert.AreEqual((ddouble)125, ddouble.Parse("1.25e+0000000002"));
            Assert.AreEqual((ddouble)9007199254740991ul, ddouble.Parse("9007199254740991"));
            Assert.AreEqual((ddouble)9007199254740992ul, ddouble.Parse("9007199254740992"));
            Assert.AreEqual((ddouble)9007199254740993ul, ddouble.Parse("9007199254740993"));
        }

        [TestMethod]
        public void ParseLimitTest() {
            string p9 = "0.9";

            for (int i = 0; i < 40; i++) {
                ddouble v = p9;

                Console.WriteLine(p9);
                Console.WriteLine(v);
                Console.WriteLine($"0x{FloatSplitter.Split(v).mantissa:X14}");

                p9 += "9";
            }

            string p3 = "0.3";

            for (int i = 0; i < 40; i++) {
                ddouble v = p3;

                Console.WriteLine(p3);
                Console.WriteLine(v);
                Console.WriteLine($"0x{FloatSplitter.Split(v).mantissa:X14}");

                p3 += "3";
            }

            string p4 = "0.4";

            for (int i = 0; i < 40; i++) {
                ddouble v = p4;

                Console.WriteLine(p4);
                Console.WriteLine(v);
                Console.WriteLine($"0x{FloatSplitter.Split(v).mantissa:X14}");

                p4 += "4";
            }

            string p5 = "0.5";

            for (int i = 0; i < 40; i++) {
                ddouble v = p5;

                Console.WriteLine(p5);
                Console.WriteLine(v);
                Console.WriteLine($"0x{FloatSplitter.Split(v).mantissa:X14}");

                p5 += "5";
            }
        }

        [TestMethod]
        public void ParseIrregularTest() {
            ddouble nan1 = double.NaN.ToString();
            ddouble nan2 = "nan";
            ddouble nan3 = "NaN";

            ddouble pinf1 = double.PositiveInfinity.ToString();
            ddouble pinf2 = "inf";
            ddouble pinf3 = "+inf";
            ddouble pinf4 = "INF";
            ddouble pinf5 = "+INF";

            ddouble ninf1 = double.NegativeInfinity.ToString();
            ddouble ninf2 = "-inf";
            ddouble ninf3 = "-INF";

            PrecisionAssert.IsNaN(nan1);
            PrecisionAssert.IsNaN(nan2);
            PrecisionAssert.IsNaN(nan3);

            PrecisionAssert.IsPositiveInfinity(pinf1);
            PrecisionAssert.IsPositiveInfinity(pinf2);
            PrecisionAssert.IsPositiveInfinity(pinf3);
            PrecisionAssert.IsPositiveInfinity(pinf4);
            PrecisionAssert.IsPositiveInfinity(pinf5);

            PrecisionAssert.IsNegativeInfinity(ninf1);
            PrecisionAssert.IsNegativeInfinity(ninf2);
            PrecisionAssert.IsNegativeInfinity(ninf3);
        }

        [TestMethod]
        public void SubnormalTest() {
            for ((ddouble x, int exp) = (double.ScaleB(1, -950), -950); x > 0; x /= 2, exp--) {
                ddouble y = x.ToString();

                Console.WriteLine(x);
                Console.WriteLine(y);

                PrecisionAssert.AlmostEqual(x, y, 1e-30);
                Assert.AreEqual(exp, double.ILogB(y.Hi));
            }

            for ((ddouble x, int exp) = (double.BitDecrement(double.ScaleB(1, -950)), -950); x > 0; x /= 2, exp--) {
                ddouble y = x.ToString();

                Console.WriteLine(x);
                Console.WriteLine(y);

                PrecisionAssert.AlmostEqual(x, y, 1e-30);
            }

            for ((ddouble x, int exp) = (double.BitIncrement(double.ScaleB(1, -950)), -950); x > 0; x /= 2, exp--) {
                ddouble y = x.ToString();

                Console.WriteLine(x);
                Console.WriteLine(y);

                PrecisionAssert.AlmostEqual(x, y, 1e-30);
            }

            for ((ddouble x, int exp) = (ddouble.Ldexp(1, -868) + ddouble.Ldexp(1, -964), -868); x > 0; x /= 2, exp--) {
                ddouble y = x.ToString();

                Console.WriteLine(x);
                Console.WriteLine(y);

                PrecisionAssert.AlmostEqual(x, y, 1e-30);
                Assert.AreEqual(exp, double.ILogB(y.Hi));
            }

            for ((ddouble x, int exp) = (ddouble.Ldexp(1, -868) + ddouble.Ldexp(1, -932), -868); x > 0; x /= 2, exp--) {
                ddouble y = x.ToString();

                Console.WriteLine(x);
                Console.WriteLine(y);

                PrecisionAssert.AlmostEqual(x, y, 1e-30);
                Assert.AreEqual(exp, double.ILogB(y.Hi));
            }

            for ((ddouble x, int exp) = (ddouble.Ldexp(1, -868) + ddouble.Ldexp(1, -900), -868); x > 0; x /= 2, exp--) {
                ddouble y = x.ToString();

                Console.WriteLine(x);
                Console.WriteLine(y);

                PrecisionAssert.AlmostEqual(x, y, 1e-30);
                Assert.AreEqual(exp, double.ILogB(y.Hi));
            }

            for ((ddouble x, int exp) = (ddouble.Ldexp(1, -868) + ddouble.Ldexp(1, -964) * ddouble.Rcp(7), -868); x > 0; x /= 2, exp--) {
                ddouble y = x.ToString();

                Console.WriteLine(x);
                Console.WriteLine(y);

                PrecisionAssert.AlmostEqual(x, y, 1e-30);
                Assert.AreEqual(exp, double.ILogB(y.Hi));
            }

            for ((ddouble x, int exp) = (ddouble.Ldexp(1, -868) + ddouble.Ldexp(1, -932) * ddouble.Rcp(7), -868); x > 0; x /= 2, exp--) {
                ddouble y = x.ToString();

                Console.WriteLine(x);
                Console.WriteLine(y);

                PrecisionAssert.AlmostEqual(x, y, 1e-30);
                Assert.AreEqual(exp, double.ILogB(y.Hi));
            }

            for ((ddouble x, int exp) = (ddouble.Ldexp(1, -868) + ddouble.Ldexp(1, -900) * ddouble.Rcp(7), -868); x > 0; x /= 2, exp--) {
                ddouble y = x.ToString();

                Console.WriteLine(x);
                Console.WriteLine(y);

                PrecisionAssert.AlmostEqual(x, y, 1e-30);
                Assert.AreEqual(exp, double.ILogB(y.Hi));
            }

            for ((ddouble x, int exp) = (ddouble.Ldexp(1, -868) * ddouble.Pi + ddouble.Ldexp(1, -964) * ddouble.Rcp(15), -868); x > 0; x /= 2, exp--) {
                ddouble y = x.ToString();

                Console.WriteLine(x);
                Console.WriteLine(y);

                PrecisionAssert.AlmostEqual(x, y, 1e-30);
            }

            for ((ddouble x, int exp) = (ddouble.Ldexp(1, -868) * ddouble.Pi + ddouble.Ldexp(1, -932) * ddouble.Rcp(31), -868); x > 0; x /= 2, exp--) {
                ddouble y = x.ToString();

                Console.WriteLine(x);
                Console.WriteLine(y);

                PrecisionAssert.AlmostEqual(x, y, 1e-30);
            }

            for ((ddouble x, int exp) = (ddouble.Ldexp(1, -868) * ddouble.Pi + ddouble.Ldexp(1, -900) * ddouble.Rcp(63), -868); x > 0; x /= 2, exp--) {
                ddouble y = x.ToString();

                Console.WriteLine(x);
                Console.WriteLine(y);

                PrecisionAssert.AlmostEqual(x, y, 1e-30);
            }

            for ((ddouble x, int exp) = (ddouble.Ldexp(1, -868) * ddouble.Pi + ddouble.Ldexp(1, -964) * ddouble.Rcp(127), -868); x > 0; x /= 10, exp--) {
                ddouble y = x.ToString();

                Console.WriteLine(x);
                Console.WriteLine(y);

                PrecisionAssert.AlmostEqual(x, y, 1e-30);
            }

            for ((ddouble x, int exp) = (ddouble.Ldexp(1, -868) * ddouble.Pi + ddouble.Ldexp(1, -932) * ddouble.Rcp(255), -868); x > 0; x /= 10, exp--) {
                ddouble y = x.ToString();

                Console.WriteLine(x);
                Console.WriteLine(y);

                PrecisionAssert.AlmostEqual(x, y, 1e-30);
            }

            for ((ddouble x, int exp) = (ddouble.Ldexp(1, -868) * ddouble.Pi + ddouble.Ldexp(1, -900) * ddouble.Rcp(512), -868); x > 0; x /= 10, exp--) {
                ddouble y = x.ToString();

                Console.WriteLine(x);
                Console.WriteLine(y);

                PrecisionAssert.AlmostEqual(x, y, 1e-30);
            }
        }
    }
}
