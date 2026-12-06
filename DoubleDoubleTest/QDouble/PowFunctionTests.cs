using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace DoubleDoubleTest.QDouble {
    [TestClass]
    public class PowFunctionTests {
        [TestMethod]
        public void SquareCubeTest() {
            Assert.AreEqual((qdouble)4d, qdouble.Square(-2d));
            Assert.AreEqual((qdouble)(-8d), qdouble.Cube(-2d));
            Assert.IsTrue(qdouble.IsPositive(qdouble.Square(-0d)));
            Assert.IsTrue(qdouble.IsNegative(qdouble.Cube(-0d)));
        }

        [TestMethod]
        public void Pow2PrecisionTest() {
            foreach (var (input, expected) in new[] {
                ("0.375000476837158203125",
                    "1.29683998328032670950312041053458077744776677735362571704508518637600640612764e0"),
                ("0.9999997615814208984375",
                    "1.99999966948169551587771761894629656010033976273259540547006510014119675426263e0"),
                ("-3.375",
                    "9.63881765879963014757682413806709275816758288557545256742412399211799749841114e-2"),
                ("1023.9999",
                    "1.79756853258795737544668442208193560535169791321627909252133323957127506426238e308"),
            }) {
                AssertRelative(qdouble.Pow2(input), expected);
            }
        }

        [TestMethod]
        public void Pow10PrecisionTest() {
            foreach (var (input, expected) in new[] {
                ("0.125",
                    "1.33352143216332402567593171529533109241566796476437099332954998716275894318019e0"),
                ("-17.125",
                    "7.49894209332455827302184275615136438441867918164971014620419005429827525167160e-18"),
                ("308.25",
                    "1.77827941003892280122542119519268484473579052640225535801183072277630188153949e308"),
                ("-250.5",
                    "3.16227766016837933199889354443271853371955513932521682685750485279259443863923e-251"),
            }) {
                AssertRelative(qdouble.Pow10(input), expected);
            }
        }

        [TestMethod]
        public void ExpPrecisionTest() {
            foreach (var (input, expected) in new[] {
                ("0.625",
                    "1.86824595743222240650183562018810445311497228372255408621476637598482591265212e0"),
                ("-64.75",
                    "7.57586621616956908271705680447395867090738369344477330834774737856723890410488e-29"),
                ("709.75",
                    "1.73983687326416055769825271167383039386476848748305484259749248372578548271591e308"),
                ("-702.5",
                    "8.09331535526608019666102527126618827050188083683538101751573627257933072851070e-306"),
            }) {
                AssertRelative(qdouble.Exp(input), expected);
            }
        }

        [TestMethod]
        public void IntegerPowersTest() {
            Assert.AreEqual((qdouble)1d, qdouble.Pow2(0d));
            Assert.AreEqual((qdouble)double.ScaleB(1d, 1023), qdouble.Pow2(1023d));
            Assert.AreEqual((qdouble)double.Epsilon, qdouble.Pow2(-1074d));
            Assert.AreEqual((qdouble)10d, qdouble.Pow10(1d));
            Assert.AreEqual(qdouble.Parse("1e64"), qdouble.Pow10(64d));
            Assert.AreEqual(qdouble.E, qdouble.Exp(1d));
            AssertRelative(qdouble.Exp(-1d), qdouble.RcpE);
        }

        [TestMethod]
        public void PowNearZeroTest() {
            double tiny = double.ScaleB(1d, -220);
            // The leading 1 occupies one component before the offset is recovered.
            const double offset_tolerance = 2e-46;
            foreach (double x in new[] { -tiny, tiny }) {
                AssertRelative(qdouble.Pow2(x) - 1d, x * qdouble.Ln2, offset_tolerance);
                AssertRelative(qdouble.Pow10(x) - 1d, x * (qdouble.Ln2 * qdouble.Lb10), offset_tolerance);
                AssertRelative(qdouble.Exp(x) - 1d, x, offset_tolerance);
            }
        }

        [TestMethod]
        public void PowRangeTest() {
            Assert.AreEqual((qdouble)0d, qdouble.Pow2(-1075d));
            Assert.AreEqual((qdouble)double.Epsilon, qdouble.Pow2(new qdouble(-1075d, double.ScaleB(1d, -220))));
            Assert.AreEqual((qdouble)(2d * double.Epsilon), qdouble.Pow10(-323d));
            Assert.AreEqual((qdouble)0d, qdouble.Pow10(-324d));
            Assert.AreEqual((qdouble)double.Epsilon, qdouble.Exp(-745d));
            Assert.AreEqual((qdouble)0d, qdouble.Exp(-746d));

            Assert.IsTrue(ddouble.IsPositiveInfinity(qdouble.Pow2(1024d).Hi));
            Assert.IsTrue(ddouble.IsPositiveInfinity(qdouble.Pow10(308.5d).Hi));
            Assert.IsTrue(ddouble.IsPositiveInfinity(qdouble.Exp(710d).Hi));
        }

        [TestMethod]
        public void IntegerPowerOverflowAndUnderflowSignsTest() {
            Assert.IsTrue(qdouble.IsPositiveInfinity(qdouble.Pow(-4d, 514L)));
            Assert.IsTrue(qdouble.IsNegativeInfinity(qdouble.Pow(-4d, 513L)));
            Assert.IsTrue(qdouble.IsPlusZero(qdouble.Pow(-4d, -538L)));
            Assert.IsTrue(qdouble.IsMinusZero(qdouble.Pow(-4d, -539L)));
        }

        [TestMethod]
        public void PowSpecialValuesTest() {
            foreach (Func<qdouble, qdouble> power in new Func<qdouble, qdouble>[] { qdouble.Pow2, qdouble.Pow10, qdouble.Exp }) {
                Assert.AreEqual((qdouble)1d, power(0d));
                Assert.AreEqual((qdouble)1d, power(-0d));
                Assert.IsTrue(ddouble.IsNaN(power(double.NaN).Hi));
                Assert.IsTrue(ddouble.IsPositiveInfinity(power(double.PositiveInfinity).Hi));
                Assert.IsTrue(ddouble.IsPlusZero(power(double.NegativeInfinity).Hi));
            }
        }

        // High-precision references from an independently evaluated exponential series.
        [TestMethod]
        public void Pow2RepresentativeValuesTest() {
            foreach (var (input, expected) in new[] {
                ((qdouble)0.5d,
                    "1.4142135623730950488016887242096980785696718753769480731766797379907324784621"),
                ((qdouble)double.BitDecrement(0.125d + double.ScaleB(1d, -21)),
                    "1.0905080930981138128124239371893747770415151917895985089459451411425185101674"),
                ((qdouble)double.BitIncrement(0.125d + double.ScaleB(1d, -21)),
                    "1.0905080930981138547723378200146451709250270919573676010365325386849407116128"),
                ((qdouble)(-0.625d),
                    "6.4841977732550483296687705889622557991767257471248275640389526131450731282367e-1"),
                ((qdouble)"0.1234567890123456789012345678901234567890123456789012345678901234",
                    "1.0893418703580050489709759415256012737289233358447638581343393457747632264737"),
                ((qdouble)700.375d,
                    "6.8215522999677799245889742666953114251306507375057135173853191612360019818711e210"),
                ((qdouble)(-1022.5d),
                    "1.5733648139913586552292353549281517940561239139572353948535489696614609566131e-308"),
                ((qdouble)(-1074.5d),
                    "3.4935716852565660400325672328495403152895358055590411147174311638196296949956e-324"),
            }) {
                AssertRelative(qdouble.Pow2(input), expected);
            }
        }

        [TestMethod]
        public void Pow10RepresentativeValuesTest() {
            foreach (var (input, expected) in new[] {
                ((qdouble)(-0.625d),
                    "2.3713737056616552616517527574788898385679366504255279462749517507473902726643e-1"),
                ((qdouble)(-1.125d),
                    "7.4989420933245582730218427561513643844186791816497101462041900542982752516716e-2"),
                ((qdouble)2.75d,
                    "5.6234132519034908039495103977648123146825104309869166408168942373588356864306e2"),
                ((qdouble)15.125d,
                    "1.3335214321633240256759317152953310924156679647643709933295499871627589431801e15"),
                ((qdouble)"0.1234567890123456789012345678901234567890123456789012345678901234",
                    "1.3287913398290713332579975396330221014528638024196469510960526357911908863418"),
                ((qdouble)308.125d,
                    "1.3335214321633240256759317152953310924156679647643709933295499871627589431801e308"),
                ((qdouble)(-307.75d),
                    "1.7782794100389228012254211951926848447357905264022553580118307227763018815394e-308"),
                ((qdouble)(-323.5d),
                    "3.1622776601683793319988935444327185337195551393252168268575048527925944386392e-324"),
            }) {
                AssertRelative(qdouble.Pow10(input), expected);
            }
        }

        [TestMethod]
        public void ExpRepresentativeValuesTest() {
            foreach (var (input, expected) in new[] {
                ((qdouble)(-0.25d),
                    "7.7880078307140486824517026697832064729677229042614147424131736626824561205351e-1"),
                ((qdouble)(-1.375d),
                    "2.5283959580474647781098749981932527796853388863228008846608569191341246241829e-1"),
                ((qdouble)2.5d,
                    "1.2182493960703473438070175951167966183182767790063161311560398341838185126143e1"),
                ((qdouble)64.25d,
                    "8.0060898965993246679665640304338027836854318473145920472298684154785989914621e27"),
                ((qdouble)"0.1234567890123456789012345678901234567890123456789012345678901234",
                    "1.1314011145262015186693402804085413836477421445383706912280767863790150650344"),
                ((qdouble)709.5d,
                    "1.3549863193146328308766322740536033382989669101158216946510933550982090743553e308"),
                ((qdouble)(-708.5d),
                    "2.0061323053313058203806368532167081711195535722993981245907036427855994602871e-308"),
                ((qdouble)(-744.5d),
                    "4.653269682705126982567783882161392896346578060076117188414649484196101365568e-324"),
            }) {
                AssertRelative(qdouble.Exp(input), expected);
            }
        }

        [TestMethod]
        public void PowRepresentativeValuesTest() {
            // References from integer powers and independently evaluated logarithmic and exponential series.
            foreach (var (input, exponent, expected) in new (qdouble, qdouble, string)[] {
                (2.5d, 3d,
                    "1.5625e1"),
                (3.25d, -2d,
                    "9.4674556213017751479289940828402366863905325443786982248520710059171597633136e-2"),
                (0.375d, 0.625d,
                    "5.4171335479545025876069682133938570874926512574230916552455090160798513877203e-1"),
                (81d, 0.25d,
                    "3"),
                ("0.1234567890123456789012345678901234567890123456789012345678901234", 0.6875d,
                    "2.3736492631744574099991443099017040711444006143754266314156679288653296808991e-1"),
                (-2.5d, 3d,
                    "-1.5625e1"),
                (-2.5d, -3d,
                    "-6.4e-2"),
                (-2.5d, 4d,
                    "3.90625e1"),
                (1.5d, 700.375d,
                    "2.1375464508575713430499806786807790267505368185569175047971732777214813212992e123"),
                (1d + double.ScaleB(1d, -10), 2049d,
                    "7.3890572722436554354625993393835304390828583520312833021528139668074339311015"),
            }) {
                AssertRelative(qdouble.Pow(input, exponent), expected);
            }
        }

        [TestMethod]
        public void PowIntegerValuesTest() {
            foreach (var (input, exponent, expected) in new (double, long, double)[] {
                (2.5d, 0, 1d),
                (2.5d, 1, 2.5d),
                (2.5d, 3, 15.625d),
                (-2.5d, 3, -15.625d),
                (-2.5d, 4, 39.0625d),
                (8d, -3, 1d / 512d),
                (-8d, -3, -1d / 512d),
                (-8d, -4, 1d / 4096d),
                (2d, 1023, double.ScaleB(1d, 1023)),
                (2d, 1024, double.PositiveInfinity),
                (2d, -1024, double.ScaleB(1d, -1024)),
                (2d, -1074, double.Epsilon),
                (2d, -1075, 0d),
                (0.5d, -1023, double.ScaleB(1d, 1023)),
                (0.5d, -1024, double.PositiveInfinity),
                (2d, long.MinValue, 0d),
                (-1d, long.MinValue, 1d),
                (-1d, long.MaxValue, -1d),
            }) {
                Assert.AreEqual((qdouble)expected, qdouble.Pow(input, exponent), $"Pow({input}, {exponent}L)");
                Assert.AreEqual((qdouble)expected, qdouble.Pow(input, (qdouble)(ddouble)exponent), $"Pow({input}, {exponent})");
            }

            Assert.AreEqual(qdouble.MaxValue, qdouble.Pow(qdouble.MaxValue, 1L));
            AssertRelative(qdouble.Pow(3.25d, -2L), "9.4674556213017751479289940828402366863905325443786982248520710059171597633136e-2");
            Assert.AreEqual((qdouble)double.ScaleB(1d, 537), qdouble.Pow(double.Epsilon, -0.5d));
        }

        [TestMethod]
        public void PowNearOneWithLargeExponentTest() {
            qdouble exponent = double.ScaleB(1d, 1023);
            // The logarithms differ from ±2^-1074 by less than 2^-2148.
            AssertRelative(qdouble.Pow(new qdouble(1d, double.Epsilon), exponent),
                "1.0000000000000004440892098500627147770658198628183983250740438610547415625733310");
            AssertRelative(qdouble.Pow(new qdouble(1d, -double.Epsilon), exponent),
                "0.9999999999999995559107901499374824381604853901329546070672768387438305295881241");
        }

        [TestMethod]
        public void PowSpecialCasesTest() {
            foreach (var (input, exponent, expected) in new (double, double, double)[] {
                (-2d, 0.5d, double.NaN),
                (-2d, -0.5d, double.NaN),
                (double.NaN, 0d, double.NaN),
                (1d, double.NaN, double.NaN),
                (-0d, -3d, double.NegativeInfinity),
                (-0d, -2d, double.PositiveInfinity),
                (0d, -0.5d, double.PositiveInfinity),
                (-0d, 3d, -0d),
                (-0d, 2d, 0d),
                (-0d, 0.5d, 0d),
                (0d, -0d, 1d),
                (double.NegativeInfinity, 3d, double.NegativeInfinity),
                (double.NegativeInfinity, 0.5d, double.PositiveInfinity),
                (double.NegativeInfinity, -3d, -0d),
                (double.PositiveInfinity, -0.5d, 0d),
                (double.PositiveInfinity, 0d, 1d),
                (2d, double.PositiveInfinity, double.PositiveInfinity),
                (2d, double.NegativeInfinity, 0d),
                (0.5d, double.PositiveInfinity, 0d),
                (0.5d, double.NegativeInfinity, double.PositiveInfinity),
                (-1d, double.PositiveInfinity, 1d),
                (-1d, double.NegativeInfinity, 1d),
            }) {
                qdouble actual = qdouble.Pow(input, exponent);
                string message = $"Pow({input}, {exponent})";
                if (double.IsNaN(expected)) {
                    Assert.IsTrue(qdouble.IsNaN(actual), message);
                }
                else if (expected == 0d) {
                    Assert.IsTrue(qdouble.IsZero(actual), message);
                    Assert.AreEqual(double.IsNegative(expected), qdouble.IsNegative(actual), message);
                }
                else {
                    Assert.AreEqual((qdouble)expected, actual, message);
                }
            }

            Assert.AreEqual(qdouble.MinusOne, qdouble.Pow(-1d, qdouble.Parse("9007199254740993")));
            Assert.IsTrue(qdouble.IsNaN(qdouble.Pow(-2d, new qdouble(3d, double.ScaleB(1d, -110)))));
            Assert.IsTrue(qdouble.IsPositiveInfinity(qdouble.Pow(3d, qdouble.MaxValue)));
            Assert.IsTrue(qdouble.IsPlusZero(qdouble.Pow(3d, qdouble.MinValue)));
        }

        [TestMethod]
        public void ExponentialMinusOnePrecisionTest() {
            // References from the exponential series with the constant term removed.
            foreach (var (input, expected_pow2, expected_exp) in new[] {
                (-0.25d,
                    "-0.15910358474628545696887452376678510495996573764321548918677391402507524504",
                    "-0.22119921692859513175482973302167935270322770957385852575868263373175438794"),
                (-double.BitDecrement(0.25d),
                    "-0.15910358474628544079112151499208639130126067919614017818278743635116214201",
                    "-0.22119921692859511013876570897229095332984738333851982078570498406656867380"),
                (-0.125d,
                    "-0.08299595679532876825645840520585557196134483356316025020833793064676116887",
                    "-0.11750309741540459713510785677094926377799517500934925822969068079189070478"),
                (0.125d,
                    "0.09050773266525765920701065576070797899270271854006712178566764768330053084",
                    "0.13314845306682631682900722781179387256550313174518162591282003607882357788"),
                (double.BitDecrement(0.25d),
                    "0.18920711500272104383870225682915288382071625416417687727221043713496757291",
                    "0.28402541668774144843455602279640441565584631496733632205459624019709024671"),
                (0.25d,
                    "0.18920711500272106671749997056047591529297209246381741301900222471946666822",
                    "0.28402541668774148407342056806243645833628086528146308921750729687220776586"),
            }) {
                AssertRelative(qdouble.Pow2m1(input), expected_pow2);
                AssertRelative(qdouble.Expm1(input), expected_exp);
            }

            double tiny = double.ScaleB(1d, -220);
            foreach (double x in new[] { -tiny, tiny }) {
                AssertRelative(qdouble.Pow2m1(x), x * qdouble.Ln2);
                AssertRelative(qdouble.Expm1(x), x);
            }
        }

        [TestMethod]
        public void ExponentialMinusOneSpecialValuesTest() {
            foreach (Func<qdouble, qdouble> exp_minus_one in new Func<qdouble, qdouble>[] { qdouble.Pow2m1, qdouble.Expm1 }) {
                Assert.IsTrue(qdouble.IsPlusZero(exp_minus_one(0d)));
                Assert.IsTrue(qdouble.IsMinusZero(exp_minus_one(-0d)));
                Assert.IsTrue(qdouble.IsNaN(exp_minus_one(qdouble.NaN)));
                Assert.IsTrue(qdouble.IsPositiveInfinity(exp_minus_one(qdouble.PositiveInfinity)));
                Assert.AreEqual(qdouble.MinusOne, exp_minus_one(qdouble.NegativeInfinity));
                Assert.AreEqual((qdouble)double.Epsilon, exp_minus_one(double.Epsilon));
                Assert.AreEqual((qdouble)(-double.Epsilon), exp_minus_one(-double.Epsilon));
            }

            Assert.AreEqual(qdouble.Pow2m1(0.125d), qdouble.Exp2M1(0.125d));
            Assert.AreEqual(qdouble.Expm1(0.125d), qdouble.ExpM1(0.125d));
        }

        [TestMethod]
        public void Exp10M1Test() {
            qdouble ln10 = "2.30258509299404568401799145468436420760110148862877297603332790096757261";
            double tiny = double.ScaleB(1d, -220);

            // The quadratic term is smaller than quad-double relative precision at this input.
            AssertRelative(qdouble.Exp10M1(tiny), tiny * ln10);
            AssertRelative(qdouble.Exp10M1(-tiny), -tiny * ln10);
            Assert.AreEqual((qdouble)9d, qdouble.Exp10M1(1d));
            Assert.IsTrue(qdouble.IsMinusZero(qdouble.Exp10M1(qdouble.MinusZero)));
        }

        [TestMethod]
        public void Pow1pPrecisionTest() {
            // References from independently evaluated logarithmic and exponential series.
            foreach (var (input, exponent, expected) in new[] {
                (-0.03125d, 3.75d,
                    "0.88775664792235768657135418774280382222673410238306336637418558675514895249"),
                (0.015625d, -11.25d,
                    "0.83994228441962309505934534332134190299462997967568255115105327705490153878"),
                (0.0625d, 4.375d,
                    "1.30373434611642957260593288671311415368844718938674320205533660613127433582"),
                (0.125d, -0.75d,
                    "0.91545206395871900259123433564489368004564121962462403493208953183255780001"),
            }) {
                AssertRelative(qdouble.Pow1p(input, exponent), expected);
            }

            qdouble large_exponent = double.ScaleB(1d, 1023);
            AssertRelative(qdouble.Pow1p(double.Epsilon, large_exponent),
                "1.00000000000000044408920985006271477706581986281839832507404386105474156257");
            AssertRelative(qdouble.Pow1p(-double.Epsilon, large_exponent),
                "0.99999999999999955591079014993748243816048539013295460706727683874383052958");
            // sqrt(2^1024 - 2^970 + 1 - 2^-1074), evaluated with an integer square root.
            AssertRelative(qdouble.Pow1p(qdouble.MaxValue, 0.5d),
                "1.34078079299425967274325981588551130017258200081167491331573413863167195978689e154");
            Assert.AreEqual(1d + qdouble.Pi, qdouble.Pow1p(qdouble.Pi, 1d));
            Assert.AreEqual(new qdouble(1d, double.Epsilon), qdouble.Pow1p(double.Epsilon, 1d));
        }

        [TestMethod]
        public void Pow1pSpecialValuesTest() {
            Assert.AreEqual(qdouble.One, qdouble.Pow1p(0d, double.PositiveInfinity));
            Assert.AreEqual(qdouble.One, qdouble.Pow1p(0.0625d, 0d));
            Assert.AreEqual(qdouble.One, qdouble.Pow1p(-2d, double.NegativeInfinity));
            Assert.AreEqual((qdouble)(-0.125d), qdouble.Pow1p(-1.5d, 3d));
            Assert.IsTrue(qdouble.IsZero(qdouble.Pow1p(-1d, 2d)));
            Assert.IsTrue(qdouble.IsPositiveInfinity(qdouble.Pow1p(-1d, -2d)));
            Assert.IsTrue(qdouble.IsPositiveInfinity(qdouble.Pow1p(double.Epsilon, double.PositiveInfinity)));
            Assert.IsTrue(qdouble.IsPlusZero(qdouble.Pow1p(-double.Epsilon, double.PositiveInfinity)));
            Assert.IsTrue(qdouble.IsNaN(qdouble.Pow1p(-1.5d, 0.5d)));
            Assert.IsTrue(qdouble.IsNaN(qdouble.Pow1p(qdouble.NaN, 0d)));
            Assert.IsTrue(qdouble.IsNaN(qdouble.Pow1p(0d, qdouble.NaN)));
        }

        private static void AssertRelative(qdouble actual, qdouble expected, double tolerance = 2e-62) {
            Assert.IsTrue(qdouble.Abs(actual - expected) <= qdouble.Abs(expected) * tolerance,
                $"Expected {expected:e63}, actual {actual:e63}");
        }
    }
}
