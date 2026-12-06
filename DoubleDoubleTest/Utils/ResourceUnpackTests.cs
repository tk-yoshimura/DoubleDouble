using DoubleDouble;
using DoubleDouble.Utils;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;

namespace DoubleDoubleTest.Utils {
    [TestClass]
    public class ResourceUnpackTests {
        private const string key = "coefficients";

        private static readonly (ulong hi, ulong lo) zero = (0UL, 0UL);
        private static readonly (ulong hi, ulong lo) half = (0x3FE8_0000_0000_0000UL, 0UL);
        private static readonly (ulong hi, ulong lo) minus_two = (0xC008_0000_0000_0000UL, 0UL);
        private static readonly (ulong hi, ulong lo) one_with_tail = (0x3FF8_0000_0000_0000UL, 1UL << 40);
        private static readonly ddouble one_plus_tail = ddouble.One + double.ScaleB(1d, -75);

        [TestMethod]
        public void ScalarTableOrderAndPrecisionTest() {
            byte[] resource = WriteResource(3, 0, one_with_tail, minus_two, zero);
            ddouble[] expected = [one_plus_tail, -2d, 0d];

            CollectionAssert.AreEqual(expected, ResourceUnpack.NumTable(resource)[key]);
            Array.Reverse(expected);
            CollectionAssert.AreEqual(expected, ResourceUnpack.NumTable(resource, reverse: true)[key]);
        }

        [TestMethod]
        public void PairTableReversesRowsTest() {
            byte[] resource = WriteResource(2, 0, zero, one_with_tail, minus_two, half);
            (ddouble, ddouble)[] expected = [(0d, one_plus_tail), (-2d, 0.5d)];

            CollectionAssert.AreEqual(expected, ResourceUnpack.NumTableX2(resource)[key]);
            Array.Reverse(expected);
            CollectionAssert.AreEqual(expected, ResourceUnpack.NumTableX2(resource, reverse: true)[key]);
        }

        [TestMethod]
        public void QuadrupleTableReversesRowsTest() {
            byte[] resource = WriteResource(2, 0, one_with_tail, zero, minus_two, half, half, minus_two, zero, one_with_tail);
            (ddouble, ddouble, ddouble, ddouble)[] expected = [(one_plus_tail, 0d, -2d, 0.5d), (0.5d, -2d, 0d, one_plus_tail)];

            CollectionAssert.AreEqual(expected, ResourceUnpack.NumTableX4(resource)[key]);
            Array.Reverse(expected);
            CollectionAssert.AreEqual(expected, ResourceUnpack.NumTableX4(resource, reverse: true)[key]);
        }

        [TestMethod]
        public void TableReadersRejectNonzeroTerminatorTest() {
            byte[] resource = WriteResource(0, 1);

            Assert.ThrowsExactly<IOException>(() => ResourceUnpack.NumTable(resource));
            Assert.ThrowsExactly<IOException>(() => ResourceUnpack.NumTableX2(resource));
            Assert.ThrowsExactly<IOException>(() => ResourceUnpack.NumTableX4(resource));
        }

        [TestMethod]
        public void TableReadersRejectTruncatedRowTest() {
            byte[] resource = WriteResource(1, 0);

            Assert.ThrowsExactly<EndOfStreamException>(() => ResourceUnpack.NumTable(resource));
            Assert.ThrowsExactly<EndOfStreamException>(() => ResourceUnpack.NumTableX2(resource));
            Assert.ThrowsExactly<EndOfStreamException>(() => ResourceUnpack.NumTableX4(resource));
        }

        private static byte[] WriteResource(uint row_count, uint terminator, params (ulong hi, ulong lo)[] values) {
            using MemoryStream stream = new();
            using BinaryWriter writer = new(stream);
            writer.Write(key);
            writer.Write(row_count);
            foreach (var (hi, lo) in values) {
                writer.Write(hi);
                writer.Write(lo);
            }
            writer.Write(terminator);
            writer.Flush();

            return stream.ToArray();
        }
    }
}
