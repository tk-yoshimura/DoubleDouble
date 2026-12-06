using System.Diagnostics;
using System.Numerics;

namespace DoubleDouble {
    public sealed partial class qdouble {
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private const int sin_table_level = 10, sin_table_size = 1 << sin_table_level;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private const int trig_tiny_exponent = -2 * (FloatSplitter.MantissaBits + 1);

        public static qdouble SinPi(qdouble x) {
            return SinPiHalf(Ldexp(ReducePeriod(x, 1, 2d), 1));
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
            return SinPiHalf(Ldexp(ReducePeriod(Abs(x), 1, 2d), 1) + 1d);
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

            qdouble s = ReducePeriod(x, 0, 1d);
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

        private static qdouble ReducePeriod(qdouble x, int period_exp, double period) {
            if (Abs(x) >= period) {
                if (ddouble.IsFinite(x.hi) && ddouble.IsZero(x.lo)) {
                    return ddouble.FastModPower2(x.hi, period_exp, period);
                }

                return x % period;
            }

            return x;
        }

        internal static qdouble SinPiHalf(qdouble x) {
            if (!IsFinite(x)) {
                return NaN;
            }
            if (IsNegative(x)) {
                return -SinPiHalf(-x);
            }

            x = ReducePeriod(x, 2, 4d);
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
            (qdouble sin_delta, qdouble cos_delta) = SinCosCorrection(MultiplyHalfPi(v));
            qdouble y = sin_center * cos_delta + cos_center * sin_delta;

            return negative ? -y : y;
        }

        private static qdouble MultiplyHalfPi(qdouble x) {
            if (ILogB(x) >= NormalMinExponent) {
                return x * SinTable.HalfPi;
            }

            BigInteger magnitude = BigInteger.Abs(x.BinaryUnits()) * RadianReduction.HalfPi;
            return FromRational(magnitude, BigInteger.One, IsNegative(x),
                -binary_unit_exponent - RadianReduction.FractionBits);
        }

        private static (int quadrant, qdouble phase) ToPiPhase(qdouble x) {
            if (!IsFinite(x)) {
                return (0, NaN);
            }
            if (double.Abs(x.hi.Hi) <= 0.75d) {
                return (0, x * RcpPi);
            }

            // Keep the quadrant separate when converting the remainder to units of pi.
            BigInteger radians = x.BinaryUnits() << (RadianReduction.FractionBits - binary_unit_exponent);
            BigInteger quarter = RadianReduction.HalfPi;
            BigInteger quadrant = BigInteger.DivRem(radians, quarter, out BigInteger remainder);
            if ((BigInteger.Abs(remainder) << 1) > quarter) {
                quadrant += remainder.Sign;
                remainder -= remainder.Sign * quarter;
            }

            qdouble phase = FromRational(BigInteger.Abs(remainder), quarter << 1, remainder.Sign < 0);
            return ((int)(quadrant & 3), phase);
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
            public const int FractionBits = 2304;
            public static readonly BigInteger HalfPi = GenerateHalfPi();

            private static BigInteger GenerateHalfPi() {
                const int guard_bits = 32;
                BigInteger scale = BigInteger.One << (FractionBits + guard_bits);

                // Machin's formula, with enough bits for reduction at the largest binary64 exponent.
                return (8 * AtanInverse(5) - 2 * AtanInverse(239)) >> guard_bits;

                BigInteger AtanInverse(int n) {
                    BigInteger sum = BigInteger.Zero;
                    int order = 1;
                    for (BigInteger term = scale / n; !term.IsZero; term /= -(n * n)) {
                        sum += term / order;
                        order += 2;
                    }

                    return sum;
                }
            }
        }
    }
}
