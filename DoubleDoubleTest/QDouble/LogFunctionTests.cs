using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Numerics;

namespace DoubleDoubleTest.QDouble {
    [TestClass]
    public class LogFunctionTests {
        [TestMethod]
        public void LogPrecisionTest() {
            foreach (var (input, natural, decimal_log) in new[] {
                ("0.96875",
                    "-0.03174869831458030115699628274852562992756174132068429884668197499198669325092",
                    "-0.01378828448563329640199037350404941153724784900635805061378758555995033867590"),
                ("1.46875",
                    "0.38441169891033203973479006248129086851854983021894776259710829933985010365732",
                    "0.16694787961581148834552492582673550631885369111940512048519214565503089688481"),
                ("1.99999999999999999999999",
                    "0.69314718055994530941722712145817656807550013434775525412068000949339358030302",
                    "0.30102999566398119521373672325208351050905162581208527726122534129644004135953"),
                ("5761.134125",
                    "8.65888963100971437845442506495981768733740420442266136092142080346321018063343",
                    "3.76050798615680329658803592728480099807819971499422099266603401421770022474331"),
            }) {
                qdouble x = input;
                AssertRelative(qdouble.Log(x), natural);
                AssertRelative(qdouble.Log10(x), decimal_log);
            }

            AssertRelative(qdouble.Log("7.25", 3d), "1.80318524496774777637017121935419882485417158105739929454771477089233113032615");
        }

        [TestMethod]
        public void Log2PrecisionTest() {
            const int intervals = 8192, digits = 120;
            BigInteger scale = BigInteger.Pow(10, digits);
            BigInteger ln2 = LogReference(1, 3, scale);
            double max_relative_error = 0d;

            Assert.AreEqual((qdouble)0d, qdouble.Log2(1d));
            Assert.AreEqual((qdouble)1d, qdouble.Log2(2d));

            for (int i = 1; i < intervals; i++) {
                double x = 1d + (double)i / intervals;
                BigInteger reference = LogReference(i, 2 * intervals + i, scale) * scale / ln2;
                qdouble expected = qdouble.Parse($"{reference}e-{digits}");
                qdouble actual = qdouble.Log2(x);
                double relative_error = (double)(qdouble.Abs(actual - expected) / expected);

                if (relative_error >= 1e-63) {
                    Assert.Fail($"Log2({x}) relative error {relative_error:E5}. Expected {expected:e63}, actual {actual:e63}.");
                }
                max_relative_error = double.Max(max_relative_error, relative_error);
            }

            Console.WriteLine($"Log2 maximum relative error on [1, 2]: {max_relative_error:E5}");
        }

        private static BigInteger LogReference(int numerator, int denominator, BigInteger scale) {
            // log(x) = 2 * atanh((x - 1) / (x + 1)).
            BigInteger z = numerator * scale / denominator, sum = BigInteger.Zero;
            BigInteger square = z * z, scale_square = scale * scale;

            for (BigInteger term = z, n = 1; term != 0; term = term * square / scale_square, n += 2) {
                sum += term / n;
            }

            return 2 * sum;
        }

        [TestMethod]
        public void LogPowersTest() {
            Assert.AreEqual((qdouble)(-1074d), qdouble.Log2(double.Epsilon));
            Assert.AreEqual((qdouble)(-500d), qdouble.Log2(double.ScaleB(1d, -500)));
            Assert.AreEqual((qdouble)1023d, qdouble.Log2(double.ScaleB(1d, 1023)));
            Assert.AreEqual((qdouble)0d, qdouble.Log2(1d));
            Assert.AreEqual((qdouble)1d, qdouble.Log10(10d));
            Assert.AreEqual((qdouble)42d, qdouble.Log10("1e42"));
            Assert.AreEqual((qdouble)(-200d), qdouble.Log10("1e-200"));
            Assert.AreEqual((qdouble)4d, qdouble.Log(81d, 3d));
        }

        [TestMethod]
        public void Log1pPrecisionTest() {
            foreach (var (input, expected) in new[] {
                ("-0.99",
                    "-4.60517018598809136803598290936872841520220297725754595206665580193514521935470"),
                ("-0.06250000000000000000000000000001",
                    "-0.06453852113757117167292391568400359479557529201642050950204447958545676250806"),
                ("-0.0625",
                    "-0.06453852113757117167292391568399292812890862534975384283537781286190120695251"),
                ("0.0625",
                    "0.06062462181643484258060613204042026328620247514472377081451769990871808792215"),
                ("0.06250000000000000000000000000001",
                    "0.06062462181643484258060613204042967505090835749766494728510593515854507754152"),
            }) {
                AssertRelative(qdouble.Log1p(input), expected);
            }

            qdouble near_minus_one = new qdouble(-1d, double.ScaleB(1d, -400));
            AssertRelative(qdouble.Log1p(near_minus_one), -400d * qdouble.Ln2);

            qdouble below_overflow = (+1, 1023, 0xFFFF_FFFF_FFFF_FBFFuL, ulong.MaxValue, ulong.MaxValue, ulong.MaxValue);
            Assert.AreEqual(qdouble.Log(below_overflow), qdouble.Log1p(below_overflow));
        }

        [TestMethod]
        public void LogNearOneTest() {
            double tiny = double.ScaleB(1d, -220);
            qdouble above = new qdouble(1d, tiny), below = new qdouble(1d, -tiny);
            AssertRelative(qdouble.Log(above), tiny);
            AssertRelative(qdouble.Log(below), -tiny);
            AssertRelative(qdouble.Log1p(tiny), tiny);
            AssertRelative(qdouble.Log1p(-tiny), -tiny);
            AssertRelative(qdouble.Log2(above), tiny * qdouble.LbE);
            AssertRelative(qdouble.Log10(below), -tiny * (qdouble.LbE * qdouble.Lg2));

            Assert.AreEqual((qdouble)double.Epsilon, qdouble.Log1p(double.Epsilon));
            Assert.AreEqual((qdouble)(-double.Epsilon), qdouble.Log(new qdouble(1d, -double.Epsilon)));
            Assert.AreEqual((qdouble)(3d * double.Epsilon), qdouble.Log2(new qdouble(1d, 2d * double.Epsilon)));
            Assert.IsTrue(ddouble.IsMinusZero(qdouble.Log10(new qdouble(1d, -double.Epsilon)).Hi));
        }

        [TestMethod]
        public void LogSpecialValuesTest() {
            foreach (Func<qdouble, qdouble> log in new Func<qdouble, qdouble>[] { qdouble.Log2, qdouble.Log10, qdouble.Log }) {
                Assert.IsTrue(ddouble.IsNegativeInfinity(log(0d).Hi));
                Assert.IsTrue(ddouble.IsNaN(log(-0d).Hi));
                Assert.IsTrue(ddouble.IsNaN(log(-1d).Hi));
                Assert.IsTrue(ddouble.IsNaN(log(double.NaN).Hi));
                Assert.IsTrue(ddouble.IsNaN(log(double.NegativeInfinity).Hi));
                Assert.IsTrue(ddouble.IsPositiveInfinity(log(double.PositiveInfinity).Hi));
            }

            Assert.IsTrue(ddouble.IsNaN(qdouble.Log(1d, 1d).Hi));
            Assert.IsTrue(ddouble.IsPositiveInfinity(qdouble.Log(2d, 1d).Hi));
            Assert.IsTrue(ddouble.IsNaN(qdouble.Log(-1d, 2d).Hi));
            Assert.IsTrue(ddouble.IsPlusZero(qdouble.Log1p(0d).Hi));
            Assert.IsTrue(ddouble.IsMinusZero(qdouble.Log1p(-0d).Hi));
            Assert.IsTrue(ddouble.IsNegativeInfinity(qdouble.Log1p(-1d).Hi));
            Assert.IsTrue(ddouble.IsNaN(qdouble.Log1p(-2d).Hi));
            Assert.IsTrue(ddouble.IsNaN(qdouble.Log1p(double.NaN).Hi));
            Assert.IsTrue(ddouble.IsNaN(qdouble.Log1p(double.NegativeInfinity).Hi));
            Assert.IsTrue(ddouble.IsPositiveInfinity(qdouble.Log1p(double.PositiveInfinity).Hi));
        }

        private static void AssertRelative(qdouble actual, qdouble expected) {
            Assert.IsTrue(qdouble.Abs(actual - expected) < qdouble.Abs(expected) * 2e-62,
                $"Expected {expected:e63}, actual {actual:e63}");
        }
    }
}
