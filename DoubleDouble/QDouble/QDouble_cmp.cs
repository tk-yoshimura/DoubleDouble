namespace DoubleDouble {
    public sealed partial class qdouble : IComparable, IComparable<qdouble>, IEquatable<qdouble> {
        public static bool operator <(qdouble a, qdouble b) => a is not null && b is not null && CompareParts(a.GetParts(), b.GetParts()) < 0;

        public static bool operator >(qdouble a, qdouble b) => b < a;

        public static bool operator <=(qdouble a, qdouble b) => a is not null && b is not null && CompareParts(a.GetParts(), b.GetParts()) <= 0;

        public static bool operator >=(qdouble a, qdouble b) => b <= a;

        public static bool operator ==(qdouble a, qdouble b) {
            return a is null ? b is null : b is not null && CompareParts(a.GetParts(), b.GetParts()) == 0;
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

            return CompareParts(GetParts(), other.GetParts()) ?? hi.Hi.CompareTo(other.hi.Hi);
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

            int? comparison = CompareParts(GetParts(), other.GetParts());
            return comparison == 0 || (comparison is null && ddouble.IsNaN(hi) && ddouble.IsNaN(other.hi));
        }

        public override bool Equals(object obj) => obj is qdouble other && Equals(other);

        public override int GetHashCode() => ((double)this).GetHashCode();

        private static int? CompareScalar(qdouble a, ddouble b) {
            return a is null ? null : CompareParts(a.GetParts(), (b, ddouble.Zero));
        }

        private static qdouble Select(qdouble a, qdouble b, bool maximum) {
            int? comparison = CompareParts(a.GetParts(), b.GetParts());
            if (comparison is null && ddouble.IsNaN(a.hi)) {
                return a;
            }

            return (maximum ? comparison > 0 : comparison < 0) ? a : b;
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

            // Opposing differences can cancel at a rounding boundary.
            return Subtract(a, b).hi.CompareTo(ddouble.Zero);
        }
    }
}
