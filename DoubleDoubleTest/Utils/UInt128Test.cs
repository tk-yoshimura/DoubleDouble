using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Numerics;

using UInt128 = DoubleDouble.UInt128;

namespace DoubleDoubleTest.Utils {
    [TestClass]
    public class UInt128Test {
        static readonly BigInteger maxvalue = (((BigInteger)UInt64.MaxValue) << 64) + UInt64.MaxValue;
        static readonly ReadOnlyCollection<BigInteger> testcases;

        static UInt128Test() {
            List<BigInteger> vs = new();
            BigInteger v;

            v = maxvalue;
            while (v > 0) {
                vs.Add(v);
                v /= 2;
                vs.Add(v + 1);
                vs.Add(v + 2);
            }
            v = maxvalue - 1;
            while (v > 0) {
                vs.Add(v);
                v /= 3;
            }
            v = maxvalue - 3;
            while (v > 0) {
                vs.Add(v);
                v /= 7;
            }
            v = maxvalue - 5;
            while (v > 0) {
                vs.Add(v);
                v /= 17;
            }
            v = maxvalue - 7;
            while (v > 0) {
                vs.Add(v);
                v /= 23;
            }
            v = maxvalue / 8;
            while (v > 0) {
                vs.Add(v + 2);
                vs.Add(v + 3);
                vs.Add(v + 5);
                v /= 2;
            }
            v = BigInteger.Parse("12345678901234567890123456789012345678");
            while (v > 0) {
                vs.Add(v);
                v /= 10;
            }
            v = BigInteger.Parse("10000000000000000000000000000000000000");
            while (v > 0) {
                vs.Add(v);
                v /= 10;
            }
            v = BigInteger.Parse("98765432109876543210987654321098765432");
            while (v > 0) {
                vs.Add(v);
                v /= 10;
            }
            v = BigInteger.Parse("31415926535897932384626433832795028842");
            while (v > 0) {
                vs.Add(v);
                v /= 10;
            }
            vs.Add(0);

            testcases = Array.AsReadOnly(vs.ToArray());
        }

        [TestMethod]
        public void CreateTest() {
            UInt128 v1 = new(1u, 2u, 3u, 4u);
            UInt128 v2 = new(0x0000000500000006uL, 0x0000000700000008uL);
            UInt128 v3 = UInt128.MaxValue;

            Assert.AreEqual(1u, v1.E3);
            Assert.AreEqual(2u, v1.E2);
            Assert.AreEqual(3u, v1.E1);
            Assert.AreEqual(4u, v1.E0);
            Assert.AreEqual(5u, v2.E3);
            Assert.AreEqual(6u, v2.E2);
            Assert.AreEqual(7u, v2.E1);
            Assert.AreEqual(8u, v2.E0);

            Assert.AreEqual(0x0000000100000002uL, v1.Hi);
            Assert.AreEqual(0x0000000300000004uL, v1.Lo);
            Assert.AreEqual(0x0000000500000006uL, v2.Hi);
            Assert.AreEqual(0x0000000700000008uL, v2.Lo);
            Assert.AreEqual(0xFFFFFFFFFFFFFFFFuL, v3.Hi);
            Assert.AreEqual(0xFFFFFFFFFFFFFFFFuL, v3.Lo);
        }

        [TestMethod]
        public void MaxDigitTest() {
            Assert.ThrowsExactly<OverflowException>(() => {
                UInt128 _ = UInt128.MaxDigit * 10;
            }, $"maxdigit * 10");

            Assert.AreEqual(UInt128.MaxValueDigits, UInt128.MaxDigit.ToString().Length);
        }

        [TestMethod]
        public void BigIntegerTest() {
            BigInteger v = (((BigInteger)UInt64.MaxValue) << 64) + UInt64.MaxValue;
            BigInteger mask = UInt64.MaxValue;

            while (v > 0) {
                UInt128 u = new((UInt64)((v >> 64) & mask), (UInt64)(v & mask));
                UInt128 w = u.ToString();

                Console.WriteLine(v);

                Assert.AreEqual(v.ToString(), u.ToString());
                Assert.AreEqual(w, u);

                v /= 3;
            }
        }

        [TestMethod]
        public void ToStringTest() {
            UInt128 v0 = new(0uL, 0uL);
            UInt128 v1 = new(0uL, 1uL);
            UInt128 v2 = new(0uL, 10uL);
            UInt128 v3 = new(0uL, 100uL);
            UInt128 v4 = new(0uL, 10000000000000uL);
            UInt128 v5 = new(0x00000000033b2e3cuL, 0x9fd0803ce8000000uL);
            UInt128 v6 = new(0x0001ed09bead87c0uL, 0x378d8e6400000000uL);
            UInt128 v7 = new(UInt64.MaxValue, UInt64.MaxValue);

            Assert.AreEqual("0", v0.ToString());
            Assert.AreEqual("1", v1.ToString());
            Assert.AreEqual("10", v2.ToString());
            Assert.AreEqual("100", v3.ToString());
            Assert.AreEqual("10000000000000", v4.ToString());
            Assert.AreEqual("1000000000000000000000000000", v5.ToString());
            Assert.AreEqual("10000000000000000000000000000000000", v6.ToString());
            Assert.AreEqual("340282366920938463463374607431768211455", v7.ToString());

            Assert.AreEqual("0", v0.ToString("D"));
            Assert.AreEqual("00", v0.ToString("D2"));
            Assert.AreEqual("0", v0.ToString("X"));
            Assert.AreEqual("1", v1.ToString("D"));
            Assert.AreEqual("0001", v1.ToString("D4"));
            Assert.AreEqual("100", v3.ToString("d"));
            Assert.AreEqual("100", v3.ToString("d2"));
            Assert.AreEqual("100", v3.ToString("D3"));
            Assert.AreEqual("0100", v3.ToString("D4"));
            Assert.AreEqual("33b2e3c9fd0803ce8000000", v5.ToString("x"));
            Assert.AreEqual("33B2E3C9FD0803CE8000000", v5.ToString("X"));
            Assert.AreEqual("0033b2e3c9fd0803ce8000000", v5.ToString("x25"));
            Assert.AreEqual("00033B2E3C9FD0803CE8000000", v5.ToString("X26"));
            Assert.AreEqual("33b2e3c9fd0803ce8000000", v5.ToString("x22"));

            Assert.AreEqual("0", $"{v0:D}");
            Assert.AreEqual("00", $"{v0:D2}");
            Assert.AreEqual("1", $"{v1:D}");
            Assert.AreEqual("0001", $"{v1:D4}");
            Assert.AreEqual("100", $"{v3:d}");
            Assert.AreEqual("100", $"{v3:d2}");
            Assert.AreEqual("100", $"{v3:D3}");
            Assert.AreEqual("0100", $"{v3:D4}");
            Assert.AreEqual("33b2e3c9fd0803ce8000000", $"{v5:x}");
            Assert.AreEqual("33B2E3C9FD0803CE8000000", $"{v5:X}");
            Assert.AreEqual("0033b2e3c9fd0803ce8000000", $"{v5:x25}");
            Assert.AreEqual("00033B2E3C9FD0803CE8000000", $"{v5:X26}");
            Assert.AreEqual("33b2e3c9fd0803ce8000000", $"{v5:x22}");
        }

        [TestMethod]
        [DataRow("Xfoo")]
        [DataRow("F2")]
        public void InvalidFormatTest(string format) {
            UInt128 value = 1u;

            Assert.ThrowsExactly<FormatException>(() => value.ToString(format));
        }

        [TestMethod]
        public void DecimalChunkBoundaryTest() {
            BigInteger[] boundaries = [
                BigInteger.Pow(10, 18), BigInteger.One << 64, BigInteger.Pow(10, 19),
                BigInteger.One << 112, BigInteger.Pow(10, 36), BigInteger.Pow(10, 38),
            ];
            Span<char> text = stackalloc char[UInt128.MaxValueDigits];

            foreach (BigInteger boundary in boundaries) {
                for (int offset = -1; offset <= 1; offset++) {
                    string expected = (boundary + offset).ToString();
                    UInt128 value = UInt128.Parse(expected);
                    Assert.AreEqual(boundary + offset, (BigInteger)value);
                    Assert.AreEqual(expected, value.ToString());
                    Assert.AreEqual(expected.Length, value.WriteDecimalDigits(text[..expected.Length]));
                    Assert.IsTrue(text[..expected.Length].SequenceEqual(expected));
                    Assert.AreEqual(0, value.WriteDecimalDigits(text[..(expected.Length - 1)]));
                }
            }
        }

        [TestMethod]
        public void ParseTest() {
            UInt128 v0 = "0";
            UInt128 v1 = "1";
            UInt128 v2 = "10";
            UInt128 v3 = "100";
            UInt128 v4 = "10000000000000";
            UInt128 v5 = "1000000000000000000000000000";
            UInt128 v6 = "10000000000000000000000000000000000";
            UInt128 v7 = "340282366920938463463374607431768211455";

            Assert.AreEqual("0", v0.ToString());
            Assert.AreEqual("1", v1.ToString());
            Assert.AreEqual("10", v2.ToString());
            Assert.AreEqual("100", v3.ToString());
            Assert.AreEqual("10000000000000", v4.ToString());
            Assert.AreEqual("1000000000000000000000000000", v5.ToString());
            Assert.AreEqual("10000000000000000000000000000000000", v6.ToString());
            Assert.AreEqual("340282366920938463463374607431768211455", v7.ToString());

            Assert.ThrowsExactly<OverflowException>(() => {
                UInt128 v7 = "340282366920938463463374607431768211456";
            });

            Assert.ThrowsExactly<OverflowException>(() => {
                UInt128 v7 = "3402823669209384634633746074317682114560";
            });

            Assert.ThrowsExactly<FormatException>(() => {
#pragma warning disable CS8604
                UInt128 v7 = null;
#pragma warning restore CS8604
            });

            Assert.ThrowsExactly<FormatException>(() => {
                UInt128 v7 = "abc";
            });

            Assert.ThrowsExactly<FormatException>(() => {
                UInt128 v7 = "";
            });

            Assert.IsTrue(UInt128.TryParse("00010000000000000000000", out UInt128 chunkBoundary));
            Assert.AreEqual("10000000000000000000", chunkBoundary.ToString());
            Assert.AreEqual("1023456789", UInt128.Parse("123456789\n").ToString());
            Assert.IsFalse(UInt128.TryParse("340282366920938463463374607431768211456", out _));
            Assert.IsFalse(UInt128.TryParse("1\n\n", out _));
        }

        [TestMethod]
        public void ParseMaxValueChunksTest() {
            BigInteger radix = BigInteger.Pow(10, 19);
            BigInteger prefix = maxvalue - maxvalue % radix;
            foreach (BigInteger boundary in new[] { prefix - 1, prefix, maxvalue, maxvalue + 1, prefix + radix }) {
                Assert.AreEqual(boundary <= maxvalue, UInt128.TryParse(boundary.ToString(), out UInt128 actual));
                Assert.AreEqual(boundary <= maxvalue ? boundary : BigInteger.Zero, (BigInteger)actual);
            }
        }

        [TestMethod]
        public void DecimalParsingBoundaryTest() {
            Assert.AreEqual((UInt128)42u, UInt128.Parse("42\n"));

            string too_large = "4" + new string('0', 38);
            Assert.IsFalse(UInt128.TryParse(too_large, out UInt128 result));
            Assert.AreEqual(UInt128.Zero, result);
            Assert.ThrowsExactly<OverflowException>(() => UInt128.Parse(too_large));
        }

        [TestMethod]
        public void DecimalParsingAtDigitLimitWithFinalNewlineTest() {
            // The legacy parser counts the final LF toward its 39-character limit and pads the last group.
            foreach (int digits in new[] { 37, 38 }) {
                string text = "1" + new string('0', digits - 1) + "\n";
                BigInteger expected = BigInteger.Pow(10, digits);
                Assert.IsTrue(UInt128.TryParse(text, out UInt128 result));
                Assert.AreEqual(expected, (BigInteger)result);
                Assert.AreEqual(expected, (BigInteger)UInt128.Parse(text));
            }

            string max_width = "1" + new string('0', 38);
            Assert.AreEqual(BigInteger.Pow(10, 38), (BigInteger)UInt128.Parse(max_width));
            Assert.IsFalse(UInt128.TryParse(max_width + "\n", out UInt128 overflowed));
            Assert.AreEqual(UInt128.Zero, overflowed);
            Assert.ThrowsExactly<OverflowException>(() => UInt128.Parse(max_width + "\n"));

            // The internal reader also checks length when the caller has not validated it.
            Assert.IsFalse(UInt128.TryParseDecimal(max_width + "\n", out overflowed));
            Assert.AreEqual(UInt128.Zero, overflowed);
        }

        [TestMethod]
        [DataRow("")]
        [DataRow("\n")]
        public void DecimalParsingRejectsAnEmptyDigitSpanTest(string text) {
            Assert.IsFalse(UInt128.TryParseDecimal(text, out UInt128 result));
            Assert.AreEqual(UInt128.Zero, result);
            Assert.IsFalse(UInt128.TryParse(text, out result));
            Assert.AreEqual(UInt128.Zero, result);
            Assert.ThrowsExactly<FormatException>(() => UInt128.Parse(text));
        }

        [TestMethod]
        [DataRow("\u0661")]
        [DataRow("00\u0661\n")]
        [DataRow("123\n456")]
        [DataRow("1\r\n")]
        [DataRow("1\0")]
        public void DecimalParsingRejectsMalformedDigitsTest(string text) {
            Assert.IsFalse(UInt128.TryParse(text, out UInt128 result));
            Assert.AreEqual(UInt128.Zero, result);
            Assert.ThrowsExactly<FormatException>(() => UInt128.Parse(text));
        }

        [TestMethod]
        [DataRow("000\n")]
        [DataRow("0000000000000000000000000000000000000000\n")]
        public void DecimalParsingAcceptsZeroBeforeFinalNewlineTest(string text) {
            Assert.IsTrue(UInt128.TryParse(text, out UInt128 result));
            Assert.AreEqual(UInt128.Zero, result);
            Assert.AreEqual(UInt128.Zero, UInt128.Parse(text));
        }

        [TestMethod]
        public void ObjectEqualityTest() {
            UInt128 once = 1u;

            Assert.IsTrue(once.Equals((object)(UInt128)1u));
            Assert.IsFalse(once.Equals((object)1u));
            Assert.IsFalse(once.Equals((object)null));
        }

        [TestMethod]
        public void CmpTest() {
            UInt128 v1 = new(1u, 2u, 3u, 4u);
            UInt128 v2 = new(2u, 2u, 3u, 4u);
            UInt128 v3 = new(1u, 3u, 3u, 4u);
            UInt128 v4 = new(1u, 2u, 4u, 4u);
            UInt128 v5 = new(1u, 2u, 3u, 5u);
            UInt128 v6 = new(1u, 2u, 3u, 4u);
            object obj = null;

            Assert.IsTrue(v1 < v2);
            Assert.IsTrue(v1 < v3);
            Assert.IsTrue(v1 < v4);
            Assert.IsTrue(v1 < v5);
            Assert.IsTrue(v2 > v3);
            Assert.IsTrue(v2 > v4);
            Assert.IsTrue(v2 > v5);
            Assert.IsTrue(v3 > v4);
            Assert.IsTrue(v3 > v5);
            Assert.IsTrue(v4 > v5);

            Assert.IsTrue(v1 <= v2);
            Assert.IsTrue(v1 <= v3);
            Assert.IsTrue(v1 <= v4);
            Assert.IsTrue(v1 <= v5);
            Assert.IsTrue(v2 >= v3);
            Assert.IsTrue(v2 >= v4);
            Assert.IsTrue(v2 >= v5);
            Assert.IsTrue(v3 >= v4);
            Assert.IsTrue(v3 >= v5);
            Assert.IsTrue(v4 >= v5);

            Assert.IsFalse(v1 > v2);
            Assert.IsFalse(v1 > v3);
            Assert.IsFalse(v1 > v4);
            Assert.IsFalse(v1 > v5);
            Assert.IsFalse(v2 < v3);
            Assert.IsFalse(v2 < v4);
            Assert.IsFalse(v2 < v5);
            Assert.IsFalse(v3 < v4);
            Assert.IsFalse(v3 < v5);
            Assert.IsFalse(v4 < v5);

            Assert.IsFalse(v1 >= v2);
            Assert.IsFalse(v1 >= v3);
            Assert.IsFalse(v1 >= v4);
            Assert.IsFalse(v1 >= v5);
            Assert.IsFalse(v2 <= v3);
            Assert.IsFalse(v2 <= v4);
            Assert.IsFalse(v2 <= v5);
            Assert.IsFalse(v3 <= v4);
            Assert.IsFalse(v3 <= v5);
            Assert.IsFalse(v4 <= v5);

            Assert.IsTrue(v1 == v6);
            Assert.IsFalse(v1 != v6);
            Assert.IsTrue(v1 <= v6);
            Assert.IsTrue(v1 >= v6);

            Assert.IsTrue(v1.Equals(v1));
            Assert.IsFalse(v1.Equals(v2));
            Assert.IsTrue(v1.Equals(v6));
            Assert.IsFalse(v1.Equals(obj));

            Assert.AreEqual(-1, v1.CompareTo(v5));
            Assert.AreEqual(0, v1.CompareTo(v6));
            Assert.AreEqual(+1, v2.CompareTo(v3));
        }

        [TestMethod]
        public void RightShiftTest() {
            BigInteger v = BigInteger.Parse("234567891234567891234567891234567891234");

            for (int sft = 0; sft <= 130; sft++) {
                BigInteger u = v >> sft;
                UInt128 w = (UInt128)v.ToString() >> sft;

                Assert.AreEqual(u.ToString(), w.ToString(), $"{sft}");
            }

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => {
                UInt128 b = new(0u, 0u, 0u, 123456u);

                UInt128 c = b >> -1;
            });
        }

        [TestMethod]
        public void LeftShiftTest() {
            BigInteger v1 = BigInteger.Parse("234567891234567891234567891234567891234");
            BigInteger v2 = BigInteger.Parse("2345678912345");

            for (int sft = 0; sft <= 130; sft++) {
                BigInteger u = (v1 >> sft) << sft;
                UInt128 w = (UInt128)(v1 >> sft).ToString() << sft;

                Assert.AreEqual(u.ToString(), w.ToString(), $"{sft}");
            }

            for (int sft = 0; sft <= 130; sft++) {
                BigInteger u = (v2 << sft) & maxvalue;
                UInt128 w = (UInt128)(v2).ToString() << sft;

                Assert.AreEqual(u.ToString(), w.ToString(), $"{sft}");
            }

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => {
                UInt128 b = new(0u, 0u, 0u, 123456u);

                UInt128 c = b << -1;
            });
        }

        [TestMethod]
        [DataRow(-1, 6u, 1u)]
        [DataRow(0, 3u, 3u)]
        [DataRow(1, 1u, 6u)]
        public void SignedShiftCountTest(int count, uint right, uint left) {
            UInt128 value = 3u;

            Assert.AreEqual((UInt128)right, UInt128.RightShift(value, count));
            Assert.AreEqual((UInt128)left, UInt128.LeftShift(value, count));
        }

        [TestMethod]
        public void AddTest() {
            UInt128 v1 = new(~0u, 0u, 0u, 1u), v2 = new(0u, ~0u, ~0u, ~0u - 1u);

            Assert.AreEqual(new UInt128(~0u, ~0u, ~0u, ~0u), v1 + v2);

            for (int i = 0; i < testcases.Count; i++) {
                for (int j = 0; j < testcases.Count; j++) {
                    UInt128 i0 = testcases[i].ToString(), i1 = testcases[j].ToString();

                    Console.WriteLine($"{i0} + {i1}");

                    if (testcases[i] + testcases[j] > maxvalue) {
                        Assert.ThrowsExactly<OverflowException>(() => {
                            UInt128 _ = i0 + i1;
                        }, $"{i0} + {i1}");

                        if (i0 <= UInt64.MaxValue) {
                            Assert.ThrowsExactly<OverflowException>(() => {
                                UInt128 _ = i0.Lo + i1;
                            }, $"{i0} + {i1}");
                        }
                        if (i0 <= UInt32.MaxValue) {
                            Assert.ThrowsExactly<OverflowException>(() => {
                                UInt128 _ = i0.E0 + i1;
                            }, $"{i0} + {i1}");
                        }

                        if (i1 <= UInt64.MaxValue) {
                            Assert.ThrowsExactly<OverflowException>(() => {
                                UInt128 _ = i0 + i1.Lo;
                            }, $"{i0} + {i1}");
                        }
                        if (i1 <= UInt32.MaxValue) {
                            Assert.ThrowsExactly<OverflowException>(() => {
                                UInt128 _ = i0 + i1.E0;
                            }, $"{i0} + {i1}");
                        }
                    }
                    else {
                        Assert.AreEqual((testcases[i] + testcases[j]).ToString(), (i0 + i1).ToString(), $"{i0} + {i1}");

                        if (i0 <= UInt64.MaxValue) {
                            Assert.AreEqual((testcases[i] + testcases[j]).ToString(), (i0.Lo + i1).ToString(), $"{i0} + {i1}");
                        }
                        if (i0 <= UInt32.MaxValue) {
                            Assert.AreEqual((testcases[i] + testcases[j]).ToString(), (i0.E0 + i1).ToString(), $"{i0} + {i1}");
                        }

                        if (i1 <= UInt64.MaxValue) {
                            Assert.AreEqual((testcases[i] + testcases[j]).ToString(), (i0 + i1.Lo).ToString(), $"{i0} + {i1}");
                        }
                        if (i1 <= UInt32.MaxValue) {
                            Assert.AreEqual((testcases[i] + testcases[j]).ToString(), (i0 + i1.E0).ToString(), $"{i0} + {i1}");
                        }
                    }
                }
            }
        }

        [TestMethod]
        public void SubTest() {
            UInt128 v1 = new(1u, 0u, 0u, 0u), v2 = new(0u, ~0u, ~0u, ~0u), v3 = new(1u, 0u, 0u, 1u);

            Assert.AreEqual((UInt128)1, v1 - v2);

            Assert.ThrowsExactly<OverflowException>(() => {
                UInt128 _ = v1 - v3;
            });

            for (int i = 0; i < testcases.Count; i++) {
                for (int j = 0; j < testcases.Count; j++) {
                    UInt128 i0 = testcases[i].ToString(), i1 = testcases[j].ToString();

                    Console.WriteLine($"{i0} - {i1}");

                    if (i0 < i1) {
                        Assert.ThrowsExactly<OverflowException>(() => {
                            UInt128 _ = i0 - i1;
                        }, $"{i0} - {i1}");

                        if (i0 <= UInt64.MaxValue) {
                            Assert.ThrowsExactly<OverflowException>(() => {
                                UInt128 _ = i0.Lo - i1;
                            }, $"{i0} - {i1}");
                        }
                        if (i0 <= UInt32.MaxValue) {
                            Assert.ThrowsExactly<OverflowException>(() => {
                                UInt128 _ = i0.E0 - i1;
                            }, $"{i0} - {i1}");
                        }

                        if (i1 <= UInt64.MaxValue) {
                            Assert.ThrowsExactly<OverflowException>(() => {
                                UInt128 _ = i0 - i1.Lo;
                            }, $"{i0} - {i1}");
                        }
                        if (i1 <= UInt32.MaxValue) {
                            Assert.ThrowsExactly<OverflowException>(() => {
                                UInt128 _ = i0 - i1.E0;
                            }, $"{i0} - {i1}");
                        }
                    }
                    else {
                        Assert.AreEqual((testcases[i] - testcases[j]).ToString(), (i0 - i1).ToString(), $"{i0} - {i1}");

                        if (i0 <= UInt64.MaxValue) {
                            Assert.AreEqual((testcases[i] - testcases[j]).ToString(), (i0.Lo - i1).ToString(), $"{i0} - {i1}");
                        }
                        if (i0 <= UInt32.MaxValue) {
                            Assert.AreEqual((testcases[i] - testcases[j]).ToString(), (i0.E0 - i1).ToString(), $"{i0} - {i1}");
                        }

                        if (i1 <= UInt64.MaxValue) {
                            Assert.AreEqual((testcases[i] - testcases[j]).ToString(), (i0 - i1.Lo).ToString(), $"{i0} - {i1}");
                        }
                        if (i1 <= UInt32.MaxValue) {
                            Assert.AreEqual((testcases[i] - testcases[j]).ToString(), (i0 - i1.E0).ToString(), $"{i0} - {i1}");
                        }
                    }
                }
            }
        }

        [TestMethod]
        public void MulTest() {
            UInt128 v1 = new(0u, 1u, 0u, 1u), v2 = new(0u, 0u, ~0u, ~0u);

            Assert.AreEqual(new UInt128(~0u, ~0u, ~0u, ~0u), v1 * v2);

            for (int i = 0; i < testcases.Count; i++) {
                for (int j = 0; j < testcases.Count; j++) {
                    UInt128 i0 = testcases[i].ToString(), i1 = testcases[j].ToString();

                    Console.WriteLine($"{i0} * {i1}");

                    if (testcases[i] * testcases[j] > maxvalue) {
                        Assert.ThrowsExactly<OverflowException>(() => {
                            UInt128 _ = i0 * i1;
                        }, $"{i0} * {i1}");

                        if (i0 <= UInt64.MaxValue) {
                            Assert.ThrowsExactly<OverflowException>(() => {
                                UInt128 _ = i0.Lo * i1;
                            }, $"{i0} * {i1}");
                        }
                        if (i0 <= UInt32.MaxValue) {
                            Assert.ThrowsExactly<OverflowException>(() => {
                                UInt128 _ = i0.E0 * i1;
                            }, $"{i0} * {i1}");
                        }

                        if (i1 <= UInt64.MaxValue) {
                            Assert.ThrowsExactly<OverflowException>(() => {
                                UInt128 _ = i0 * i1.Lo;
                            }, $"{i0} * {i1}");
                        }
                        if (i1 <= UInt32.MaxValue) {
                            Assert.ThrowsExactly<OverflowException>(() => {
                                UInt128 _ = i0 * i1.E0;
                            }, $"{i0} * {i1}");
                        }
                    }
                    else {
                        Assert.AreEqual((testcases[i] * testcases[j]).ToString(), (i0 * i1).ToString(), $"{i0} * {i1}");

                        if (i0 <= UInt64.MaxValue) {
                            Assert.AreEqual((testcases[i] * testcases[j]).ToString(), (i0.Lo * i1).ToString(), $"{i0} * {i1}");
                        }
                        if (i0 <= UInt32.MaxValue) {
                            Assert.AreEqual((testcases[i] * testcases[j]).ToString(), (i0.E0 * i1).ToString(), $"{i0} * {i1}");
                        }

                        if (i1 <= UInt64.MaxValue) {
                            Assert.AreEqual((testcases[i] * testcases[j]).ToString(), (i0 * i1.Lo).ToString(), $"{i0} * {i1}");
                        }
                        if (i1 <= UInt32.MaxValue) {
                            Assert.AreEqual((testcases[i] * testcases[j]).ToString(), (i0 * i1.E0).ToString(), $"{i0} * {i1}");
                        }
                    }
                }
            }
        }

        [TestMethod]
        public void ScalarDivisionByZeroTest() {
            UInt128 value = UInt128.MaxValue;

            Assert.ThrowsExactly<DivideByZeroException>(() => _ = value / 0u);
            Assert.ThrowsExactly<DivideByZeroException>(() => _ = value / 0UL);
        }

        [TestMethod]
        [DataRow(12u, 4u, 3u)]
        [DataRow(13u, 4u, 3u)]
        [DataRow(14u, 4u, 4u)]
        [DataRow(15u, 4u, 4u)]
        [DataRow(10u, 3u, 3u)]
        [DataRow(11u, 3u, 4u)]
        [DataRow(2u, 1u, 2u)]
        public void RoundDivTest(uint dividend, uint divisor, uint expected) {
            Assert.AreEqual((UInt128)expected, UInt128.RoundDiv(dividend, divisor));
        }

        [TestMethod]
        public void RoundDivWithLargeDivisorTest() {
            UInt128 divisor = UInt128.MaxValue;
            UInt128 below_midpoint = divisor >> 1;
            Assert.AreEqual(UInt128.Zero, UInt128.RoundDiv(below_midpoint, divisor));
            Assert.AreEqual((UInt128)1u, UInt128.RoundDiv(below_midpoint + 1u, divisor));
            Assert.AreEqual((UInt128)1u, UInt128.RoundDiv(below_midpoint, divisor - 1u));
            Assert.AreEqual(divisor, UInt128.RoundDiv(divisor, 1u));
            Assert.ThrowsExactly<DivideByZeroException>(() => UInt128.RoundDiv(divisor, 0u));
        }

        [TestMethod]
        public void DivRemAtTopBitDivisorBoundaryTest() {
            UInt128 top_bit = (UInt128)1u << 127;
            foreach (UInt128 divisor in new[] { top_bit - 1u, top_bit, top_bit + 1u }) {
                foreach (UInt128 dividend in new[] { divisor - 1u, divisor, divisor + 1u, UInt128.MaxValue }) {
                    BigInteger expected_quotient = BigInteger.DivRem(dividend, divisor, out BigInteger expected_remainder);
                    (UInt128 quotient, UInt128 remainder) = UInt128.DivRem(dividend, divisor);
                    Assert.AreEqual(expected_quotient, (BigInteger)quotient);
                    Assert.AreEqual(expected_remainder, (BigInteger)remainder);
                }
            }
        }

        [TestMethod]
        public void DivTest() {
            UInt128 v1 = new(~0u, ~0u, ~0u, ~0u), v2 = new(0u, 0u, 0u, 1u);

            Assert.AreEqual(new UInt128(~0u, ~0u, ~0u, ~0u), v1 / v2);

            for (int i = 0; i < testcases.Count; i++) {
                for (int j = 0; j < testcases.Count; j++) {
                    UInt128 i0 = testcases[i].ToString(), i1 = testcases[j].ToString();

                    Console.WriteLine($"{i0} / {i1}");

                    if (testcases[j] <= 0) {
                        Assert.ThrowsExactly<DivideByZeroException>(() => {
                            UInt128 _ = i0 / i1;
                        }, $"{i0} / {i1}");
                    }
                    else {
                        Assert.AreEqual((testcases[i] / testcases[j]).ToString(), (i0 / i1).ToString(), $"{i0} / {i1}");

                        if (i0 <= UInt64.MaxValue) {
                            Assert.AreEqual((testcases[i] / testcases[j]).ToString(), (i0.Lo / i1).ToString(), $"{i0} / {i1}");
                        }
                        if (i0 <= UInt32.MaxValue) {
                            Assert.AreEqual((testcases[i] / testcases[j]).ToString(), (i0.E0 / i1).ToString(), $"{i0} / {i1}");
                        }

                        if (i1 <= UInt64.MaxValue) {
                            Assert.AreEqual((testcases[i] / testcases[j]).ToString(), (i0 / i1.Lo).ToString(), $"{i0} / {i1}");
                        }
                        if (i1 <= UInt32.MaxValue) {
                            Assert.AreEqual((testcases[i] / testcases[j]).ToString(), (i0 / i1.E0).ToString(), $"{i0} / {i1}");
                        }
                    }
                }
            }
        }

        [TestMethod]
        public void RemTest() {
            UInt128 v1 = new(~0u, ~0u, ~0u, ~0u), v2 = new(0u, 0u, 0u, 1u);

            Assert.AreEqual(UInt128.Zero, v1 % v2);

            for (int i = 0; i < testcases.Count; i++) {
                for (int j = 0; j < testcases.Count; j++) {
                    UInt128 i0 = testcases[i].ToString(), i1 = testcases[j].ToString();

                    Console.WriteLine($"{i0} % {i1}");

                    if (testcases[j] <= 0) {
                        Assert.ThrowsExactly<DivideByZeroException>(() => {
                            UInt128 _ = i0 % i1;
                        }, $"{i0} % {i1}");
                    }
                    else {
                        Assert.AreEqual((testcases[i] % testcases[j]).ToString(), (i0 % i1).ToString(), $"{i0} % {i1}");

                        if (i0 <= UInt64.MaxValue) {
                            Assert.AreEqual((testcases[i] % testcases[j]).ToString(), (i0.Lo % i1).ToString(), $"{i0} % {i1}");
                        }
                        if (i0 <= UInt32.MaxValue) {
                            Assert.AreEqual((testcases[i] % testcases[j]).ToString(), (i0.E0 % i1).ToString(), $"{i0} % {i1}");
                        }

                        if (i1 <= UInt64.MaxValue) {
                            Assert.AreEqual((testcases[i] % testcases[j]).ToString(), (i0 % i1.Lo).ToString(), $"{i0} % {i1}");
                        }
                        if (i1 <= UInt32.MaxValue) {
                            Assert.AreEqual((testcases[i] % testcases[j]).ToString(), (i0 % i1.E0).ToString(), $"{i0} % {i1}");
                        }
                    }
                }
            }
        }

        [TestMethod]
        public void ExpandMulTest() {
            for (int i = 0; i < testcases.Count; i++) {
                for (int j = 0; j < testcases.Count; j++) {
                    UInt128 i0 = testcases[i].ToString(), i1 = testcases[j].ToString();
                    (UInt128 hi, UInt128 lo) = UInt128.ExpandMul(i0, i1);

                    Console.WriteLine($"{i0} * {i1}");

                    BigInteger m = ((BigInteger)hi << 128) | lo;

                    Assert.AreEqual(testcases[i] * testcases[j], m, $"{i0} * {i1}");
                }
            }
        }

        [TestMethod]
        public void MulShiftTest() {
            foreach (int sft in new int[] { 0, 3, 9, 16, 32, 33, 63, 64, 65, 95, 96, 110, 127, 128 }) {
                for (int i = 0; i < testcases.Count; i += 4) {
                    for (int j = 0; j < testcases.Count; j += 4) {
                        UInt128 i0 = testcases[i].ToString(), i1 = testcases[j].ToString();
                        BigInteger n = (testcases[i] * testcases[j]) >> sft;

                        Console.WriteLine($"{i0} * {i1}");

                        if (n > maxvalue) {
                            Assert.ThrowsExactly<OverflowException>(() => {
                                UInt128 _ = UInt128.MulShift(i0, i1, sft);
                            }, $"({i0} * {i1}) >> sft");
                        }
                        else {
                            UInt128 v = UInt128.MulShift(i0, i1, sft);

                            Assert.AreEqual(n.ToString(), v.ToString(), $"({i0} * {i1}) >> sft");
                        }
                    }
                }
            }
        }

        [TestMethod]
        public void BitwiseOpTest() {
            UInt128 v1 = new(0x0000001000000020uL, 0x0000003000000040uL);
            UInt128 v2 = new(0x0000000500000006uL, 0x0000000700000008uL);

            Assert.AreEqual(UInt128.Zero, v1 & v2);
            Assert.AreEqual(v1, v1 & v1);
            Assert.AreEqual(v2, v2 & v2);

            Assert.AreEqual(new UInt128(0x0000001500000026uL, 0x0000003700000048uL), v1 | v2);
            Assert.AreEqual(v1, v1 | v1);
            Assert.AreEqual(v2, v2 | v2);

            Assert.AreEqual(new UInt128(~0x0000001000000020uL, ~0x0000003000000040uL), ~v1);

            Assert.AreEqual(UInt128.Zero, v1 ^ v1);
            Assert.AreEqual(UInt128.MaxValue, v1 ^ ~v1);
            Assert.AreEqual(new UInt128(0x0000001500000026uL, 0x0000003700000048uL), v1 ^ v2);
        }
    }
}
