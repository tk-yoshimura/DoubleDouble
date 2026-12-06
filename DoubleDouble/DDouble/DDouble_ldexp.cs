using System.Runtime.CompilerServices;

using System.Numerics;

namespace DoubleDouble {
    public partial struct ddouble {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ddouble Ldexp(ddouble x, int n) {
            if (n < 0 && x.lo != 0d && IsFinite(x) && (long)ILogB(x) + n <= -1022) {
                if ((long)ILogB(x) + n < -1076) {
                    return CopySign(Zero, x);
                }

                return BinaryRounding.ScaleToSubnormal(x.BinaryUnits(), n);
            }

            return new ddouble(x, n);
        }

        public static ddouble Ldexp(ddouble x, long n) => Ldexp(x, (int)long.Clamp(n, int.MinValue, int.MaxValue));

        public static ddouble ScaleB(ddouble x, int n) => Ldexp(x, n);

        public static ddouble ScaleB(ddouble x, long n) => Ldexp(x, n);

        internal BigInteger BinaryUnits() => BinaryRounding.Units(hi) + BinaryRounding.Units(lo);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int ILogB(ddouble x) => double.ILogB(x.hi);
    }
}
