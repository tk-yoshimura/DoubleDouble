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

        public static ddouble FusedMultiplyAdd(ddouble a, ddouble b, ddouble c) {
            if (!IsFinite(a) || !IsFinite(b) || !IsFinite(c)) {
                return double.FusedMultiplyAdd(a.hi, b.hi, c.hi);
            }
            if (IsZero(a) || IsZero(b)) {
                return IsZero(c) ? (ddouble)double.FusedMultiplyAdd(a.hi, b.hi, c.hi) : c;
            }

            (ddouble product, ddouble correction) = Multiply(a, b);
            int shift = 0;

            if (double.IsInfinity(product.hi + c.hi)) {
                // A finite addend can cancel an overflowing product.
                shift = -2;
            }
            else if (double.Abs(product.hi) < double.ScaleB(1d, NormalMinExponent + 106)) {
                // Leave room for the low components of both parts of the product.
                shift = IsZero(c) ? 256 : int.Clamp(1023 - ILogB(c), 0, 256);
            }

            if (shift != 0) {
                double abs_a = double.Abs(a.hi), abs_b = double.Abs(b.hi);
                if (shift < 0 ? abs_a >= abs_b : abs_a <= abs_b) {
                    a = Ldexp(a, shift);
                }
                else {
                    b = Ldexp(b, shift);
                }

                c = Ldexp(c, shift);
                (product, correction) = Multiply(a, b);
            }

            if (IsZero(product) && IsZero(c)) {
                return double.FusedMultiplyAdd(a.hi, b.hi, c.hi);
            }

            // Keep the subtraction inside TwoSum in range when one head is near MaxValue.
            (double sum, double error) = double.Abs(product.hi) >= double.Abs(c.hi)
                ? TwoSum(product.hi, c.hi) : TwoSum(c.hi, product.hi);
            if (double.IsInfinity(sum)) {
                return sum;
            }

            ddouble tail = (ddouble)product.lo + c.lo + error + correction;
            ddouble result = sum + tail;

            if (shift > 0 && double.Abs(result.hi) < double.ScaleB(1d, shift - 1022)) {
                // Round both components together in units of the smallest subnormal.
                ddouble units = Round(Ldexp(result, 1074 - shift));
                return double.CopySign(double.ScaleB(units.hi, -1074), result.hi);
            }

            return shift != 0 ? Ldexp(result, -shift) : result;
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

        private static (ddouble hi, ddouble lo) Multiply(ddouble a, ddouble b) {
            ddouble hi = Multiply(a.hi, b.hi);
            if (!IsFinite(hi) || IsZero(hi)) {
                return (hi.hi, Zero);
            }

            ddouble lo = Zero;
            ddouble term = Multiply(a.hi, b.lo) + lo;
            ddouble next = hi + term;
            if (!IsFinite(next)) {
                return (next, Zero);
            }

            lo = term - (next - hi);
            hi = next;

            term = Multiply(a.lo, b.hi) + lo;
            next = hi + term;
            if (!IsFinite(next)) {
                return (next, Zero);
            }

            lo = term - (next - hi);
            hi = next;

            term = Multiply(a.lo, b.lo) + lo;
            next = hi + term;
            if (!IsFinite(next)) {
                return (next, Zero);
            }

            return (next, term - (next - hi));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static (double s, double c) TwoSum(double a, double b) {
            double s = a + b;
            double t = s - a;
            double c = (a - (s - t)) + (b - t);

            return (s, c);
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
