namespace DoubleDouble {
    /// <summary>Represents a quad-double value as the sum of two double-double components.</summary>
    public sealed partial class qdouble {
        private readonly ddouble hi, lo;

        public qdouble(ddouble hi, ddouble lo) {
            this.hi = hi;
            this.lo = lo;
        }

        public ddouble Hi => hi;

        public ddouble Lo => lo;

        public static implicit operator qdouble(ddouble value) {
            return new qdouble(value, ddouble.Zero);
        }

        public static explicit operator ddouble(qdouble value) {
            ArgumentNullException.ThrowIfNull(value);

            return ddouble.IsZero(value.lo) ? value.hi : value.hi + value.lo;
        }
    }
}
