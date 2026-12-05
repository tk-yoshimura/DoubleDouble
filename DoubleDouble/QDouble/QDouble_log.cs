using System.Diagnostics;

namespace DoubleDouble {
    public sealed partial class qdouble {
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private const int log_table_level = 11;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private const int log_table_size = 1 << log_table_level;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private const double log1p_radius = 0.0625d;

        public static qdouble Log2(qdouble x) {
            (int exponent, qdouble fraction) = LogParts(x);
            qdouble y = fraction * LbE;

            return exponent == 0 ? y : (double)exponent + y;
        }

        public static qdouble Log10(qdouble x) {
            (int exponent, qdouble fraction) = LogParts(x);
            qdouble y = fraction * LogConsts.Log10E;

            return RoundLogInteger(exponent == 0 ? y : (double)exponent * Lg2 + y);
        }

        public static qdouble Log(qdouble x) {
            (int exponent, qdouble fraction) = LogParts(x);

            return exponent == 0 ? fraction : (double)exponent * Ln2 + fraction;
        }

        public static qdouble Log(qdouble x, qdouble b) {
            return RoundLogInteger(Log2(x) / Log2(b));
        }

        public static qdouble Log1p(qdouble x) {
            if (x >= -log1p_radius && x <= log1p_radius) {
                return Log1pPade(x);
            }

            // At this scale adding one is below quad-double precision and can overflow.
            if (ddouble.IsPositive(x.hi) && ILogB(x) >= 256) {
                return Log(x);
            }

            return Log(1d + x);
        }

        private static (int exponent, qdouble fraction) LogParts(qdouble x) {
            if (ddouble.IsNegative(x.hi) || ddouble.IsNaN(x.hi)) {
                return (0, ddouble.NaN);
            }
            if (ddouble.IsZero(x.hi)) {
                return (0, ddouble.NegativeInfinity);
            }
            if (ddouble.IsInfinity(x.hi)) {
                return (0, x);
            }

            (int exponent, qdouble fraction) = Frexp(x);
            int index = (int)double.Round(double.ScaleB(fraction.hi.Hi - 1d, log_table_level));
            double offset = 1d + double.ScaleB(index, -log_table_level);
            qdouble correction = LogCorrection((fraction - offset) / offset);
            exponent += index >= log_table_size / 2 ? 1 : 0;

            return index == 0 || index == log_table_size
                ? (exponent, correction)
                : (exponent, LogTable.Values[index] + correction);
        }

        private static qdouble LogCorrection(qdouble x) {
            if (ddouble.IsZero(x.hi)) {
                return x;
            }

            // The nine-term coefficients are from LogPadeCoefGeneration's N9Test.
            // The rounded index bounds |x| by 2^-12 plus binary64 rounding error.
            qdouble numerator = 30630600d + x * (114414300d + x * (172372200d + x * (133963830d
                              + x * (56936880d + x * (12885180d + x * (1382040d + x * (51561d + x * 140d)))))));
            qdouble denominator = 30630600d + x * (129729600d + x * (227026800d + x * (211891680d
                                + x * (113513400d + x * (34927200d + x * (5821200d + x * (453600d + x * 11340d)))))));

            return x * (numerator / denominator);
        }

        private static qdouble Log1pPade(qdouble x) {
            if (ddouble.IsZero(x.hi)) {
                return x;
            }

            var coefficients = LogConsts.Pade;
            qdouble numerator = coefficients[^1].numerator, denominator = coefficients[^1].denominator;

            for (int i = coefficients.Length - 2; i >= 0; i--) {
                numerator = coefficients[i].numerator + x * numerator;
                denominator = coefficients[i].denominator + x * denominator;
            }

            return x * (numerator / denominator);
        }

        private static qdouble RoundLogInteger(qdouble y) {
            if (ILogB(y) >= 10) {
                return y;
            }

            double integer = double.Round(y.hi.Hi);

            // Remove the last few bits of evaluation error near a nonzero integer.
            return integer != 0d && ILogB(y - integer) < double.ILogB(integer) - 208 ? integer : y;
        }

        private static class LogConsts {
            // LogPadeCoefGeneration/results/logpadecoef_24.txt, in ascending coefficient order.
            public static readonly (ddouble numerator, ddouble denominator)[] Pade = [
                ("2877684182514139798800", "2877684182514139798800"),
                ("32358640222526018801400", "33797482313783088700800"),
                ("169946639629753490103600", "185886152725806987854400"),
                ("553747052691046248013980", "636143722661650580657280"),
                ("1254086603096591162218320", "1518070247260757067477600"),
                ("2095922030309682401746920", "2683100902135291561123200"),
                ("2678743672913551094382960", "3641351224326467118667200"),
                ("2677306301672170269993606", "3882416287957836021993600"),
                ("2122094534441623487116800", "3300053844764160618694560"),
                ("1344938993051811554517120", "2256447073343015807654400"),
                ("684146098961064184273920", "1246983908952719262124800"),
                ("279322395696666893203360", "557619340121363404684800"),
                ("91212955253165368406784", "201362539488270118358400"),
                ("23655856357384852972800", "58417264203190451919360"),
                ("4819238470991576037120", "13499787946115440569600"),
                ("759202709373802059795", "2454506899293716467200"),
                ("90498723369318023760", "345165032713178878200"),
                ("7921775552996272968", "36677878238971569600"),
                ("488263573653775920", "2852723863031122080"),
                ("19934210606310000", "155320718495342400"),
                ("490371617106800", "5547168517690800"),
                ("6169985423400", "117400391908800"),
                ("27885893520", "1231472642400"),
                ("7436429", "4283383104"),
            ];

            public static readonly qdouble Log10E = LbE * Lg2;
        }

        private static class LogTable {
            public static readonly qdouble[] Values = GenerateTable();

            private static qdouble[] GenerateTable() {
                qdouble[] table = new qdouble[log_table_size];
                table[0] = 0d;

                for (int i = 1; i < table.Length; i++) {
                    // Store the upper half relative to 2 to keep the logarithm accurate just below 1.
                    qdouble offset = i < log_table_size / 2
                        ? double.ScaleB(i, -log_table_level)
                        : double.ScaleB(i - log_table_size, -log_table_level - 1);

                    // Keep sqrt(1 + offset) - 1 accurate while reducing it into the Padé interval.
                    const int reductions = 3;
                    for (int j = 0; j < reductions; j++) {
                        offset /= 1d + Sqrt(1d + offset);
                    }

                    table[i] = Ldexp(Log1pPade(offset), reductions);
                }

                return table;
            }
        }
    }
}
