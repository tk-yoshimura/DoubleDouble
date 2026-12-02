namespace DoubleDouble {
    public sealed partial class qdouble : IComparable, IComparable<qdouble>, IEquatable<qdouble> {
        public static bool operator <(qdouble a, qdouble b) => a is not null && b is not null && CompareParts(a.hi, a.lo, b.hi, b.lo) < 0;

        public static bool operator >(qdouble a, qdouble b) => b < a;

        public static bool operator <=(qdouble a, qdouble b) => a is not null && b is not null && CompareParts(a.hi, a.lo, b.hi, b.lo) <= 0;

        public static bool operator >=(qdouble a, qdouble b) => b <= a;

        public static bool operator ==(qdouble a, qdouble b) {
            return a is null ? b is null : b is not null && CompareParts(a.hi, a.lo, b.hi, b.lo) == 0;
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

            return CompareParts(hi, lo, other.hi, other.lo) ?? hi.Hi.CompareTo(other.hi.Hi);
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

            int? comparison = CompareParts(hi, lo, other.hi, other.lo);
            return comparison == 0 || (comparison is null && ddouble.IsNaN(hi) && ddouble.IsNaN(other.hi));
        }

        public override bool Equals(object obj) => obj is qdouble other && Equals(other);

        public override int GetHashCode() => ((double)this).GetHashCode();

        private static int? CompareScalar(qdouble a, ddouble b) {
            return a is null ? null : CompareParts(a.hi, a.lo, b, ddouble.Zero);
        }

        private static qdouble Select(qdouble a, qdouble b, bool maximum) {
            int? comparison = CompareParts(a.hi, a.lo, b.hi, b.lo);
            if (comparison is null && ddouble.IsNaN(a.hi)) {
                return a;
            }

            return (maximum ? comparison > 0 : comparison < 0) ? a : b;
        }

        private static int? CompareParts(ddouble a_hi, ddouble a_lo, ddouble b_hi, ddouble b_lo) {
            if (ddouble.IsNaN(a_hi) || ddouble.IsNaN(b_hi)) {
                return null;
            }

            int upper = a_hi.CompareTo(b_hi), lower = a_lo.CompareTo(b_lo);
            if (upper == 0) {
                return lower;
            }
            if (lower == 0 || upper == lower || !ddouble.IsFinite(a_hi) || !ddouble.IsFinite(b_hi)) {
                return upper;
            }

            // Opposing differences can cancel at a rounding boundary.
            return Subtract((a_hi, a_lo), (b_hi, b_lo)).hi.CompareTo(ddouble.Zero);
        }
    }
}
