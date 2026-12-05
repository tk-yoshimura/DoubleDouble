namespace DoubleDouble {

    public static class DoubleDoubleEnumerableExpand {
        public static ddouble Sum(this IEnumerable<ddouble> source) {
            ddouble acc = 0d;
            double carry = 0d;

            foreach (ddouble v in source) {
                ddouble d = v - carry;
                ddouble acc_next = acc + d;

                ddouble delta = acc_next - acc;
                double delta_hi = delta.Hi, neg_d_hi = -d.Hi;
                double hi = delta_hi + neg_d_hi;

                if (hi == 0d) {
                    double lo = delta.Lo - d.Lo;
                    carry = lo != 0d ? lo : hi;
                }
                else if (double.IsFinite(hi)) {
                    // TwoSum supplies the error needed to round the high component.
                    double t = hi - delta_hi;
                    double error = (delta_hi - (hi - t)) + (neg_d_hi - t);
                    carry = hi + (error + (delta.Lo - d.Lo));
                }
                else {
                    carry = ddouble.IsInfinity(delta) || ddouble.IsInfinity(d) ? delta_hi - d.Hi : hi;
                }

                acc = acc_next;
            }

            return acc;
        }

        public static ddouble Average(this IEnumerable<ddouble> source) {
            ddouble acc = 0d;
            double carry = 0d;
            int count = 0;

            foreach (ddouble v in source) {
                ddouble d = v - carry;
                ddouble acc_next = acc + d;

                ddouble delta = acc_next - acc;
                double delta_hi = delta.Hi, neg_d_hi = -d.Hi;
                double hi = delta_hi + neg_d_hi;

                if (hi == 0d) {
                    double lo = delta.Lo - d.Lo;
                    carry = lo != 0d ? lo : hi;
                }
                else if (double.IsFinite(hi)) {
                    // TwoSum supplies the error needed to round the high component.
                    double t = hi - delta_hi;
                    double error = (delta_hi - (hi - t)) + (neg_d_hi - t);
                    carry = hi + (error + (delta.Lo - d.Lo));
                }
                else {
                    carry = ddouble.IsInfinity(delta) || ddouble.IsInfinity(d) ? delta_hi - d.Hi : hi;
                }

                acc = acc_next;
                count = checked(count + 1);
            }

            return acc / count;
        }

        public static ddouble Min(this IEnumerable<ddouble> source) {
            ddouble min = ddouble.NaN;

            foreach (ddouble v in source) {
                min = (min <= v) ? min : v;
            }

            return min;
        }

        public static ddouble Max(this IEnumerable<ddouble> source) {
            ddouble max = ddouble.NaN;

            foreach (ddouble v in source) {
                max = (max >= v) ? max : v;
            }

            return max;
        }

        public static int MinIndex(this IReadOnlyList<ddouble> source) {
            if (!source.Any()) {
                return -1;
            }

            ddouble min = ddouble.NaN;

            int index = 0, min_index = 0;
            foreach (ddouble v in source) {
                if (!(min <= v)) {
                    min = v;
                    min_index = index;
                }
                index++;
            }

            if (ddouble.IsNaN(min)) {
                return -1;
            }

            return min_index;
        }

        public static int MaxIndex(this IReadOnlyList<ddouble> source) {
            if (!source.Any()) {
                return -1;
            }

            ddouble max = ddouble.NaN;

            int index = 0, max_index = 0;
            foreach (ddouble v in source) {
                if (!(max >= v)) {
                    max = v;
                    max_index = index;
                }
                index++;
            }

            if (ddouble.IsNaN(max)) {
                return -1;
            }

            return max_index;
        }
    }
}
