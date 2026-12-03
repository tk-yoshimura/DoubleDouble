using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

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

        private static void AssertRelative(qdouble expected, qdouble actual) {
            Assert.IsTrue(qdouble.Abs(expected - actual) < qdouble.Abs(expected) * 2e-62,
                $"Expected {expected:e63}, actual {actual:e63}");
        }
    }
}
