using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace DoubleDouble {
    public partial struct ddouble {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ddouble operator +(ddouble v) {
            return v;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ddouble operator -(ddouble v) {
            return new ddouble((-v.hi, -v.lo));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ddouble operator +(ddouble a, double b) {
            if (IsInfinity(a) || double.IsInfinity(b)) {
                return a.hi + b;
            }

            (double hi, double lo) = TwoSum(a.hi, b);
            lo += a.lo;

            return new ddouble(hi, lo);
        }

        public static ddouble operator +(ddouble a, int b) {
            return a + (double)b;
        }

        public static ddouble operator +(ddouble a, uint b) {
            return a + (double)b;
        }

        public static ddouble operator +(ddouble a, long b) {
            return a + (ddouble)b;
        }

        public static ddouble operator +(ddouble a, ulong b) {
            return a + (ddouble)b;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ddouble operator +(double a, ddouble b) {
            if (double.IsInfinity(a) || IsInfinity(b)) {
                return a + b.hi;
            }

            (double hi, double lo) = TwoSum(a, b.hi);
            lo += b.lo;

            return new ddouble(hi, lo);
        }

        public static ddouble operator +(int a, ddouble b) {
            return (double)a + b;
        }

        public static ddouble operator +(uint a, ddouble b) {
            return (double)a + b;
        }

        public static ddouble operator +(long a, ddouble b) {
            return (ddouble)a + b;
        }

        public static ddouble operator +(ulong a, ddouble b) {
            return (ddouble)a + b;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ddouble operator +(ddouble a, ddouble b) {
            if (IsInfinity(a) || IsInfinity(b)) {
                return a.hi + b.hi;
            }

            (double hi, double lo) = TwoSum(a.hi, b.hi);
            lo += a.lo + b.lo;

            return new ddouble(hi, lo);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ddouble operator -(ddouble a, double b) {
            if (IsInfinity(a) || double.IsInfinity(b)) {
                return a.hi - b;
            }

            (double hi, double lo) = TwoSum(a.hi, -b);
            lo += a.lo;

            return new ddouble(hi, lo);
        }

        public static ddouble operator -(ddouble a, int b) {
            return a - (double)b;
        }

        public static ddouble operator -(ddouble a, uint b) {
            return a - (double)b;
        }

        public static ddouble operator -(ddouble a, long b) {
            return a - (ddouble)b;
        }

        public static ddouble operator -(ddouble a, ulong b) {
            return a - (ddouble)b;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ddouble operator -(double a, ddouble b) {
            if (double.IsInfinity(a) || IsInfinity(b)) {
                return a - b.hi;
            }

            (double hi, double lo) = TwoSum(a, -b.hi);
            lo -= b.lo;

            return new ddouble(hi, lo);
        }

        public static ddouble operator -(int a, ddouble b) {
            return (double)a - b;
        }

        public static ddouble operator -(uint a, ddouble b) {
            return (double)a - b;
        }

        public static ddouble operator -(long a, ddouble b) {
            return (ddouble)a - b;
        }

        public static ddouble operator -(ulong a, ddouble b) {
            return (ddouble)a - b;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ddouble operator -(ddouble a, ddouble b) {
            if (IsInfinity(a) || IsInfinity(b)) {
                return a.hi - b.hi;
            }

            (double hi, double lo) = TwoSum(a.hi, -b.hi);
            lo += a.lo - b.lo;

            return new ddouble(hi, lo);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ddouble operator *(ddouble a, double b) {
            if (IsInfinity(a) || double.IsInfinity(b) || IsZero(a) || b == 0d) {
                return a.hi * b;
            }

            ddouble y = Multiply(a.hi, b);
            y = MultiplyAdd(y, a.lo, b);

            if (IsZero(y)) { // special case of fused multiply-add
                return a.hi * b;
            }

            return y;
        }

        public static ddouble operator *(ddouble a, int b) {
            uint abs_b = UIntUtil.Abs(b);
            if (UIntUtil.IsPower2(abs_b)) {
                int exp = UIntUtil.Power2(abs_b);
                return (b >= 0) ? Ldexp(a, exp) : -Ldexp(a, exp);
            }

            return a * (double)b;
        }

        public static ddouble operator *(ddouble a, uint b) {
            if (UIntUtil.IsPower2(b)) {
                int exp = UIntUtil.Power2(b);
                return Ldexp(a, exp);
            }

            return a * (double)b;
        }

        public static ddouble operator *(ddouble a, long b) {
            ulong abs_b = UIntUtil.Abs(b);
            if (UIntUtil.IsPower2(abs_b)) {
                int exp = UIntUtil.Power2(abs_b);
                return (b >= 0) ? Ldexp(a, exp) : -Ldexp(a, exp);
            }

            return a * (ddouble)b;
        }

        public static ddouble operator *(ddouble a, ulong b) {
            if (UIntUtil.IsPower2(b)) {
                int exp = UIntUtil.Power2(b);
                return Ldexp(a, exp);
            }

            return a * (ddouble)b;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ddouble operator *(double a, ddouble b) {
            return b * a;
        }

        public static ddouble operator *(int a, ddouble b) {
            return b * a;
        }

        public static ddouble operator *(uint a, ddouble b) {
            return b * a;
        }

        public static ddouble operator *(long a, ddouble b) {
            return b * a;
        }

        public static ddouble operator *(ulong a, ddouble b) {
            return b * a;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ddouble operator *(ddouble a, ddouble b) {
            if (IsInfinity(a) || IsInfinity(b) || IsZero(a) || IsZero(b)) {
                return a.hi * b.hi;
            }

            ddouble y = Multiply(a.hi, b.hi);
            y = MultiplyAdd(y, a.hi, b.lo);
            y = MultiplyAdd(y, a.lo, b.hi);
            y = MultiplyAdd(y, a.lo, b.lo);

            if (IsZero(y)) { // special case of fused multiply-add
                return a.hi * b.hi;
            }

            return y;
        }

        public static ddouble operator /(ddouble a, double b) {
            if (IsInfinity(a) || double.IsInfinity(b) || IsZero(a) || b == 0d) {
                return a.hi / b;
            }

            double hi = a.hi / b;

            if (double.IsInfinity(hi)) {
                return hi;
            }

            ddouble hirem = a - Multiply(hi, b);

            double lo = hirem.hi / b;
            ddouble lorem = hirem - Multiply(lo, b);

            lo += lorem.hi / b;

            return new ddouble(hi, lo);
        }

        public static ddouble operator /(ddouble a, int b) {
            uint abs_b = UIntUtil.Abs(b);
            if (UIntUtil.IsPower2(abs_b)) {
                int exp = UIntUtil.Power2(abs_b);
                return (b >= 0) ? Ldexp(a, -exp) : -Ldexp(a, -exp);
            }

            return a / (double)b;
        }

        public static ddouble operator /(ddouble a, uint b) {
            if (UIntUtil.IsPower2(b)) {
                int exp = UIntUtil.Power2(b);
                return Ldexp(a, -exp);
            }

            return a / (double)b;
        }

        public static ddouble operator /(ddouble a, long b) {
            ulong abs_b = UIntUtil.Abs(b);
            if (UIntUtil.IsPower2(abs_b)) {
                int exp = UIntUtil.Power2(abs_b);
                return (b >= 0) ? Ldexp(a, -exp) : -Ldexp(a, -exp);
            }

            return a / (ddouble)b;
        }

        public static ddouble operator /(ddouble a, ulong b) {
            if (UIntUtil.IsPower2(b)) {
                int exp = UIntUtil.Power2(b);
                return Ldexp(a, -exp);
            }

            return a / (ddouble)b;
        }

        public static ddouble operator /(double a, ddouble b) {
            if (double.IsInfinity(a) || IsInfinity(b) || a == 0d || IsZero(b)) {
                return a / b.hi;
            }

            double hi = a / b.hi;

            if (double.IsInfinity(hi)) {
                return hi;
            }

            ddouble hirem = a - hi * b;

            double lo = hirem.hi / b.hi;
            ddouble lorem = hirem - lo * b;

            lo += lorem.hi / b.hi;

            return new ddouble(hi, lo);
        }

        public static ddouble operator /(int a, ddouble b) {
            return (double)a / b;
        }

        public static ddouble operator /(uint a, ddouble b) {
            return (double)a / b;
        }

        public static ddouble operator /(long a, ddouble b) {
            return (ddouble)a / b;
        }

        public static ddouble operator /(ulong a, ddouble b) {
            return (ddouble)a / b;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ddouble operator /(ddouble a, ddouble b) {
            if (IsInfinity(a) || IsInfinity(b) || IsZero(a) || IsZero(b)) {
                return a.hi / b.hi;
            }

            double hi = a.hi / b.hi;

            if (double.IsInfinity(hi)) {
                return hi;
            }

            ddouble hirem = a - hi * b;

            double lo = hirem.hi / b.hi;
            ddouble lorem = hirem - lo * b;

            lo += lorem.hi / b.hi;

            return new ddouble(hi, lo);
        }

        public static ddouble operator %(ddouble a, double b) {
            return a % (ddouble)b;
        }

        public static ddouble operator %(ddouble a, int b) {
            return a % (ddouble)b;
        }

        public static ddouble operator %(ddouble a, uint b) {
            return a % (ddouble)b;
        }

        public static ddouble operator %(ddouble a, long b) {
            return a % (ddouble)b;
        }

        public static ddouble operator %(ddouble a, ulong b) {
            return a % (ddouble)b;
        }

        public static ddouble operator %(double a, ddouble b) {
            return (ddouble)a % b;
        }

        public static ddouble operator %(int a, ddouble b) {
            return (ddouble)a % b;
        }

        public static ddouble operator %(uint a, ddouble b) {
            return (ddouble)a % b;
        }

        public static ddouble operator %(long a, ddouble b) {
            return (ddouble)a % b;
        }

        public static ddouble operator %(ulong a, ddouble b) {
            return (ddouble)a % b;
        }

        public static ddouble operator %(ddouble a, ddouble b) {
            if (IsInfinity(a) || IsInfinity(b) || IsZero(b)) {
                return a.hi % b.hi;
            }

            ddouble abs_a = Abs(a), abs_b = Abs(b);

            ddouble abs_y = abs_a - Truncate(abs_a / abs_b) * abs_b;
            if (IsNegative(abs_y) || abs_y >= abs_b) {
                abs_y = 0d;
            }

            ddouble y = IsPositive(a) ? abs_y : -abs_y;

            return y;
        }

        // return x % 2^mod_exp
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static ddouble FastModPower2(ddouble x, int mod_exp, double mod) {
            Debug.Assert(IsFinite(x));
            Debug.Assert(mod == double.ScaleB(1d, mod_exp));

            if (double.Abs(x.hi) >= mod) {
                double hi = x.hi % mod;
                double lo = double.Abs(x.lo) >= mod ? x.lo % mod : x.lo;

                // A nonzero high remainder dominates the low component. When it vanishes,
                // an opposing low remainder needs a full period to keep the dividend's sign.
                if (hi == 0d && lo != 0d && double.IsNegative(lo) != double.IsNegative(x.hi)) {
                    hi = double.CopySign(mod, x.hi);
                }

                return new(hi, lo);
            }

            return x;
        }

        // Assumes finite inputs and an exponent gap of at most FloatSplitter.MantissaBits + 16 between hi and a nonzero lo.
        public static ddouble FusedMultiplyAdd(ddouble a, ddouble b, ddouble c) {
            if (IsZero(a) || IsZero(b)) {
                return c;
            }

            int b_exp = ILogB(b);
            int exp = int.Max(ILogB(a) + b_exp, ILogB(c));
            ddouble x = Ldexp(a, b_exp - exp), y = Ldexp(b, -b_exp), z = Ldexp(c, -exp);

            return Ldexp(AddProduct(Multiply(x, y), z), exp);
        }

        internal static ddouble FusedMultiplyAdd(ddouble a, double b, ddouble c) {
            if (IsZero(a) || b == 0d) {
                return c;
            }

            int b_exp = double.ILogB(b);
            int exp = int.Max(ILogB(a) + b_exp, ILogB(c));
            ddouble x = Ldexp(a, b_exp - exp), z = Ldexp(c, -exp);
            double y = double.ScaleB(b, -b_exp);
            return Ldexp(AddProduct(Multiply(x, y), z), exp);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static ddouble AddProduct((ddouble hi, ddouble lo) product, ddouble addend) {
            (ddouble hi, ddouble correction) = product;
            (double sum, double error) = TwoSum(hi.hi, addend.hi);
            ddouble tail = (ddouble)hi.lo + addend.lo + error + correction;
            return sum + tail;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static ddouble MultiplyAdd(ddouble v, double a, double b) {
            double hi = double.FusedMultiplyAdd(a, b, v.hi);
            double lo = v.lo + double.FusedMultiplyAdd(a, b, v.hi - hi);

            return new ddouble(hi, lo);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static ddouble Multiply(double a, double b) {
            double hi = a * b;
            double lo = double.FusedMultiplyAdd(a, b, -hi);

            return new ddouble((hi, lo));
        }

        internal static (ddouble hi, ddouble lo) Multiply(ddouble a, double b) {
            ddouble hi = Multiply(a.hi, b);
            if (!IsFinite(hi) || IsZero(hi)) {
                return (hi.hi, Zero);
            }

            return TwoSum(hi, Multiply(a.lo, b));
        }

        internal static (ddouble hi, ddouble lo) Multiply(ddouble a, ddouble b) {
            ddouble hi = Multiply(a.hi, b.hi);
            if (!IsFinite(hi) || IsZero(hi)) {
                return (hi.hi, Zero);
            }

            (hi, ddouble lo) = TwoSum(hi, Multiply(a.hi, b.lo));
            if (!IsFinite(hi)) {
                return (hi, Zero);
            }

            // Retain the rounding error from applying the Kahan correction as well as from the sum.
            (ddouble term, ddouble error) = TwoSum(Multiply(a.lo, b.hi), lo);
            (hi, lo) = TwoSum(hi, term);
            if (!IsFinite(hi)) {
                return (hi, Zero);
            }

            (term, error) = TwoSum(Multiply(a.lo, b.lo), lo + error);
            (hi, lo) = TwoSum(hi, term);
            return (hi, IsFinite(hi) ? lo + error : Zero);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static (double s, double c) TwoSum(double a, double b) {
            double s = a + b;
            double t = s - a;
            double c = (a - (s - t)) + (b - t);

            return (s, c);
        }

        internal static (ddouble hi, ddouble lo) TwoSum(ddouble a, double b) {
            if (IsZero(a)) {
                return (b == 0d ? a.hi + b : b, Zero);
            }
            if (b == 0d) {
                return (a, Zero);
            }

            (double head, double head_error) = double.Abs(a.hi) >= double.Abs(b)
                ? TwoSum(a.hi, b) : TwoSum(b, a.hi);
            if (!double.IsFinite(head)) {
                return RenormalizeOverflow(a.hi, b, a.lo, 0d, head);
            }

            return RenormalizeSum(head, head_error, a.lo, 0d);
        }

        internal static (ddouble hi, ddouble lo) TwoSum(ddouble a, ddouble b) {
            if (IsZero(a)) {
                return (IsZero(b) ? (ddouble)(a.hi + b.hi) : b, Zero);
            }
            if (IsZero(b)) {
                return (a, Zero);
            }

            (double head, double head_error) = double.Abs(a.hi) >= double.Abs(b.hi)
                ? TwoSum(a.hi, b.hi) : TwoSum(b.hi, a.hi);
            if (!double.IsFinite(head)) {
                return RenormalizeOverflow(a.hi, b.hi, a.lo, b.lo, head);
            }

            (double tail, double tail_error) = TwoSum(a.lo, b.lo);
            return RenormalizeSum(head, head_error, tail, tail_error);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static (ddouble hi, ddouble lo) RenormalizeSum(double head, double head_error, double tail, double tail_error) {
            (double middle, double middle_error) = TwoSum(head_error, tail);
            (double sum, double sum_error) = TwoSum(head, middle);
            if (!double.IsFinite(sum)) {
                return RenormalizeOverflow(head, middle, middle_error, tail_error, sum);
            }

            (double residual, double residual_error) = TwoSum(middle_error, tail_error);
            (double low, double low_error) = TwoSum(sum_error, residual);
            (double hi, double lo) = TwoSum(sum, low);

            return double.IsFinite(hi)
                ? (new ddouble((hi, lo)), (ddouble)low_error + residual_error)
                : RenormalizeOverflow(sum, low, low_error, residual_error, hi);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static (ddouble hi, ddouble lo) RenormalizeOverflow(double head, double tail, double error, double tail_error, double overflow) {
            if (!double.IsFinite(head) || !double.IsFinite(tail)) {
                return (overflow, Zero);
            }
            if (double.Abs(head) < double.Abs(tail)) {
                (head, tail) = (tail, head);
            }

            double anchor = double.CopySign(double.MaxValue, overflow);
            double half_ulp = double.ScaleB(1d, 970);
            double midpoint = double.CopySign(half_ulp, overflow);

            // Compare the excess over MaxValue with the overflow midpoint while retaining both errors.
            (double excess, double excess_error) = TwoSum(head - anchor, tail);
            (double low, double low_error) = TwoSum(error, tail_error);
            ddouble correction = new ddouble((low, low_error)) + excess_error;
            ddouble distance = ((excess - midpoint) + correction) * double.CopySign(1d, overflow);
            if (!(distance < 0d)) {
                return (overflow, Zero);
            }

            double max_tail = double.BitDecrement(half_ulp);
            (ddouble compensated_excess, ddouble residual) = RenormalizeSum(excess, excess_error, low, low_error);
            double upper_tail = double.Clamp(compensated_excess.hi, -max_tail, max_tail);
            return (new ddouble((anchor, upper_tail)), (compensated_excess - upper_tail) + residual);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ddouble operator ++(ddouble v) {
            return v + 1d;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ddouble operator --(ddouble v) {
            return v - 1d;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ddouble operator checked ++(ddouble v) {
            if (ILogB(v) > 102) {
                throw new ArithmeticException();
            }

            return v + 1d;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ddouble operator checked --(ddouble v) {
            if (ILogB(v) > 102) {
                throw new ArithmeticException();
            }

            return v - 1d;
        }
    }
}
