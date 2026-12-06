using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace DoubleDoubleTest.QDouble {
    [TestClass]
    public class RootFunctionTests {
        [TestMethod]
        public void SqrtTest() {
            AssertRelative(qdouble.Sqrt(2d), qdouble.Sqrt2);
            AssertRelative(qdouble.Sqrt(qdouble.Ldexp(1d, 1023)), qdouble.Ldexp(qdouble.Sqrt2, 511));
            Assert.AreEqual((qdouble)double.ScaleB(1d, -537), qdouble.Sqrt(double.Epsilon));

            Assert.IsTrue(ddouble.IsPlusZero(qdouble.Sqrt(0d).Hi));
            Assert.IsTrue(ddouble.IsMinusZero(qdouble.Sqrt(-0d).Hi));
            Assert.IsTrue(ddouble.IsPositiveInfinity(qdouble.Sqrt(double.PositiveInfinity).Hi));
            Assert.IsTrue(ddouble.IsNaN(qdouble.Sqrt(double.NegativeInfinity).Hi));
            Assert.IsTrue(ddouble.IsNaN(qdouble.Sqrt(-1d).Hi));
            Assert.IsTrue(ddouble.IsNaN(qdouble.Sqrt(double.NaN).Hi));
        }

        [TestMethod]
        public void CbrtTest() {
            qdouble expected = "1.259921049894873164767210607278228350570251464701507980081975112155299676513959";
            AssertRelative(qdouble.Cbrt(2d), expected);
            AssertRelative(qdouble.Cbrt(-2d), 0d - expected);
            Assert.AreEqual((qdouble)double.ScaleB(1d, 341), qdouble.Cbrt(qdouble.Ldexp(1d, 1023)));
            Assert.AreEqual((qdouble)double.ScaleB(1d, -358), qdouble.Cbrt(double.Epsilon));

            Assert.IsTrue(ddouble.IsPlusZero(qdouble.Cbrt(0d).Hi));
            Assert.IsTrue(ddouble.IsMinusZero(qdouble.Cbrt(-0d).Hi));
            Assert.IsTrue(ddouble.IsPositiveInfinity(qdouble.Cbrt(double.PositiveInfinity).Hi));
            Assert.IsTrue(ddouble.IsNegativeInfinity(qdouble.Cbrt(double.NegativeInfinity).Hi));
            Assert.IsTrue(ddouble.IsNaN(qdouble.Cbrt(double.NaN).Hi));
        }

        [TestMethod]
        public void RootNTest() {
            foreach (var (input, n, expected) in new[] {
                ("7.25", 5,
                    "1.486166957730399739024835288985045890019967439741698484361102490354511820907900"),
                ("7.25", -5,
                    "0.672871910385593731281713580022391888286546284189186160363401690569974464296270"),
                ("0.0235", 17,
                    "0.802011254079496967245052098409443830898504564181581463289381716796565345118007"),
                ("2", 256,
                    "1.002711275050202485430745588450362040473004423832759704621301274974685260438760"),
                ("2", 257,
                    "1.002700711108811021552945199612097649428387183771820110521811395175494302109765"),
                ("0.0235", 1009,
                    "0.996289601438014618228128809072067463139201232398289859036405119900330077227298"),
                ("2", 2147483647,
                    "1.000000000322771808595667268407085056469787921373784971094410884920072574352005"),
                ("2", -2147483648,
                    "0.999999999677228191658816707807941718273741041868880112443673806175630383600978"),
            }) {
                AssertRelative(qdouble.RootN(input, n), expected, $"{input}, {n}");
                if ((n & 1) != 0) {
                    AssertRelative(qdouble.RootN("-" + input, n), 0d - (qdouble)expected, $"-{input}, {n}");
                }
            }

            Assert.AreEqual((qdouble)(-2d), qdouble.RootN(-32d, 5));
            Assert.AreEqual((qdouble)0.5d, qdouble.RootN(256d, -8));
            Assert.AreEqual((qdouble)double.ScaleB(1d, 200), qdouble.RootN(qdouble.Ldexp(1d, 1000), 5));
            Assert.AreEqual((qdouble)double.ScaleB(1d, -214), qdouble.RootN(double.ScaleB(1d, -1070), 5));
        }

        [TestMethod]
        public void RootNSpecialValuesTest() {
            Assert.IsTrue(ddouble.IsNaN(qdouble.RootN(1d, 0).Hi));
            Assert.IsTrue(ddouble.IsNaN(qdouble.RootN(-1d, 258).Hi));
            Assert.IsTrue(ddouble.IsNaN(qdouble.RootN(-1d, int.MinValue).Hi));
            Assert.IsTrue(ddouble.IsNaN(qdouble.RootN(double.NaN, -5).Hi));
            Assert.IsTrue(ddouble.IsNaN(qdouble.RootN(double.NegativeInfinity, -6).Hi));
            Assert.IsTrue(ddouble.IsPlusZero(qdouble.RootN(0d, 5).Hi));
            Assert.IsTrue(ddouble.IsMinusZero(qdouble.RootN(-0d, 4).Hi));
            Assert.IsTrue(ddouble.IsPositiveInfinity(qdouble.RootN(0d, -5).Hi));
            Assert.IsTrue(ddouble.IsNegativeInfinity(qdouble.RootN(-0d, -5).Hi));
            Assert.IsTrue(ddouble.IsPositiveInfinity(qdouble.RootN(double.PositiveInfinity, 7).Hi));
            Assert.IsTrue(ddouble.IsNegativeInfinity(qdouble.RootN(double.NegativeInfinity, 7).Hi));
            Assert.IsTrue(ddouble.IsPlusZero(qdouble.RootN(double.PositiveInfinity, -7).Hi));
            Assert.IsTrue(ddouble.IsMinusZero(qdouble.RootN(double.NegativeInfinity, -7).Hi));
        }

        [TestMethod]
        public void RootNearOneTest() {
            double offset = double.ScaleB(1d, -160);
            qdouble x = new qdouble(1d, offset);

            Assert.IsTrue(qdouble.Abs((qdouble.Sqrt(x) - 1d) / (offset * 0.5d) - 1d) < 1e-45);
            Assert.IsTrue(qdouble.Abs((qdouble.Cbrt(x) - 1d) / ((qdouble)offset / 3d) - 1d) < 1e-45);
            Assert.IsTrue(qdouble.Abs((qdouble.RootN(x, 5) - 1d) / ((qdouble)offset / 5d) - 1d) < 1e-45);
        }

        [TestMethod]
        public void HypotWithZeroTest() {
            qdouble negative = new qdouble(-3d, -double.ScaleB(1d, -160));
            qdouble magnitude = new qdouble(3d, double.ScaleB(1d, -160));

            Assert.AreEqual(magnitude, qdouble.Hypot(qdouble.Zero, negative));
            Assert.AreEqual(magnitude, qdouble.Hypot(negative, qdouble.MinusZero));
            Assert.IsTrue(qdouble.IsPlusZero(qdouble.Hypot(qdouble.MinusZero, qdouble.MinusZero)));
        }

        [TestMethod]
        public void HypotWithNonFiniteInputsTest() {
            Assert.IsTrue(qdouble.IsNaN(qdouble.Hypot(qdouble.NaN, 3d)));
            Assert.IsTrue(qdouble.IsNaN(qdouble.Hypot(3d, qdouble.NaN)));
            Assert.IsTrue(qdouble.IsPositiveInfinity(qdouble.Hypot(qdouble.NaN, qdouble.NegativeInfinity)));
            Assert.IsTrue(qdouble.IsPositiveInfinity(qdouble.Hypot(qdouble.NegativeInfinity, qdouble.NaN)));
        }

        [TestMethod]
        [DataRow(-1074)]
        [DataRow(-1022)]
        [DataRow(0)]
        [DataRow(1021)]
        public void HypotScalesFiniteNonzeroInputsTest(int exponent) {
            qdouble x = double.ScaleB(-3d, exponent), y = double.ScaleB(4d, exponent);

            // The 3-4-5 identity holds even when directly squaring the inputs would underflow or overflow.
            // Scale back before comparing so the relative tolerance stays representable.
            AssertRelative(qdouble.ScaleB(qdouble.Hypot(x, y), -exponent), 5d);
            AssertRelative(qdouble.ScaleB(qdouble.Hypot(y, x), -exponent), 5d);
        }

        // Reference values were rounded independently from integer roots of scaled rationals.
        [TestMethod]
        public void SqrtRepresentativeValuesTest() {
            foreach (var (x, expected) in new[] {
                ((qdouble)0.125d,
                    "3.535533905932737622004221810524245196424179688442370182941699344976831196155e-1"),
                ((qdouble)0.75d,
                    "8.660254037844386467637231707529361834714026269051903140279034897259665084544e-1"),
                ((qdouble)1.5625d,
                    "1.25"),
                ((qdouble)10d,
                    "3.162277660168379331998893544432718533719555139325216826857504852792594438639"),
                ((qdouble)"1.2345678901234567890123456789012345678901234567890123456789012345",
                    "1.111111106111111099361111058186110810815484200098410575452608562826496505015"),
                ((qdouble)(3d * double.Epsilon),
                    "3.849931087076416271226002900599264042372553501296667371606182098995599374234e-162"),
                ((qdouble)double.MaxValue,
                    "1.34078079299425963552911713195043695469727618480058862029334370399776985359e154"),
            }) {
                AssertRelative(qdouble.Sqrt(x), expected, $"{x:e8}");
            }
        }

        [TestMethod]
        public void CbrtRepresentativeValuesTest() {
            foreach (var (x, expected) in new[] {
                ((qdouble)0.125d,
                    "0.5"),
                ((qdouble)0.25d,
                    "6.299605249474365823836053036391141752851257323507539900409875560776498382569e-1"),
                ((qdouble)0.75d,
                    "9.085602964160698294456058781636302512141052315706098357406671489656548697296e-1"),
                ((qdouble)10d,
                    "2.154434690031883721759293566519350495259344942192108582489235506346411106648"),
                ((qdouble)"1.2345678901234567890123456789012345678901234567890123456789012345",
                    "1.072765979676846216737769098676715179054168120705997449137130628347636140311"),
                ((qdouble)(2d * double.Epsilon),
                    "2.145877292813310168423583855581762645531016134995901052186161837928628585586e-108"),
                ((qdouble)double.MaxValue,
                    "5.64380309412236197350837137747364482257472632363418978861759334111575429956e102"),
            }) {
                qdouble root = expected;
                AssertRelative(qdouble.Cbrt(x), root, $"{x:e8}");
                AssertRelative(qdouble.Cbrt(-x), -root, $"{-x:e8}");
            }
        }

        [TestMethod]
        public void RootNRepresentativeValuesTest() {
            foreach (var (x, n, expected) in new[] {
                ((qdouble)(-1.375d), 1,
                    "-1.375"),
                ((qdouble)(-1.375d), -1,
                    "-7.272727272727272727272727272727272727272727272727272727272727272727272727272e-1"),
                ((qdouble)5.5d, 2,
                    "2.345207879911714777282815056772233140294114176705868576802850945508512316376"),
                ((qdouble)(-0.625d), 3,
                    "-8.54987973338348494676554436271930054934027555271527462191430853722147960252e-1"),
                ((qdouble)10d, 4,
                    "1.778279410038922801225421195192684844735790526402255358011830722776301881539"),
                ((qdouble)0.625d, 6,
                    "9.246555971486618837037408213544753431832255386442422831171451001215980619213e-1"),
                ((qdouble)17d, 8,
                    "1.424971292647304778631307330549510068986805451751183116110410288021488160945"),
                ((qdouble)(-5.5d), 9,
                    "-1.208544151579630849099333511844793023041807692250674871949268214050118747559"),
                ((qdouble)3.25d, 7,
                    "1.183385366084672654848568625242585397134574100944581254738211743113751229581"),
                ((qdouble)(-3.25d), -7,
                    "-8.450332652909016875509212236192477468776191282317683262166561656252380855203e-1"),
                ((qdouble)0.375d, 16,
                    "9.405393155348406990490918384311257931771511825616298117322056982423595330269e-1"),
                ((qdouble)(3d * double.Epsilon), 13,
                    "1.468901798017600306501636036344494176737053400972022403990313886948391839896e-25"),
                ((qdouble)double.MaxValue, -17,
                    "7.368340262743125032600459324702236693074441738975461432656191868679153113417e-19"),
            }) {
                AssertRelative(qdouble.RootN(x, n), expected, $"{x:e8}, {n}");
            }
        }

        private static void AssertRelative(qdouble actual, qdouble expected, string message = "") {
            Assert.IsTrue(qdouble.Abs(actual - expected) < qdouble.Abs(expected) * 2e-62,
                $"{message} expected {expected:e63}, actual {actual:e63}");
        }
    }
}
