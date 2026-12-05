using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Linq;

namespace DoubleDoubleTest.QDouble {
    [TestClass]
    public class EnumTests {
        [TestMethod]
        public void EnumStatsTest() {
            qdouble offset = qdouble.Ldexp(1d, -150);
            qdouble higher = qdouble.One + offset;
            qdouble[] values = [qdouble.One, higher, qdouble.One, higher];

            Assert.AreEqual(4d + 2d * offset, values.Sum());
            Assert.AreEqual(1d + offset / 2d, values.Average());
            Assert.AreEqual(qdouble.One, values.Min());
            Assert.AreEqual(higher, values.Max());
            Assert.AreEqual(0, values.MinIndex());
            Assert.AreEqual(1, values.MaxIndex());
        }

        [TestMethod]
        public void AverageEnumeratesOnceTest() {
            int enumerations = 0;

            Assert.AreEqual((qdouble)2d, Values().Average());
            Assert.AreEqual(1, enumerations);

            IEnumerable<qdouble> Values() {
                enumerations++;
                yield return 1d;
                yield return 3d;
            }
        }

        [TestMethod]
        public void EmptyAndNaNTest() {
            qdouble[] empty = [];
            Assert.AreEqual(qdouble.Zero, empty.Sum());

            foreach (qdouble[] values in new[] { empty, new qdouble[] { 1d, qdouble.NaN, 2d } }) {
                Assert.IsTrue(qdouble.IsNaN(values.Average()));
                Assert.IsTrue(qdouble.IsNaN(values.Min()));
                Assert.IsTrue(qdouble.IsNaN(values.Max()));
                Assert.AreEqual(-1, values.MinIndex());
                Assert.AreEqual(-1, values.MaxIndex());
            }
        }
    }
}
