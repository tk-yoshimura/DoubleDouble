namespace DoubleDouble {

    public static class DoubleDoubleEnumerableExpand {
        public static ddouble Sum(this IEnumerable<ddouble> source) {
            ddouble acc = 0d, carry = 0d;

            foreach (ddouble v in source) {
                Accumulate(ref acc, ref carry, v);
            }

            return acc + carry;
        }

        public static ddouble Average(this IEnumerable<ddouble> source) {
            ddouble acc = 0d, carry = 0d;
            int count = 0;

            foreach (ddouble v in source) {
                Accumulate(ref acc, ref carry, v);
                count = checked(count + 1);
            }

            return (acc + carry) / count;
        }

        private static void Accumulate(ref ddouble acc, ref ddouble carry, ddouble value) {
            if (!ddouble.IsFinite(acc) || !ddouble.IsFinite(value)) {
                acc += value;
                carry = 0d;
                return;
            }

            // Keep the residual from applying the carry as well as the residual from accumulation.
            (ddouble corrected, ddouble correction_error) = ddouble.TwoSum(value, carry);
            if (ddouble.IsFinite(corrected)) {
                (acc, carry) = ddouble.TwoSum(acc, corrected);
            }
            else {
                // An opposing accumulator can keep the total finite when the corrected term overflows.
                (ddouble sum, ddouble sum_error) = ddouble.TwoSum(acc, value);
                (acc, carry) = ddouble.TwoSum(sum, carry);
                correction_error = sum_error;
            }

            carry = ddouble.IsFinite(acc) ? carry + correction_error : 0d;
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
