using System.Diagnostics;
using System.Numerics;

namespace DoubleDouble {
    public partial class qdouble {
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static readonly qdouble
            Pi = CreateConstant(1, 0xC90FDAA22168C234uL, 0xC4C6628B80DC1CD1uL, 0x29024E088A67CC74uL, 0x020BBEA63B139B22uL),
            RcpPi = CreateConstant(-2, 0xA2F9836E4E441529uL, 0xFC2757D1F534DDC0uL, 0xDB6295993C439041uL, 0xFE5163ABDEBBC561uL),
            E = CreateConstant(1, 0xADF85458A2BB4A9AuL, 0xAFDC5620273D3CF1uL, 0xD8B9C583CE2D3695uL, 0xA9E13641146433FBuL),
            RcpE = CreateConstant(-2, 0xBC5AB1B16779BE35uL, 0x75BD8F0520A9F21BuL, 0xB5300B556AD8EE66uL, 0x604973A14A0FB5DBuL),
            EulerGamma = CreateConstant(-1, 0x93C467E37DB0C7A4uL, 0xD1BE3F810152CB56uL, 0xA1CECC3AF65CC019uL, 0x0C03DF34709AFFBDuL),
            Ln2 = CreateConstant(-1, 0xB17217F7D1CF79ABuL, 0xC9E3B39803F2F6AFuL, 0x40F343267298B62DuL, 0x8A0D175B8BAAFA2BuL),
            LbE = CreateConstant(0, 0xB8AA3B295C17F0BBuL, 0xBE87FED0691D3E88uL, 0xEB577AA8DD695A58uL, 0x8B25166CD1A13247uL),
            Lg2 = CreateConstant(-2, 0x9A209A84FBCFF798uL, 0x8F8959AC0B7C9178uL, 0x26AD30C543D1F349uL, 0x8A5E6F26B7CC63CBuL),
            Lb10 = CreateConstant(1, 0xD49A784BCD1B8AFEuL, 0x492BF6FF4DAFDB4CuL, 0xD96C55FE37B3AD4EuL, 0x91B6AC8082E7859DuL),
            Sqrt2 = CreateConstant(0, 0xB504F333F9DE6484uL, 0x597D89B3754ABE9FuL, 0x1D6F60BA893BA84CuL, 0xED17AC8583339915uL),
            Point5 = CreateConstant(-1, 0x8000000000000000uL, 0x0000000000000000uL, 0x0000000000000000uL, 0x0000000000000000uL);

        private static qdouble CreateConstant(int exponent, ulong b0, ulong b1, ulong b2, ulong b3) {
            const int word_bits = IntegerSplitter.UInt64Bits;
            BigInteger mantissa = ((BigInteger)b0 << (3 * word_bits)) | ((BigInteger)b1 << (2 * word_bits))
                                | ((BigInteger)b2 << word_bits) | b3;
            return FromRational(mantissa, BigInteger.One, exponent: exponent - (4 * word_bits - 1));
        }
    }
}
