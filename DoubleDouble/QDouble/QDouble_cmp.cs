using System.Numerics;

namespace DoubleDouble {
    public sealed partial class qdouble : IComparable, IComparable<qdouble>, IEquatable<qdouble> {
        public static bool operator <(qdouble a, qdouble b) => a is not null && b is not null && CompareValues((a.hi, a.lo), (b.hi, b.lo)) < 0;

        public static bool operator >(qdouble a, qdouble b) => b < a;

        public static bool operator <=(qdouble a, qdouble b) => a is not null && b is not null && CompareValues((a.hi, a.lo), (b.hi, b.lo)) <= 0;

        public static bool operator >=(qdouble a, qdouble b) => b <= a;

        public static bool operator ==(qdouble a, qdouble b) {
            return a is null ? b is null : b is not null && CompareValues((a.hi, a.lo), (b.hi, b.lo)) == 0;
        }

        public static bool operator !=(qdouble a, qdouble b) => !(a == b);

        public static bool operator <(qdouble a, double b) => CompareScalar(a, b) < 0;

        public static bool operator >(qdouble a, double b) => CompareScalar(a, b) > 0;

        public static bool operator <=(qdouble a, double b) => CompareScalar(a, b) <= 0;

        public static bool operator >=(qdouble a, double b) => CompareScalar(a, b) >= 0;

        public static bool operator ==(qdouble a, double b) => CompareScalar(a, b) == 0;

        public static bool operator !=(qdouble a, double b) => !(a == b);

        public static bool operator <(double a, qdouble b) => b > a;

        public static bool operator >(double a, qdouble b) => b < a;

        public static bool operator <=(double a, qdouble b) => b >= a;

        public static bool operator >=(double a, qdouble b) => b <= a;

        public static bool operator ==(double a, qdouble b) => b == a;

        public static bool operator !=(double a, qdouble b) => !(a == b);

        public static bool operator <(qdouble a, long b) => CompareScalar(a, b) < 0;
        public static bool operator >(qdouble a, long b) => CompareScalar(a, b) > 0;
        public static bool operator <=(qdouble a, long b) => CompareScalar(a, b) <= 0;
        public static bool operator >=(qdouble a, long b) => CompareScalar(a, b) >= 0;
        public static bool operator ==(qdouble a, long b) => CompareScalar(a, b) == 0;
        public static bool operator !=(qdouble a, long b) => !(a == b);

        public static bool operator <(long a, qdouble b) => b > a;
        public static bool operator >(long a, qdouble b) => b < a;
        public static bool operator <=(long a, qdouble b) => b >= a;
        public static bool operator >=(long a, qdouble b) => b <= a;
        public static bool operator ==(long a, qdouble b) => b == a;
        public static bool operator !=(long a, qdouble b) => !(a == b);

        public static bool operator <(qdouble a, ulong b) => CompareScalar(a, b) < 0;
        public static bool operator >(qdouble a, ulong b) => CompareScalar(a, b) > 0;
        public static bool operator <=(qdouble a, ulong b) => CompareScalar(a, b) <= 0;
        public static bool operator >=(qdouble a, ulong b) => CompareScalar(a, b) >= 0;
        public static bool operator ==(qdouble a, ulong b) => CompareScalar(a, b) == 0;
        public static bool operator !=(qdouble a, ulong b) => !(a == b);

        public static bool operator <(ulong a, qdouble b) => b > a;
        public static bool operator >(ulong a, qdouble b) => b < a;
        public static bool operator <=(ulong a, qdouble b) => b >= a;
        public static bool operator >=(ulong a, qdouble b) => b <= a;
        public static bool operator ==(ulong a, qdouble b) => b == a;
        public static bool operator !=(ulong a, qdouble b) => !(a == b);

        public static qdouble Min(qdouble a, qdouble b) => Select(a, b, maximum: false);

        public static qdouble Min(qdouble a, qdouble b, qdouble c) => Min(Min(a, b), c);

        public static qdouble Min(qdouble a, qdouble b, qdouble c, qdouble d) => Min(Min(a, b), Min(c, d));

        public static qdouble Max(qdouble a, qdouble b) => Select(a, b, maximum: true);

        public static qdouble Max(qdouble a, qdouble b, qdouble c) => Max(Max(a, b), c);

        public static qdouble Max(qdouble a, qdouble b, qdouble c, qdouble d) => Max(Max(a, b), Max(c, d));

        public int CompareTo(qdouble other) {
            if (other is null) {
                return 1;
            }

            return CompareValues((hi, lo), (other.hi, other.lo))
                ?? GetNormalizedParts().hi.Hi.CompareTo(other.GetNormalizedParts().hi.Hi);
        }

        public int CompareTo(object obj) {
            if (obj is null) {
                return 1;
            }
            if (obj is qdouble other) {
                return CompareTo(other);
            }

            throw new ArgumentException(null, nameof(obj));
        }

        public bool Equals(qdouble other) {
            if (other is null) {
                return false;
            }

            int? comparison = CompareValues((hi, lo), (other.hi, other.lo));
            return comparison == 0 || (comparison is null && ddouble.IsNaN(GetNormalizedParts().hi)
                                                           && ddouble.IsNaN(other.GetNormalizedParts().hi));
        }

        public override bool Equals(object obj) => obj is qdouble other && Equals(other);

        public override int GetHashCode() => ((double)this).GetHashCode();

        private static int? CompareScalar(qdouble a, ddouble b) {
            return a is null ? null : CompareValues((a.hi, a.lo), (b, ddouble.Zero));
        }

        private static qdouble Select(qdouble a, qdouble b, bool maximum) {
            int? comparison = CompareValues((a.hi, a.lo), (b.hi, b.lo));
            if (comparison is null && ddouble.IsNaN(a.GetNormalizedParts().hi)) {
                return a;
            }

            return (maximum ? comparison > 0 : comparison < 0) ? a : b;
        }

        private static int? CompareValues((ddouble hi, ddouble lo) left, (ddouble hi, ddouble lo) right) {
            (ddouble hi, ddouble lo) a = Normalize(left.hi, left.lo), b = Normalize(right.hi, right.lo);
            if (ddouble.IsNaN(a.hi) || ddouble.IsNaN(b.hi)) {
                return null;
            }

            bool a_overflow = ddouble.IsInfinity(a.hi) && ddouble.IsFinite(left.hi) && ddouble.IsFinite(left.lo);
            bool b_overflow = ddouble.IsInfinity(b.hi) && ddouble.IsFinite(right.hi) && ddouble.IsFinite(right.lo);
            if (a_overflow || b_overflow) {
                if (!a_overflow && ddouble.IsInfinity(a.hi)) {
                    return ddouble.IsNegative(a.hi) ? -1 : 1;
                }
                if (!b_overflow && ddouble.IsInfinity(b.hi)) {
                    return ddouble.IsNegative(b.hi) ? 1 : -1;
                }

                // Finite constructor components can sum past the leading component's range.
                return ExactSum(left).CompareTo(ExactSum(right));
            }

            return CompareParts(a, b);
        }

        private static int? CompareParts((ddouble hi, ddouble lo) a, (ddouble hi, ddouble lo) b) {
            if (ddouble.IsNaN(a.hi) || ddouble.IsNaN(b.hi)) {
                return null;
            }

            int upper = a.hi.CompareTo(b.hi), lower = a.lo.CompareTo(b.lo);
            if (upper == 0) {
                return lower;
            }
            if (lower == 0 || upper == lower || !ddouble.IsFinite(a.hi) || !ddouble.IsFinite(b.hi)) {
                return upper;
            }

            // Opposing components can overlap at a rounding boundary.
            return Subtract(a, b).hi.CompareTo(ddouble.Zero);
        }

        private static BigInteger ExactSum((ddouble hi, ddouble lo) parts) {
            return Binary64Units(parts.hi.Hi) + Binary64Units(parts.hi.Lo)
                 + Binary64Units(parts.lo.Hi) + Binary64Units(parts.lo.Lo);
        }

        private static BigInteger Binary64Units(double value) {
            ulong bits = unchecked((ulong)BitConverter.DoubleToInt64Bits(value));
            int exponent = (int)((bits >> 52) & 0x7ff);
            ulong fraction = bits & 0x000f_ffff_ffff_ffffUL;
            BigInteger units = exponent == 0 ? fraction : new BigInteger(fraction | FloatSplitter.MantissaTopBit) << (exponent - 1);

            return (bits >> 63) == 0 ? units : -units;
        }
    }
}
