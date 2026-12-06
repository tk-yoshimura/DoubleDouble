using System.Diagnostics;
using System.Numerics;

namespace DoubleDouble {
    public sealed partial class qdouble {
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private const int sin_table_level = 10, sin_table_size = 1 << sin_table_level;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private const int trig_tiny_exponent = -2 * (FloatSplitter.MantissaBits + 1);

        public static qdouble SinPi(qdouble x) {
            return SinPiHalf(Ldexp(FastModPower2(x, 1, 2d), 1));
        }

        public static qdouble Sin(qdouble x) {
            if (ILogB(x) < trig_tiny_exponent) {
                return x;
            }

            (int quadrant, qdouble phase) = ToPiPhase(x);
            return quadrant switch {
                0 => SinPi(phase),
                1 => CosPi(phase),
                2 => -SinPi(phase),
                _ => -CosPi(phase),
            };
        }

        public static qdouble CosPi(qdouble x) {
            return SinPiHalf(Ldexp(FastModPower2(Abs(x), 1, 2d), 1) + 1d);
        }

        public static qdouble Cos(qdouble x) {
            if (ILogB(x) < trig_tiny_exponent) {
                return 1d - Ldexp(x * x, -1);
            }

            (int quadrant, qdouble phase) = ToPiPhase(x);
            return quadrant switch {
                0 => CosPi(phase),
                1 => -SinPi(phase),
                2 => -CosPi(phase),
                _ => SinPi(phase),
            };
        }

        public static qdouble TanPi(qdouble x) {
            if (!IsFinite(x)) {
                return NaN;
            }
            if (IsNegative(x)) {
                return -TanPi(-x);
            }

            qdouble s = FastModPower2(x, 0, 1d);
            if (s < 0.25d) {
                qdouble sin = SinPi(s), cos = Sqrt(1d - sin * sin);
                return sin / cos;
            }
            if (s == 0.25d) {
                return One;
            }
            if (s < 0.75d) {
                qdouble cos = CosPi(s), sin = Sqrt(1d - cos * cos);
                return sin / cos;
            }
            if (s == 0.75d) {
                return MinusOne;
            }

            qdouble sn = SinPi(s), cn = -Sqrt(1d - sn * sn);
            return sn / cn;
        }

        public static qdouble Tan(qdouble x) {
            if (ILogB(x) < trig_tiny_exponent) {
                return x;
            }

            (int quadrant, qdouble phase) = ToPiPhase(x);
            qdouble tan = TanPi(phase);
            return (quadrant & 1) == 0 ? tan : -1d / tan;
        }

        internal static qdouble SinPiHalf(qdouble x) {
            if (!IsFinite(x)) {
                return NaN;
            }
            if (IsNegative(x)) {
                return -SinPiHalf(-x);
            }

            x = FastModPower2(x, 2, 4d);
            bool negative = x >= 2d;
            if (negative) {
                x = 4d - x;
            }
            if (x >= 1d) {
                x = 2d - x;
            }
            if (x == 1d) {
                return negative ? MinusOne : One;
            }
            if (IsZero(x)) {
                return Zero;
            }

            int index = ((int)double.ScaleB(x.hi.Hi, sin_table_level + 1) + 1) >> 1;
            qdouble v = x - double.ScaleB(index, -sin_table_level);
            qdouble sin_center = SinTable.Values[index];
            if (IsZero(v)) {
                return negative ? -sin_center : sin_center;
            }

            qdouble cos_center = SinTable.Values[sin_table_size - index];
            (qdouble sin_delta, qdouble cos_delta) = SinCosCorrection(v * SinTable.HalfPi);
            qdouble y = sin_center * cos_delta + cos_center * sin_delta;

            return negative ? -y : y;
        }

        private static (int quadrant, qdouble phase) ToPiPhase(qdouble x) {
            if (!IsFinite(x)) {
                return (0, NaN);
            }
            if (double.Abs(x.hi.Hi) <= 0.75d) {
                return (0, x * RcpPi);
            }

            return RadianReduction.Reduce(x);
        }

        private static (qdouble sin, qdouble cos) SinCosCorrection(qdouble x) {
            if (IsZero(x)) {
                return (x, One);
            }

            qdouble z = x * x;
            // Diagonal [4/4] Pade approximants to sin(x)/x and cos(x), in x^2.
            qdouble sp = 15605159573203200d + z * (-2303682236856000d + z * (83284044283440d + z * (-1066023933480d + z * 4585922449d)));
            qdouble sq = 15605159573203200d + z * (297177692011200d + z * (2770663175280d + z * (15534315720d + z * 46306665d)));
            qdouble cp = 23594700729600d + z * (-11275015752000d + z * (727718024880d + z * (-13853547000d + z * 80737373d)));
            qdouble cq = 23594700729600d + z * (522334612800d + z * (5772800880d + z * (39328920d + z * 147173d)));

            return (x * (sp / sq), cp / cq);
        }

        private static class SinTable {
            public static readonly qdouble HalfPi = Ldexp(Pi, -1);
            public static readonly qdouble[] Values = GenerateTable();

            private static qdouble Angle(int index) => Ldexp(index * HalfPi, -sin_table_level);

            private static qdouble[] GenerateTable() {
                qdouble[] inverse_factorials = new qdouble[52];
                inverse_factorials[0] = One;
                for (int i = 1; i < inverse_factorials.Length; i++) {
                    inverse_factorials[i] = inverse_factorials[i - 1] / (double)i;
                }

                qdouble[] table = new qdouble[sin_table_size + 1];
                table[0] = Zero;
                table[sin_table_size / 2] = Ldexp(Sqrt2, -1);
                table[sin_table_size] = One;

                for (int i = 1; i < sin_table_size / 2; i++) {
                    qdouble x = Angle(i), z = x * x;
                    table[i] = x * SumTaylorPairs(z, 1);
                    table[sin_table_size - i] = SumTaylorPairs(z, 0);
                }

                return table;

                qdouble SumTaylorPairs(qdouble z, int order) {
                    qdouble z2 = z * z, power = One, sum = Zero, error = Zero;
                    for (int i = order; i + 2 < inverse_factorials.Length; i += 4) {
                        qdouble term = power * inverse_factorials[i + 2] * ((double)((i + 1) * (i + 2)) - z);
                        qdouble increment = term - error;
                        qdouble next = sum + increment;
                        if (next == sum) {
                            break;
                        }

                        error = (next - sum) - increment;
                        power *= z2;
                        sum = next;
                    }

                    return sum;
                }
            }
        }

        private static class RadianReduction {
            private const int WordBits = 64;
            private const int FractionWords = 8, FractionBits = FractionWords * WordBits;
            private const int ComponentBits = FloatSplitter.MantissaBits + 1;

            // floor((2/pi) * 2^1600), least significant word first.
            private static ReadOnlySpan<ulong> TwoOverPi => [
                0x60E27BC08C6B47C4uL, 0x06061556CA73A8C9uL, 0x8DFFD8804D732731uL,
                0x6599855F14A06840uL, 0xA9E391615EE61B08uL, 0xF0CFBC209AF4361DuL,
                0x56033046FC7B6BABuL, 0x6BFB5FB11F8D5D08uL, 0x3D0739F78A5292EAuL,
                0x7527BAC7EBE5F17BuL, 0x4F463F669E5FEA2DuL, 0x6D367ECF27CB09B7uL,
                0xEF2F118B5A0A6D1FuL, 0x1FF897FFDE05980FuL, 0x9C845F8BBDF9283BuL,
                0x3991D639835339F4uL, 0xE99C7026B45F7E41uL, 0xE88235F52EBB4484uL,
                0xFE1DEB1CB129A73EuL, 0x06492EEA09D1921CuL, 0xB7246E3A424DD2E0uL,
                0xFE5163ABDEBBC561uL, 0xDB6295993C439041uL, 0xFC2757D1F534DDC0uL,
                0xA2F9836E4E441529uL,
            ];

            public static (int quadrant, qdouble phase) Reduce(qdouble x) {
                Span<ulong> units = stackalloc ulong[FractionWords + 1];
                units.Clear();
                AddProduct(units, x.hi.Hi);
                AddProduct(units, x.hi.Lo);
                AddProduct(units, x.lo.Hi);
                AddProduct(units, x.lo.Lo);

                int quadrant = (int)(units[FractionWords] & 3uL);
                Span<ulong> fraction = units[..FractionWords];
                bool negative = (fraction[^1] >> (WordBits - 1)) != 0;
                if (negative) {
                    quadrant = (quadrant + 1) & 3;
                    ulong carry = 1;
                    for (int i = 0; i < fraction.Length; i++) {
                        ulong word = unchecked(~fraction[i] + carry);
                        carry = word < carry ? 1uL : 0uL;
                        fraction[i] = word;
                    }
                }

                int top = fraction.Length - 1;
                while (top >= 0 && fraction[top] == 0) {
                    top--;
                }
                if (top < 0) {
                    return (quadrant, Zero);
                }

                int end = (top + 1) * WordBits - BitOperations.LeadingZeroCount(fraction[top]);
                double sign = negative ? -1d : 1d;
                ddouble upper = new(sign * ReadComponent(fraction, end), sign * ReadComponent(fraction, end - ComponentBits));
                ddouble lower = new(sign * ReadComponent(fraction, end - 2 * ComponentBits), sign * ReadComponent(fraction, end - 3 * ComponentBits));
                return (quadrant, new qdouble(upper, lower));
            }

            private static void AddProduct(Span<ulong> units, double component) {
                if (component == 0d) {
                    return;
                }
                (int sign, int exponent, ulong mantissa, _) = FloatSplitter.Split(component);
                if (exponent < -FractionBits) {
                    return;
                }

                ReadOnlySpan<ulong> reciprocal = TwoOverPi;
                int shift = reciprocal.Length * WordBits + FloatSplitter.MantissaBits - exponent - FractionBits;
                int index = shift / WordBits - 1, bits = shift % WordBits;

                // A word below the retained product bounds the omitted carry to less than one unit.
                ulong product_carry = 0;
                MulWord(reciprocal, index++, mantissa, ref product_carry);
                ulong low = MulWord(reciprocal, index++, mantissa, ref product_carry);
                ulong sign_mask = sign < 0 ? ulong.MaxValue : 0uL, carry = sign_mask & 1uL;
                for (int i = 0; i < units.Length; i++) {
                    ulong high = MulWord(reciprocal, index++, mantissa, ref product_carry);
                    ulong word = bits == 0 ? low : (low >> bits) | (high << (WordBits - bits));
                    ulong addend = word ^ sign_mask;
                    ulong sum = unchecked(units[i] + addend);
                    ulong total = unchecked(sum + carry);
                    carry = sum < addend || total < sum ? 1uL : 0uL;
                    units[i] = total;
                    low = high;
                }
            }

            private static ulong MulWord(ReadOnlySpan<ulong> reciprocal, int index, ulong mantissa, ref ulong carry) {
                ulong word = index < reciprocal.Length ? reciprocal[index] : 0;
                ulong upper = Math.BigMul(word, mantissa, out ulong lower);
                ulong product = unchecked(lower + carry);
                carry = upper + (product < lower ? 1uL : 0uL);
                return product;
            }

            private static double ReadComponent(ReadOnlySpan<ulong> fraction, int end) {
                if (end <= 0) {
                    return 0d;
                }

                int length = int.Min(end, ComponentBits);
                int shift = end - length, index = shift / WordBits, bits = shift % WordBits;
                ulong word = fraction[index] >> bits;
                if (bits + length > WordBits) {
                    word |= fraction[index + 1] << (WordBits - bits);
                }

                // The fixed-point remainder uses units of pi/2, so divide by two here.
                return double.ScaleB(word & ((1uL << length) - 1uL), shift - FractionBits - 1);
            }
        }
    }
}
