namespace DoubleDouble {
    public static class QuadDoubleEnumerableExpand {
        public static qdouble Sum(this IEnumerable<qdouble> source) {
            ArgumentNullException.ThrowIfNull(source);
            qdouble sum = qdouble.Zero;

            foreach (qdouble value in source) {
                sum += value;
            }

            return sum;
        }

        public static qdouble Average(this IEnumerable<qdouble> source) {
            ArgumentNullException.ThrowIfNull(source);
            qdouble sum = qdouble.Zero;
            long count = 0;

            foreach (qdouble value in source) {
                sum += value;
                count++;
            }

            return count > 0 ? sum / count : qdouble.NaN;
        }

        public static qdouble Min(this IEnumerable<qdouble> source) => FindExtreme(source, maximum: false).value;

        public static qdouble Max(this IEnumerable<qdouble> source) => FindExtreme(source, maximum: true).value;

        public static int MinIndex(this IReadOnlyList<qdouble> source) => (int)FindExtreme(source, maximum: false).index;

        public static int MaxIndex(this IReadOnlyList<qdouble> source) => (int)FindExtreme(source, maximum: true).index;

        private static (qdouble value, long index) FindExtreme(IEnumerable<qdouble> source, bool maximum) {
            ArgumentNullException.ThrowIfNull(source);
            qdouble best = qdouble.NaN;
            long index = 0, best_index = -1;

            foreach (qdouble value in source) {
                if (qdouble.IsNaN(value)) {
                    return (qdouble.NaN, -1);
                }
                if (best_index < 0 || (maximum ? value > best : value < best)) {
                    best = value;
                    best_index = index;
                }
                index++;
            }

            return (best, best_index);
        }
    }
}
