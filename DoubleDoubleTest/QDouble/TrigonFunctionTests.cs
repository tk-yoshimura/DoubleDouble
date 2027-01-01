using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Globalization;
using System.Numerics;

namespace DoubleDoubleTest.QDouble {
    [TestClass]
    public class TrigonFunctionTests {
        [TestMethod]
        public void PiPrecisionTest() {
            foreach (var (x, sin, cos, tan) in new[] {
                ((qdouble)"0.1",
                    "3.0901699437494742410229341718281905886015458990288143106772431135263023140945e-1",
                    "9.5105651629515357211643933337938214340569863412575022244730564443015317008519e-1",
                    "3.2491969623290632615587141221513446495490347152147510030780471913667290096074e-1"),
                ((qdouble)"-0.375",
                    "-9.2387953251128675612818318939678828682241662586364248611509773128053500750110e-1",
                    "3.8268343236508977172845998403039886676134456248562704143380063562754603396008e-1",
                    "-2.4142135623730950488016887242096980785696718753769480731766797379907324784621e0"),
                ((qdouble)"0.49999237060546875",
                    "9.9999999971275670684941397221864177608908945791828525271070970796456493836407e-1",
                    "2.3968449808418218729186577165021820094761474895673032759838708599113797332567e-5",
                    "4.1721513393892327629254560462696028873473264015328709584963693032702874711732e4"),
            }) {
                AssertRelative(sin, qdouble.SinPi(x));
                AssertRelative(cos, qdouble.CosPi(x));
                AssertRelative(tan, qdouble.TanPi(x));
            }
        }

        [TestMethod]
        public void RadianPrecisionTest() {
            foreach (var (x, sin, cos, tan) in new[] {
                ((qdouble)"0.75",
                    "6.8163876002333416673324195277989393533838239465922990921362526215110038888700e-1",
                    "7.3168886887382088631183875300008454384054127605077248250768322022075008250156e-1",
                    "9.3159645994407246116520275657393642818869133997221899708237607584734408726064e-1"),
                ((qdouble)"-2.25",
                    "-7.7807319688792124141096667558775732080446074291022141745252780204264223919099e-1",
                    "-6.2817362272273908891338905739640330678881528119223328813441509559869752067818e-1",
                    "1.2386276162240964752865733584831158189878116798408958920630100579429897639684e0"),
                ((qdouble)"1.57080078125",
                    "9.9999999999007891486599891736831365983720606681937732376452115993446676574572e-1",
                    "-4.4544551033660376688729417721146207611357827709818245257812247736828477901744e-6",
                    "-2.2449434931658026559012104338516908609303191234197642994297598980687640463768e5"),
                ((qdouble)double.ScaleB(1d, 900),
                    "9.9746385083460310963006332952798866341597933902743376384976746721868550357162e-1",
                    "7.1174899214573092335866529376035207009910734331131946284917629212349254561717e-2",
                    "1.4014264324105596227042248311336065375547503705495771137929005599068403089742e1"),
                ((qdouble)double.MaxValue,
                    "4.9619547891840617905026711970747057507646999567918317226047330086988887416232e-3",
                    "-9.9998768942655993746487006630693439514061351446892348484414929778965871105662e-1",
                    "-4.9620158744448949005008843361632304185565326147182168463500612770654192376539e-3"),
            }) {
                AssertRelative(sin, qdouble.Sin(x));
                AssertRelative(cos, qdouble.Cos(x));
                AssertRelative(tan, qdouble.Tan(x));
            }

            Assert.IsTrue(qdouble.Abs(qdouble.Sin(qdouble.Pi)) < 2e-62);
            Assert.IsTrue(qdouble.Abs(qdouble.Cos(qdouble.Pi) + 1d) < 2e-62);
        }

        [TestMethod]
        public void HyperbolicPrecisionTest() {
            foreach (var (x, sinh, cosh, tanh) in new[] {
                (0.125d,
                    "1.2532577524111545698205754229137156817174915337726544207125535843535714133436e-1",
                    "1.0078226778257108598469496855204223043937539783679161838415646776434664365456e0",
                    "1.2435300177159620805464727580589270767591879251533875041466999087225624828432e-1"),
                (18.25d,
                    "4.2154534615632521726037750000331247021549381122995611655609967714715366577739e7",
                    "4.2154534615632533587157901344161080120638854668054679861550295644689971828052e7",
                    "9.9999999999999971862765751077068613541481329215848436583323464145969726528995e-1"),
            }) {
                AssertRelative(sinh, qdouble.Sinh(x));
                AssertRelative(cosh, qdouble.Cosh(x));
                AssertRelative(tanh, qdouble.Tanh(x));
                Assert.AreEqual(-qdouble.Sinh(x), qdouble.Sinh(-x));
                Assert.AreEqual(qdouble.Cosh(x), qdouble.Cosh(-x));
                Assert.AreEqual(-qdouble.Tanh(x), qdouble.Tanh(-x));
            }

            AssertRelative("9.9999999999999999999999999999998543741964335671233140605256624499938484698349e-1", qdouble.Tanh(37d));
        }

        [TestMethod]
        public void HyperbolicRangeTest() {
            qdouble expected = "1.4342530302495123030347795601215930451088304822241257469408568564354529023334e308";
            AssertRelative(expected, qdouble.Sinh(710.25d));
            AssertRelative(-expected, qdouble.Sinh(-710.25d));
            AssertRelative(expected, qdouble.Cosh(710.25d));
            Assert.IsTrue(qdouble.IsPositiveInfinity(qdouble.Sinh(710.5d)));
            Assert.IsTrue(qdouble.IsPositiveInfinity(qdouble.Cosh(710.5d)));

            Assert.AreEqual((qdouble)double.Epsilon, qdouble.Sinh(double.Epsilon));
            Assert.AreEqual((qdouble)(-double.Epsilon), qdouble.Tanh(-double.Epsilon));
            Assert.AreEqual((qdouble)double.Epsilon, 1d - qdouble.Tanh(372.75d));
            Assert.AreEqual(qdouble.One, qdouble.Tanh(373d));
        }

        [TestMethod]
        public void HyperbolicSpecialValuesTest() {
            Assert.IsTrue(qdouble.IsNaN(qdouble.Sinh(qdouble.NaN)));
            Assert.IsTrue(qdouble.IsNaN(qdouble.Cosh(qdouble.NaN)));
            Assert.IsTrue(qdouble.IsNaN(qdouble.Tanh(qdouble.NaN)));

            Assert.IsTrue(qdouble.IsPlusZero(qdouble.Sinh(qdouble.PlusZero)));
            Assert.IsTrue(qdouble.IsMinusZero(qdouble.Sinh(qdouble.MinusZero)));
            Assert.AreEqual(qdouble.One, qdouble.Cosh(qdouble.PlusZero));
            Assert.AreEqual(qdouble.One, qdouble.Cosh(qdouble.MinusZero));
            Assert.IsTrue(qdouble.IsPlusZero(qdouble.Tanh(qdouble.PlusZero)));
            Assert.IsTrue(qdouble.IsMinusZero(qdouble.Tanh(qdouble.MinusZero)));

            Assert.AreEqual(qdouble.PositiveInfinity, qdouble.Sinh(qdouble.PositiveInfinity));
            Assert.AreEqual(qdouble.NegativeInfinity, qdouble.Sinh(qdouble.NegativeInfinity));
            Assert.AreEqual(qdouble.PositiveInfinity, qdouble.Cosh(qdouble.PositiveInfinity));
            Assert.AreEqual(qdouble.PositiveInfinity, qdouble.Cosh(qdouble.NegativeInfinity));
            Assert.AreEqual(qdouble.One, qdouble.Tanh(qdouble.PositiveInfinity));
            Assert.AreEqual(qdouble.MinusOne, qdouble.Tanh(qdouble.NegativeInfinity));
        }

        [TestMethod]
        public void InverseTrigPrecisionTest() {
            foreach (var (x, asin, acos, atan) in new[] {
                (0.0625d,
                    "6.2540761796491390800601636896380760041331164053928383318862491973566390683e-2",
                    "1.5082555649984052284307200547433706820572535356336245271686098041803418124e0",
                    "6.2418809995957348473979112985505113606273887797499194607527816898690267216e-2"),
                (-0.875d,
                    "-1.0654358165107393122600068176523294975941972334938765232196247386727580821e0",
                    "2.6362321433056359314913285092920809396927819331814294337070970348266662853e0",
                    "-7.1882999962162450541701415152590465395141912001831708554277968286112000910e-1"),
            }) {
                AssertRelative(asin, qdouble.Asin(x));
                AssertRelative(acos, qdouble.Acos(x));
                AssertRelative(atan, qdouble.Atan(x));
            }

            AssertRelative("2.4497866312686415417208248121127581091414409838118406712737591466735511958e-1", qdouble.Atan(0.25d));
            AssertRelative("1.2722973952087173412961937498224804940684343058664604656945736374448560011e0", qdouble.Atan(3.25d));
            qdouble angle = "2.5702551737561664357146629918086572512260222785131214866390281792427354491e0";
            AssertRelative(qdouble.Pi - angle, qdouble.Atan2(2.25d, 3.5d));
            AssertRelative(angle, qdouble.Atan2(2.25d, -3.5d));
            AssertRelative(-angle, qdouble.Atan2(-2.25d, -3.5d));
            AssertRelative(angle - qdouble.Pi, qdouble.Atan2(-2.25d, 3.5d));
        }

        [TestMethod]
        public void InverseTrigSpecialValuesTest() {
            qdouble half_pi = qdouble.Ldexp(qdouble.Pi, -1);
            Assert.AreEqual(half_pi, qdouble.Asin(1d));
            Assert.AreEqual(-half_pi, qdouble.Asin(-1d));
            Assert.IsTrue(qdouble.IsPlusZero(qdouble.Acos(1d)));
            Assert.AreEqual(qdouble.Pi, qdouble.Acos(-1d));
            Assert.IsTrue(qdouble.IsMinusZero(qdouble.Asin(qdouble.MinusZero)));
            Assert.IsTrue(qdouble.IsMinusZero(qdouble.Atan(qdouble.MinusZero)));
            Assert.AreEqual(half_pi, qdouble.Atan(qdouble.PositiveInfinity));
            Assert.AreEqual(-half_pi, qdouble.Atan(qdouble.NegativeInfinity));
            Assert.IsTrue(qdouble.IsNaN(qdouble.Atan(qdouble.NaN)));

            Assert.IsTrue(qdouble.IsPlusZero(qdouble.Atan2(qdouble.PlusZero, qdouble.PlusZero)));
            Assert.IsTrue(qdouble.IsMinusZero(qdouble.Atan2(qdouble.MinusZero, qdouble.PlusZero)));
            Assert.AreEqual(qdouble.Pi, qdouble.Atan2(qdouble.PlusZero, qdouble.MinusZero));
            Assert.AreEqual(-qdouble.Pi, qdouble.Atan2(qdouble.MinusZero, qdouble.MinusZero));
            Assert.AreEqual(half_pi, qdouble.Atan2(1d, qdouble.MinusZero));
            Assert.AreEqual(-half_pi, qdouble.Atan2(-1d, qdouble.PlusZero));
            foreach (qdouble x in new[] { qdouble.NaN, qdouble.PositiveInfinity, qdouble.NegativeInfinity }) {
                Assert.IsTrue(qdouble.IsNaN(qdouble.Atan2(x, 1d)));
                Assert.IsTrue(qdouble.IsNaN(qdouble.Atan2(1d, x)));
            }
        }

        [TestMethod]
        public void PiQuadrantsTest() {
            Assert.AreEqual(qdouble.One, qdouble.SinPi(0.5d));
            Assert.AreEqual(qdouble.MinusOne, qdouble.CosPi(1d));
            Assert.AreEqual(qdouble.MinusOne, qdouble.SinPi(1.5d));
            Assert.AreEqual(qdouble.One, qdouble.CosPi(2d));
            Assert.IsTrue(qdouble.IsPlusZero(qdouble.SinPi(1d)));
            Assert.IsTrue(qdouble.IsMinusZero(qdouble.SinPi(-1d)));
            Assert.IsTrue(qdouble.IsPlusZero(qdouble.CosPi(-1.5d)));
            Assert.IsTrue(qdouble.IsPlusZero(qdouble.TanPi(1d)));
            Assert.IsTrue(qdouble.IsMinusZero(qdouble.TanPi(-1d)));
            Assert.IsTrue(qdouble.IsPositiveInfinity(qdouble.TanPi(1.5d)));
            Assert.IsTrue(qdouble.IsNegativeInfinity(qdouble.TanPi(-1.5d)));

            qdouble huge = new qdouble(double.ScaleB(1d, 950), 0.25d);
            qdouble quarter = qdouble.ScaleB(qdouble.Sqrt2, -1);
            Assert.AreEqual(quarter, qdouble.SinPi(huge));
            Assert.AreEqual(quarter, qdouble.CosPi(-huge));
            Assert.AreEqual(qdouble.MinusOne, qdouble.TanPi(-huge));
            Assert.AreEqual(qdouble.One, qdouble.CosPi(double.MaxValue));
            Assert.IsTrue(qdouble.IsPlusZero(qdouble.SinPi(double.MaxValue)));
        }

        [TestMethod]
        public void NearQuadrantsTest() {
            double delta = double.ScaleB(1d, -160);
            qdouble near_pi = new qdouble(1d, -delta);
            qdouble below_pole = new qdouble(0.5d, -delta), above_pole = new qdouble(0.5d, delta);
            qdouble small = qdouble.Pi * delta, large = 1d / small;

            AssertRelative(small, qdouble.SinPi(near_pi));
            AssertRelative(small, qdouble.CosPi(below_pole));
            AssertRelative(-small, qdouble.CosPi(above_pole));
            AssertRelative(large, qdouble.TanPi(below_pole));
            AssertRelative(-large, qdouble.TanPi(above_pole));
            Assert.AreEqual((qdouble)(3d * double.Epsilon), qdouble.SinPi(double.Epsilon));
            Assert.AreEqual((qdouble)(-double.Epsilon), qdouble.Sin(-double.Epsilon));
            Assert.AreEqual((qdouble)double.Epsilon, qdouble.Tan(double.Epsilon));
        }

        [TestMethod]
        public void SinPiHalfRoundsSubnormalCorrectionTest() {
            // Multiplication by pi/2 is sufficient on either side of the zero table point.
            Assert.IsTrue(qdouble.IsPlusZero(qdouble.SinPiHalf(qdouble.Zero)));
            Assert.AreEqual((qdouble)(2d * double.Epsilon), qdouble.SinPiHalf(double.Epsilon));
            Assert.AreEqual((qdouble)(-2d * double.Epsilon), qdouble.SinPiHalf(-double.Epsilon));
            Assert.AreEqual((qdouble)(3d * double.Epsilon), qdouble.SinPiHalf(2d * double.Epsilon));
        }

        [TestMethod]
        public void SpecialValuesTest() {
            foreach (Func<qdouble, qdouble> fn in new Func<qdouble, qdouble>[] {
                qdouble.SinPi, qdouble.CosPi, qdouble.TanPi, qdouble.Sin, qdouble.Cos, qdouble.Tan,
            }) {
                Assert.IsTrue(qdouble.IsNaN(fn(qdouble.NaN)));
                Assert.IsTrue(qdouble.IsNaN(fn(qdouble.PositiveInfinity)));
                Assert.IsTrue(qdouble.IsNaN(fn(qdouble.NegativeInfinity)));
            }

            Assert.IsTrue(qdouble.IsMinusZero(qdouble.SinPi(qdouble.MinusZero)));
            Assert.IsTrue(qdouble.IsMinusZero(qdouble.TanPi(qdouble.MinusZero)));
            Assert.IsTrue(qdouble.IsMinusZero(qdouble.Sin(qdouble.MinusZero)));
            Assert.IsTrue(qdouble.IsMinusZero(qdouble.Tan(qdouble.MinusZero)));
            Assert.AreEqual(qdouble.One, qdouble.CosPi(qdouble.MinusZero));
            Assert.AreEqual(qdouble.One, qdouble.Cos(qdouble.MinusZero));
        }

        [TestMethod]
        public void PiFunctionBranchesTest() {
            for (int i = -64; i <= 64; i++) {
                AssertTrig(double.ScaleB(i, -4), pi_scaled: true);
            }

            double offset = double.ScaleB(1d, -160);
            foreach (double boundary in new[] { double.ScaleB(1d, -12), 0.25d, 0.5d, 0.75d, 1d, 1.25d, 1.5d, 1.75d, 2d, 4d }) {
                AssertBothSigns(new qdouble(boundary, -offset), pi_scaled: true);
                AssertBothSigns(new qdouble(boundary, offset), pi_scaled: true);
            }

            foreach (qdouble x in new qdouble[] { double.Epsilon, new qdouble(double.ScaleB(1d, 950), 0.25d), double.MaxValue, qdouble.MaxValue }) {
                AssertBothSigns(x, pi_scaled: true);
            }
            AssertSpecialArguments(pi_scaled: true);
        }

        [TestMethod]
        public void PiFunctionsReduceLargeArgumentsWithExtendedLowComponentsTest() {
            double head = double.ScaleB(1d, 105);
            ddouble offset = new ddouble(double.ScaleB(1d, -160), double.ScaleB(1d, -220));
            ddouble phase = new ddouble(head, -0.375d);
            qdouble extended = new qdouble(phase, offset);

            Assert.IsFalse(ddouble.IsZero(extended.Lo));
            foreach ((qdouble x, qdouble reduced) in new[] {
                ((qdouble)phase, (qdouble)(-0.375d)),
                (extended, new qdouble(-0.375d, offset)),
            }) {
                AssertRelative(qdouble.SinPi(reduced), qdouble.SinPi(x));
                AssertRelative(qdouble.CosPi(reduced), qdouble.CosPi(x));
                AssertRelative(qdouble.TanPi(reduced), qdouble.TanPi(x));
            }
        }

        [TestMethod]
        public void RadianFunctionBranchesTest() {
            for (int i = -64; i <= 64; i++) {
                AssertTrig(double.ScaleB(i, -4), pi_scaled: false);
            }

            double tiny_threshold = double.ScaleB(1d, -106);
            foreach (qdouble x in new qdouble[] {
                double.Epsilon, double.ScaleB(1d, -107), double.BitDecrement(tiny_threshold), tiny_threshold, double.BitIncrement(tiny_threshold),
                double.BitDecrement(0.75d), double.BitIncrement(0.75d),
                double.ScaleB(1d, 900), new qdouble(double.ScaleB(1d, 900), 0.125d), double.MaxValue, qdouble.MaxValue,
            }) {
                AssertBothSigns(x, pi_scaled: false);
            }

            double offset = double.ScaleB(1d, -160);
            for (int i = 1; i <= 8; i++) {
                qdouble boundary = qdouble.ScaleB(qdouble.Pi * (double)i, -2);
                AssertBothSigns(boundary - offset, pi_scaled: false);
                AssertBothSigns(boundary, pi_scaled: false);
                AssertBothSigns(boundary + offset, pi_scaled: false);
            }
            AssertSpecialArguments(pi_scaled: false);
        }

        [TestMethod]
        public void RadianReductionCarriesBetweenProductWordsTest() {
            // This significand requires a carry when multiplying the fixed-point reciprocal.
            double significand = BitConverter.UInt64BitsToDouble(0x3FF7D467E1BB985AuL);
            foreach (int exponent in new[] { 0, 512 }) {
                double x = double.ScaleB(significand, exponent);
                AssertBothSigns(double.BitDecrement(x), pi_scaled: false);
                AssertBothSigns(x, pi_scaled: false);
                AssertBothSigns(double.BitIncrement(x), pi_scaled: false);
            }
        }

        [TestMethod]
        public void RadianReductionAcrossWordBoundaryTest() {
            // The shift is a multiple of 64 at exponent 948.
            for (int exponent = 947; exponent <= 949; exponent++) {
                ddouble hi = new(double.ScaleB(1.125d, exponent), -double.ScaleB(1d, exponent - 55));
                ddouble lo = new(0.125d, -double.ScaleB(1d, -60));
                AssertBothSigns(new qdouble(hi, lo), pi_scaled: false);
            }
        }

        // Fixed-point pi from the Chudnovsky series, with 480 fractional decimal digits.
        private const string reference_pi_digits =
            "31415926535897932384626433832795028841971693993751058209749445923078164062862089" +
            "98628034825342117067982148086513282306647093844609550582231725359408128481117450" +
            "28410270193852110555964462294895493038196442881097566593344612847564823378678316" +
            "52712019091456485669234603486104543266482133936072602491412737245870066063155881" +
            "74881520920962829254091715364367892590360011330530548820466521384146951941511609" +
            "43305727036575959195309218611738193261179310511854807446237996274956735188575272" +
            "4";
        private static readonly BigInteger reference_pi = BigInteger.Parse(reference_pi_digits, CultureInfo.InvariantCulture);
        private static readonly BigInteger reference_scale = BigInteger.Pow(10, reference_pi_digits.Length - 1);
        private static readonly BigInteger reference_scale_squared = reference_scale * reference_scale;
        private static readonly BigInteger binary_scale = BigInteger.One << 1074;

        private static void AssertSpecialArguments(bool pi_scaled) {
            foreach (qdouble x in new[] { qdouble.MinusZero, qdouble.NaN, qdouble.PositiveInfinity, qdouble.NegativeInfinity }) {
                AssertTrig(x, pi_scaled);
            }
        }

        private static void AssertBothSigns(qdouble x, bool pi_scaled) {
            AssertTrig(x, pi_scaled);
            AssertTrig(-x, pi_scaled);
        }

        private static void AssertTrig(qdouble x, bool pi_scaled) {
            (qdouble sin, qdouble cos, qdouble tan) = pi_scaled
                ? (qdouble.SinPi(x), qdouble.CosPi(x), qdouble.TanPi(x))
                : (qdouble.Sin(x), qdouble.Cos(x), qdouble.Tan(x));
            string unit = pi_scaled ? "pi" : "radian";
            if (!qdouble.IsFinite(x)) {
                Assert.IsTrue(qdouble.IsNaN(sin) && qdouble.IsNaN(cos) && qdouble.IsNaN(tan), $"{unit} input {x}");
                return;
            }

            BigInteger units = BinaryUnits(x.Hi.Hi) + BinaryUnits(x.Hi.Lo) + BinaryUnits(x.Lo.Hi) + BinaryUnits(x.Lo.Lo);
            BigInteger half_turn = binary_scale >> 1;
            if (units.IsZero || (pi_scaled && (units % half_turn).IsZero)) {
                int quadrant = (int)((BigInteger.Abs(units) / half_turn) & 3);
                double signed_zero = qdouble.IsNegative(x) ? -0d : 0d;
                double expected_sin = quadrant switch { 1 => qdouble.IsNegative(x) ? -1d : 1d, 3 => qdouble.IsNegative(x) ? 1d : -1d, _ => signed_zero };
                double expected_cos = quadrant switch { 0 => 1d, 2 => -1d, _ => 0d };
                double expected_tan = (quadrant & 1) == 0 ? signed_zero : double.CopySign(double.PositiveInfinity, signed_zero);
                AssertExact(expected_sin, sin, "sin");
                AssertExact(expected_cos, cos, "cos");
                AssertExact(expected_tan, tan, "tan");
                return;
            }

            BigInteger period = reference_pi << 1;
            BigInteger angle = pi_scaled
                ? (units % (binary_scale << 1)) * reference_pi / binary_scale
                : (units * reference_scale / binary_scale) % period;
            if (BigInteger.Abs(angle) > reference_pi) {
                angle -= angle.Sign * period;
            }

            BigInteger square = angle * angle;
            BigInteger sin_reference = SumTaylor(angle, square, 2);
            BigInteger cos_reference = SumTaylor(reference_scale, square, 1);
            AssertReference(sin_reference, sin, "sin");
            AssertReference(cos_reference, cos, "cos");
            AssertReference(sin_reference * reference_scale / cos_reference, tan, "tan");

            void AssertExact(double expected, qdouble actual, string function) {
                Assert.AreEqual((qdouble)expected, actual, $"{function}, {unit} input {x}");
                if (expected == 0d) {
                    Assert.AreEqual(double.IsNegative(expected), qdouble.IsNegative(actual), $"{function}, {unit} input {x}");
                }
            }

            void AssertReference(BigInteger reference, qdouble actual, string function) {
                qdouble expected = qdouble.Parse(reference.ToString(CultureInfo.InvariantCulture) + "e-" + (reference_pi_digits.Length - 1));
                if (qdouble.IsInfinity(expected)) {
                    Assert.AreEqual(expected, actual, $"{function}, {unit} input {x}");
                }
                else {
                    Assert.IsTrue(qdouble.Abs(expected - actual) <= qdouble.Abs(expected) * 2e-62,
                        $"{function}, {unit} input {x:e63}, expected {expected:e63}, actual {actual:e63}");
                }
            }
        }

        private static BigInteger SumTaylor(BigInteger term, BigInteger square, int order) {
            BigInteger sum = BigInteger.Zero;
            while (!term.IsZero) {
                sum += term;
                term = -term * square / (reference_scale_squared * order * (order + 1));
                order += 2;
            }

            return sum;
        }

        private static BigInteger BinaryUnits(double x) {
            ulong bits = BitConverter.DoubleToUInt64Bits(x);
            int exponent = (int)((bits >> 52) & 0x7FFuL);
            BigInteger significand = bits & ((1uL << 52) - 1);
            if (exponent > 0) {
                significand = (significand + (1uL << 52)) << (exponent - 1);
            }

            return (bits >> 63) == 0 ? significand : -significand;
        }

        private static void AssertRelative(qdouble expected, qdouble actual) {
            Assert.IsTrue(qdouble.Abs(expected - actual) < qdouble.Abs(expected) * 2e-62,
                $"Expected {expected:e63}, actual {actual:e63}");
        }
    }
}
