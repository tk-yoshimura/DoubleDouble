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

        // Reference values were computed with a high-precision atanh series.
        [TestMethod]
        public void Log2RepresentativeValuesTest() {
            foreach (var (input, expected) in new[] {
                (new qdouble(1d, double.ScaleB(1d, -100)),
                    "1.1380857159135323136872512111519108002220429445545503536703176602551656171627e-30"),
                ((qdouble)double.BitDecrement(1d + double.ScaleB(1d, -12)),
                    "3.5217748030070697333814512959680538909082284993366307952533921661008459049669e-4"),
                ((qdouble)double.BitIncrement(1d + double.ScaleB(1d, -12)),
                    "3.5217748030134750225977685538844797030343061828839690377470257033611068228244e-4"),
                ((qdouble)"1.2345678901234567890123456789012345678901234567890123456789012345",
                    "3.0400617390584454219743736175453732875488979548410027557348315669385364258893e-1"),
                ((qdouble)double.BitDecrement(1.5d - double.ScaleB(1d, -12)),
                    "5.847276679639207850203961877776038693277306869844398483961185017474667528959e-1"),
                ((qdouble)double.BitIncrement(1.5d - double.ScaleB(1d, -12)),
                    "5.8472766796392121221346015085436902636097634122552993203217702272572208304517e-1"),
                ((qdouble)double.BitDecrement(2d),
                    "9.9999999999999983982867480925410680940998138512385400255035235601313376226064e-1"),
                (new qdouble(2d, -double.ScaleB(1d, -160)),
                    "9.9999999999999999999999999999999999999999999999950643399773273105598061227321e-1"),
            }) {
                AssertRelative(qdouble.Log2(input), expected);
            }
        }

        [TestMethod]
        public void LogAndLog10RepresentativeValuesTest() {
            foreach (var (input, natural, decimal_log) in new[] {
                ((qdouble)0.375d,
                    "-9.8082925301172623685645112745200399957900984525801631062734569484268657269047e-1",
                    "-4.2596873227228114834618878091836377110444078019562975910141674307609541503961e-1"),
                ((qdouble)"0.1",
                    "-2.3025850929940456840179914546843642076011014886287729760333279009675726096773",
                    "-1"),
                (new qdouble(1d, -double.ScaleB(1d, -100)),
                    "-7.8886090522101180541172856528309738043709949219438020797296810051254085586598e-31",
                    "-3.4259793812668956672956254899134159140133956594414301822310301743347052241863e-31"),
                (new qdouble(10d, -double.ScaleB(1d, -160)),
                    "2.3025850929940456840179914546843642076011014886287045532567495407590314119437",
                    "9.9999999999999999999999999999999999999999999999997028436569551909940318004761e-1"),
                ((qdouble)"0.9876543210987654321098765432109876543210987654321098765432109876",
                    "-1.2422519886057153306371253630874922387335345684972693482374082241192911707028e-2",
                    "-5.3950318378480343226415550829675379574920793870945428224360455953592746126804e-3"),
                ((qdouble)"9e-250",
                    "-5.734490486711752016217073731972460004909803910415477451048625865746181638329e2",
                    "-2.4904575749056067512540994419348976938159974227161860827034026871938954169443e2"),
                ((qdouble)(3d * double.Epsilon),
                    "-7.4334145963271315262271205320915910840843965374509139347387563586226725570223e2",
                    "-3.2282909408839614122226054503085039543983580382611387750256922761020896612794e2"),
                ((qdouble)"1.5e250",
                    "5.7605173835661958538647587678655540103684736258065573820594598956603725309058e2",
                    "2.501760912590556812420812890085306222824319389827285873235194381791781209635e2"),
                ((qdouble)double.MaxValue,
                    "7.0978271289338399673222338991065714550397314873666416303860305771470605931916e2",
                    "3.0825471555991674385065225487021650119807268815165537539715412210194224955927e2"),
            }) {
                AssertRelative(qdouble.Log(input), natural);
                AssertRelative(qdouble.Log10(input), decimal_log);
            }
        }

        [TestMethod]
        public void LogRepresentativeBasesTest() {
            foreach (var (input, base_value, expected) in new[] {
                ((qdouble)0.375d, (qdouble)4d,
                    "-7.0751874963942190927313052802609174562009279615375946977212367272945088610282e-1"),
                ((qdouble)2.5d, (qdouble)0.75d,
                    "-3.1850811003446755336936030019228339652279439194987385668416754327453938965693"),
                ((qdouble)0.125d, (qdouble)0.5d,
                    "3"),
                ((qdouble)3d, new qdouble(1d, double.ScaleB(1d, -100)),
                    "1.3926565271482380762826434696488763293738678488478554082008210952512114811171e30"),
            }) {
                AssertRelative(qdouble.Log(input, base_value), expected);
            }
        }

        [TestMethod]
        public void Log2AndLog10OfOnePlusTest() {
            qdouble log10e = "0.43429448190325182765112891891660508229439700580366656611445378316586465";
            double tiny = double.ScaleB(1d, -220);

            AssertRelative(qdouble.Log2P1(tiny), tiny * qdouble.LbE);
            AssertRelative(qdouble.Log10P1(-tiny), -tiny * log10e);
            Assert.AreEqual((qdouble)2d, qdouble.Log2P1(3d));
            AssertRelative(qdouble.Log10P1(9d), qdouble.One);
        }

        private static void AssertRelative(qdouble actual, qdouble expected) {
            Assert.IsTrue(qdouble.Abs(actual - expected) < qdouble.Abs(expected) * 2e-62,
                $"Expected {expected:e63}, actual {actual:e63}");
        }
    }
}
