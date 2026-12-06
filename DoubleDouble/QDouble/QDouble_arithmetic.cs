using System.Numerics;

namespace DoubleDouble {
    public sealed partial class qdouble {
        public static qdouble operator +(qdouble value) => value;
        public static qdouble operator -(qdouble value) => value.Negate();
        public static qdouble operator ++(qdouble value) => value + 1d;
        public static qdouble operator --(qdouble value) => value - 1d;
        public static qdouble operator checked ++(qdouble value) => AddUnitChecked(value, 1);
        public static qdouble operator checked --(qdouble value) => AddUnitChecked(value, -1);

        public static qdouble operator +(qdouble a, double b) {
            return new qdouble(Add(a.hi, b, a.lo));
        }
        public static qdouble operator +(double a, qdouble b) => b + a;

        public static qdouble operator +(qdouble a, long b) => a + (ddouble)b;
        public static qdouble operator +(long a, qdouble b) => (ddouble)a + b;
        public static qdouble operator +(qdouble a, ulong b) => a + (ddouble)b;
        public static qdouble operator +(ulong a, qdouble b) => (ddouble)a + b;

        public static qdouble operator +(qdouble a, ddouble b) {
            return new qdouble(Add(a.hi, b, a.lo));
        }

        public static qdouble operator +(ddouble a, qdouble b) {
            return new qdouble(Add(a, b.hi, b.lo));
        }

        public static qdouble operator +(qdouble a, qdouble b) {
            return new qdouble(Add((a.hi, a.lo), (b.hi, b.lo)));
        }

        public static qdouble operator -(qdouble a, double b) => a + (-b);
        public static qdouble operator -(double a, qdouble b) {
            return new qdouble(Add(-b.hi, a, -b.lo));
        }

        public static qdouble operator -(qdouble a, long b) => a - (ddouble)b;
        public static qdouble operator -(long a, qdouble b) => (ddouble)a - b;
        public static qdouble operator -(qdouble a, ulong b) => a - (ddouble)b;
        public static qdouble operator -(ulong a, qdouble b) => (ddouble)a - b;

        public static qdouble operator -(qdouble a, ddouble b) {
            return new qdouble(Add(a.hi, -b, a.lo));
        }

        public static qdouble operator -(ddouble a, qdouble b) {
            return new qdouble(Add(a, -b.hi, -b.lo));
        }

        public static qdouble operator -(qdouble a, qdouble b) {
            return new qdouble(Subtract((a.hi, a.lo), (b.hi, b.lo)));
        }

        public static qdouble operator *(qdouble a, double b) {
            (ddouble hi, ddouble lo) = ddouble.Multiply(a.hi, b);
            if (!ddouble.IsFinite(hi) || ddouble.IsZero(hi)) {
                return hi;
            }

            return new qdouble(Normalize(hi, ddouble.FusedMultiplyAdd(a.lo, b, lo)));
        }

        public static qdouble operator *(double a, qdouble b) => b * a;

        public static qdouble operator *(qdouble a, long b) => a * (ddouble)b;
        public static qdouble operator *(long a, qdouble b) => (ddouble)a * b;
        public static qdouble operator *(qdouble a, ulong b) => a * (ddouble)b;
        public static qdouble operator *(ulong a, qdouble b) => (ddouble)a * b;

        public static qdouble operator *(qdouble a, ddouble b) {
            return new qdouble(Multiply(a.hi, b, a.lo, b));
        }

        public static qdouble operator *(ddouble a, qdouble b) {
            return new qdouble(Multiply(a, b.hi, a, b.lo));
        }

        public static qdouble operator *(qdouble a, qdouble b) {
            return new qdouble(Multiply((a.hi, a.lo), (b.hi, b.lo)));
        }

        public static qdouble operator /(qdouble a, double b) {
            ddouble hi = a.hi / b;
            if (!ddouble.IsFinite(hi) || ddouble.IsZero(hi)) {
                return hi;
            }

            (ddouble hi, ddouble lo) hirem = Subtract((a.hi, a.lo), Multiply(hi, b));
            ddouble lo = hirem.hi / b;
            (ddouble hi, ddouble lo) lorem = Subtract(hirem, Multiply(lo, b));
            lo += lorem.hi / b;

            return new qdouble(Normalize(hi, lo));
        }

        public static qdouble operator /(double a, qdouble b) {
            ddouble hi = a / b.hi;
            if (!ddouble.IsFinite(hi) || ddouble.IsZero(hi)) {
                return hi;
            }

            (ddouble prod_hi, ddouble prod_lo) = Multiply(hi, b.hi, hi, b.lo);
            return new qdouble(RefineQuotient(hi, Add(-prod_hi, a, -prod_lo), (b.hi, b.lo)));
        }

        public static qdouble operator /(qdouble a, long b) => a / (ddouble)b;
        public static qdouble operator /(long a, qdouble b) => (ddouble)a / b;
        public static qdouble operator /(qdouble a, ulong b) => a / (ddouble)b;
        public static qdouble operator /(ulong a, qdouble b) => (ddouble)a / b;

        public static qdouble operator /(qdouble a, ddouble b) {
            ddouble hi = a.hi / b;
            if (!ddouble.IsFinite(hi) || ddouble.IsZero(hi)) {
                return hi;
            }

            (ddouble hi, ddouble lo) hirem = Subtract((a.hi, a.lo), Multiply(hi, b));
            ddouble lo = hirem.hi / b;
            (ddouble hi, ddouble lo) lorem = Subtract(hirem, Multiply(lo, b));
            lo += lorem.hi / b;

            return new qdouble(Normalize(hi, lo));
        }

        public static qdouble operator /(ddouble a, qdouble b) {
            ddouble hi = a / b.hi;
            if (!ddouble.IsFinite(hi) || ddouble.IsZero(hi)) {
                return hi;
            }

            (ddouble prod_hi, ddouble prod_lo) = Multiply(hi, b.hi, hi, b.lo);
            return new qdouble(RefineQuotient(hi, Add(a, -prod_hi, -prod_lo), (b.hi, b.lo)));
        }

        public static qdouble operator /(qdouble a, qdouble b) {
            return new qdouble(Divide((a.hi, a.lo), (b.hi, b.lo)));
        }

        public static qdouble operator %(qdouble a, qdouble b) {
            if (!IsFinite(a) || IsNaN(b) || IsZero(b)) {
                return NaN;
            }
            if (IsInfinity(b) || IsZero(a)) {
                return a;
            }

            BigInteger remainder = a.BinaryUnits() % b.BinaryUnits();
            return FromRational(BigInteger.Abs(remainder), binary_denominator, IsNegative(a));
        }

        private static qdouble AddUnitChecked(qdouble value, int unit) {
            qdouble result = value + (double)unit;
            if (!IsFinite(result) || result.BinaryUnits() != value.BinaryUnits() + unit * binary_denominator) {
                throw new ArithmeticException();
            }

            return result;
        }

        private static (ddouble hi, ddouble lo) Add(ddouble a, double b, ddouble lower) {
            return Add(ddouble.TwoSum(a, b), lower);
        }

        private static (ddouble hi, ddouble lo) Add(ddouble a, ddouble b, ddouble lower) {
            return Add(ddouble.TwoSum(a, b), lower);
        }

        private static (ddouble hi, ddouble lo) Add((ddouble hi, ddouble lo) upper, ddouble lower) {
            if (ddouble.IsZero(lower)) {
                return upper;
            }

            (ddouble middle, ddouble middle_error) = ddouble.TwoSum(upper.lo, lower);
            (ddouble hi, ddouble lo) = ddouble.TwoSum(upper.hi, middle);

            return Normalize(hi, lo + middle_error);
        }

        private static (ddouble hi, ddouble lo) Add((ddouble hi, ddouble lo) a, (ddouble hi, ddouble lo) b) {
            (ddouble upper, ddouble upper_error) = ddouble.TwoSum(a.hi, b.hi);
            if (ddouble.IsZero(a.lo) && ddouble.IsZero(b.lo)) {
                return (upper, upper_error);
            }

            (ddouble lower, ddouble lower_error) = ddouble.TwoSum(a.lo, b.lo);
            (ddouble middle, ddouble middle_error) = ddouble.TwoSum(upper_error, lower);
            (ddouble hi, ddouble lo) = ddouble.TwoSum(upper, middle);

            return Normalize(hi, lo + middle_error + lower_error);
        }

        private static (ddouble hi, ddouble lo) Subtract((ddouble hi, ddouble lo) a, (ddouble hi, ddouble lo) b) {
            return Add(a, (-b.hi, -b.lo));
        }

        private static (ddouble hi, ddouble lo) Multiply(ddouble a, double b) {
            (ddouble hi, ddouble lo) = ddouble.Multiply(a, b);
            return Normalize(hi, lo);
        }

        private static (ddouble hi, ddouble lo) Multiply(ddouble a, ddouble b) {
            (ddouble hi, ddouble lo) = ddouble.Multiply(a, b);
            return Normalize(hi, lo);
        }

        private static (ddouble hi, ddouble lo) Multiply(ddouble a, ddouble b, ddouble cross_a, ddouble cross_b) {
            (ddouble hi, ddouble lo) = ddouble.Multiply(a, b);
            if (!ddouble.IsFinite(hi) || ddouble.IsZero(hi)) {
                return (hi, ddouble.Zero);
            }

            return Normalize(hi, ddouble.FusedMultiplyAdd(cross_a, cross_b, lo));
        }

        private static (ddouble hi, ddouble lo) Multiply((ddouble hi, ddouble lo) a, (ddouble hi, ddouble lo) b) {
            (ddouble hi, ddouble lo) = ddouble.Multiply(a.hi, b.hi);
            if (!ddouble.IsFinite(hi) || ddouble.IsZero(hi)) {
                return (hi, ddouble.Zero);
            }

            lo = ddouble.FusedMultiplyAdd(a.hi, b.lo, lo);
            lo = ddouble.FusedMultiplyAdd(a.lo, b.hi, lo);
            lo = ddouble.FusedMultiplyAdd(a.lo, b.lo, lo);

            return Normalize(hi, lo);
        }

        private static (ddouble hi, ddouble lo) Divide((ddouble hi, ddouble lo) a, (ddouble hi, ddouble lo) b) {
            ddouble hi = a.hi / b.hi;
            if (!ddouble.IsFinite(hi) || ddouble.IsZero(hi)) {
                return (hi, ddouble.Zero);
            }

            (ddouble hi, ddouble lo) hirem = Subtract(a, Multiply((hi, ddouble.Zero), b));
            ddouble lo = hirem.hi / b.hi;
            (ddouble hi, ddouble lo) lorem = Subtract(hirem, Multiply((lo, ddouble.Zero), b));
            lo += lorem.hi / b.hi;

            return Normalize(hi, lo);
        }

        private static (ddouble hi, ddouble lo) RefineQuotient(ddouble hi, (ddouble hi, ddouble lo) hirem, (ddouble hi, ddouble lo) b) {
            ddouble lo = hirem.hi / b.hi;
            (ddouble hi, ddouble lo) lorem = Subtract(hirem, Multiply(lo, b.hi, lo, b.lo));
            lo += lorem.hi / b.hi;

            return Normalize(hi, lo);
        }

        private static (ddouble hi, ddouble lo) Normalize(ddouble hi, ddouble lo) {
            return ddouble.IsZero(lo) ? (hi, ddouble.Zero) : ddouble.TwoSum(hi, lo);
        }
    }
}
