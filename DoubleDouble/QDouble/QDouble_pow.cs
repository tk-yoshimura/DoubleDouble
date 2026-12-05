using System.Diagnostics;
using System.Numerics;

namespace DoubleDouble {
    public sealed partial class qdouble {
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private const int pow2_level = 10, pow2_table_size = 1 << pow2_level;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private const int pow2_min = -binary_unit_exponent - 1;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private const int pow10_min = -324, pow10_max = 309;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private const int exp_min = -746, exp_max = 710;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private const int pow_integer_limit = 1024;

        public static qdouble Square(qdouble x) => x * x;

        public static qdouble Cube(qdouble x) => x * x * x;

        public static qdouble Pow(qdouble x, long n) => Pow(x, (qdouble)(ddouble)n);

        public static qdouble Pow(qdouble x, qdouble y) {
            if (IsNaN(x) || IsNaN(y)) {
                return NaN;
            }
            if (IsZero(y) || x == 1d) {
                return One;
            }
            if (y == 1d) {
                return x;
            }

            qdouble magnitude = Abs(x);
            if (IsInfinity(y)) {
                if (magnitude == 1d) {
                    return One;
                }

                return (magnitude > 1d) == IsPositive(y) ? PositiveInfinity : Zero;
            }

            bool negative_base = IsNegative(x);
            bool negative = negative_base && IsOddInteger(y);
            if (IsZero(x) || IsInfinity(x)) {
                qdouble extreme = IsInfinity(x) == IsPositive(y) ? PositiveInfinity : Zero;
                return negative ? -extreme : extreme;
            }
            if (negative_base && !negative && !IsInteger(y)) {
                return NaN;
            }
            if (magnitude == 1d) {
                return negative ? MinusOne : One;
            }

            qdouble result = PowMagnitude(magnitude, y);
            return negative ? -result : result;
        }

        public static qdouble Pow1p(qdouble x, qdouble y) {
            if (x >= -log1p_radius && x <= log1p_radius && IsFinite(y) && y != 1d) {
                return Exp(y * Log1pPade(x));
            }

            qdouble base_value = 1d + x;
            // A finite x can round 1 + x to infinity at the top of the range.
            if (IsPositiveInfinity(base_value) && IsFinite(x) && y != 1d) {
                return Pow(x, y);
            }
            return Pow(base_value, y);
        }

        public static qdouble Pow2(qdouble x) {
            if (ddouble.IsNaN(x.hi)) {
                return ddouble.NaN;
            }
            if (x >= 1024d) {
                return ddouble.PositiveInfinity;
            }
            if (x <= (double)pow2_min) {
                return 0d;
            }

            double head = x.hi.Hi;
            int exponent = (int)double.Floor(head);
            int index = (int)double.Round(double.ScaleB(head - exponent, 2 * pow2_level));
            if (index == pow2_table_size * pow2_table_size) {
                exponent++;
                index = 0;
            }

            qdouble residual = x - (exponent + double.ScaleB(index, -2 * pow2_level));
            bool exact_grid_point = ddouble.IsZero(residual.hi);
            if (index == 0 && exact_grid_point) {
                return double.ScaleB(1d, exponent);
            }

            qdouble y = exact_grid_point ? 1d : Pow2Polynomial(residual, Pow2Consts.CorrectionDegree);
            if (index != 0) {
                qdouble coarse = Pow2Consts.Table[index / pow2_table_size];
                qdouble fine = Pow2Consts.Table[pow2_table_size + index % pow2_table_size];
                y = coarse * fine * y;
            }

            return ScalePositiveResult(y, exponent);
        }

        public static qdouble Pow2m1(qdouble x) =>
            ILogB(x) < -2 ? SmallExponentialMinusOne(x, One) : Pow2(x) - 1d;

        public static qdouble Pow10(qdouble x) {
            if (ddouble.IsNaN(x.hi)) {
                return ddouble.NaN;
            }
            if (x >= (double)pow10_max) {
                return ddouble.PositiveInfinity;
            }
            if (x <= (double)pow10_min) {
                return 0d;
            }

            return PowWithIntegerTable(x, Lb10, Pow10Consts.Table);
        }

        public static qdouble Exp(qdouble x) {
            if (ddouble.IsNaN(x.hi)) {
                return ddouble.NaN;
            }
            if (x >= (double)exp_max) {
                return ddouble.PositiveInfinity;
            }
            if (x <= (double)exp_min) {
                return 0d;
            }

            return PowWithIntegerTable(x, LbE, ExpConsts.Table);
        }

        public static qdouble Expm1(qdouble x) =>
            ILogB(x) < -2 ? SmallExponentialMinusOne(x, LbE) : Exp(x) - 1d;

        private static qdouble PowWithIntegerTable(qdouble x, qdouble log2_base, (int exponent, qdouble fraction)[] table) {
            int integer = (int)x.hi.Hi;
            qdouble fractional_power = Pow2((x - (double)integer) * log2_base);
            (int exponent, qdouble fraction) = table[int.Abs(integer)];

            return integer switch {
                0 => fractional_power,
                > 0 => ScalePositiveResult(fraction * fractional_power, exponent),
                _ => ScalePositiveResult(fractional_power / fraction, -exponent),
            };
        }

        private static qdouble ScalePositiveResult(qdouble value, int exponent) {
            int result_exponent = exponent + ILogB(value);
            // A leading word at 2^1024 can still have a negative residual.
            if (result_exponent > 1024) {
                return PositiveInfinity;
            }
            if (result_exponent < pow2_min) {
                return Zero;
            }

            if (result_exponent >= NormalMinExponent && result_exponent < 1023) {
                return Ldexp(value, exponent);
            }

            // Scale the sum once near the subnormal and overflow boundaries.
            return FromRational(value.BinaryUnits(), BigInteger.One, false, exponent - binary_unit_exponent);
        }

        private static qdouble Pow2Polynomial(qdouble x, int degree) {
            return 1d + x * Pow2TaylorFactor(x, degree);
        }

        private static qdouble SmallExponentialMinusOne(qdouble x, qdouble log2_base) {
            if (IsZero(x)) {
                return x;
            }

            return x * (log2_base * Pow2TaylorFactor(x * log2_base, Pow2Consts.Coefficients.Length - 1));
        }

        private static qdouble Pow2TaylorFactor(qdouble x, int degree) {
            qdouble[] coefficients = Pow2Consts.Coefficients;
            qdouble y = coefficients[degree];

            for (int i = degree - 1; i > 0; i--) {
                y = coefficients[i] + x * y;
            }

            return y;
        }

        private static (int exponent, qdouble fraction)[] GenerateIntegerPowerTable(qdouble[] powers, int length) {
            var factors = new (int exponent, qdouble fraction)[powers.Length];
            for (int i = 0; i < factors.Length; i++) {
                factors[i] = Frexp(powers[i]);
            }

            var table = new (int exponent, qdouble fraction)[length];
            table[0] = (0, 1d);

            for (int i = 1; i < table.Length; i++) {
                int bit = BitOperations.TrailingZeroCount((uint)i);
                (int e0, qdouble f0) = table[i & (i - 1)];
                (int e1, qdouble f1) = factors[bit];
                (int shift, qdouble fraction) = Frexp(f0 * f1);
                table[i] = (e0 + e1 + shift, fraction);
            }

            return table;
        }

        private static qdouble PowMagnitude(qdouble x, qdouble y) {
            if (Abs(y) > (double)pow_integer_limit) {
                qdouble offset = x - 1d;
                if (ILogB(offset) < -256) {
                    // log(1 + offset) = offset to quad-double precision here.
                    // Multiplying first also preserves offsets in the binary64 subnormal range.
                    return Exp(y * offset);
                }

                return Pow2(y * Log2(x));
            }

            // Round the leading component so the fractional power stays normal.
            int integer = (int)double.Round(y.hi.Hi);
            qdouble remainder = y - (double)integer;
            qdouble correction = IsZero(remainder) ? One : Pow2(remainder * Log2(x));
            if (integer == 0) {
                return correction;
            }

            (int exponent, qdouble fraction) = IntegerPowerParts(x, int.Abs(integer));
            return integer > 0 ? ScalePositiveResult(fraction * correction, exponent)
                               : ScalePositiveResult(correction / fraction, -exponent);
        }

        private static (int exponent, qdouble fraction) IntegerPowerParts(qdouble x, long degree) {
            int exponent = 0;
            qdouble fraction = 1d;
            (int factor_exponent, qdouble factor) = Frexp(x);

            // Keep each power normalized even when the unscaled power is subnormal or overflows.
            while (true) {
                if ((degree & 1) != 0) {
                    (int shift, fraction) = Frexp(fraction * factor);
                    exponent += factor_exponent + shift;
                }

                degree >>= 1;
                if (degree == 0) {
                    return (exponent, fraction);
                }

                (int factor_shift, factor) = Frexp(factor * factor);
                factor_exponent = 2 * factor_exponent + factor_shift;
            }
        }

        private static class Pow2Consts {
            private const double max_head_magnitude = -pow2_min;
            private const int guard_bits = 12;

            private static readonly int coarse_degree = RequiredDegree(double.ScaleB(pow2_table_size - 1, -pow2_level));
            private static readonly int fine_degree = RequiredDegree(double.ScaleB(pow2_table_size - 1, -2 * pow2_level));

            // Allow one ulp of the head in addition to half a grid step.
            public static readonly int CorrectionDegree = RequiredDegree(double.ScaleB(1d, -2 * pow2_level - 1)
                + (double.BitIncrement(max_head_magnitude) - max_head_magnitude));

            public static readonly qdouble[] Coefficients = GenerateCoefficients();
            public static readonly qdouble[] Table = GenerateTable();

            private static int RequiredDegree(double max_x) {
                const int precision_bits = 4 * (FloatSplitter.MantissaBits + 1);
                double tolerance = double.ScaleB(1d, -precision_bits - guard_bits);
                double z = max_x * double.BitIncrement(Ln2.hi.Hi);
                double omitted = z;
                int degree = 0;

                // Bound the Taylor tail by a geometric series starting at the first omitted term.
                while (omitted / (1d - z / (degree + 2)) > tolerance) {
                    degree++;
                    omitted *= z / (degree + 1);
                }

                return degree;
            }

            private static qdouble[] GenerateCoefficients() {
                // Precomputed Taylor coefficients through degree 15, extended to the required degree.
                qdouble[] initial = [
                    1d,
                    Ln2,
                    (+1, -3, 0xF5FDEFFC162C7543uL, 0x78B583764B9AFE55uL, 0x1D13A8E186734EA6uL, 0x15F49DDD89CB7372uL),
                    (+1, -5, 0xE35846B82505FC59uL, 0x9D3B15D995E96F74uL, 0xF5C47444DA0110E8uL, 0xEA63315BC46C28C8uL),
                    (+1, -7, 0x9D955B7DD273B94EuL, 0x65DF05A9F7562839uL, 0x23C7529F31C88EB4uL, 0xCDB84B4CF0C0AFC7uL),
                    (+1, -10, 0xAEC3FF3C53398883uL, 0x8BFB4D28A5F61982uL, 0xBB6534B738CB8723uL, 0x370DAA901824FCBCuL),
                    (+1, -13, 0xA184897C363C3B7AuL, 0x58544C3591A0F9F6uL, 0x629FF9988F760A92uL, 0xB25FEDAD56F0D23DuL),
                    (+1, -17, 0xFFE5FE2C45863435uL, 0x8A8E643EC734959CuL, 0x22A5D1021FDCBA62uL, 0x3264FF59063B2B9DuL),
                    (+1, -20, 0xB160111D2E411FECuL, 0x7FF3036D3BE2586EuL, 0x1A0F7107AB97D5B2uL, 0x1CD059680685C5F5uL),
                    (+1, -24, 0xDA929E9CAF3E1ED2uL, 0x53872D27FC84518CuL, 0xB8CAA9BA26738AFDuL, 0x2A4917377A2D5087uL),
                    (+1, -28, 0xF267A8AC5C764FB7uL, 0xED0ECA973B4CE2A0uL, 0x608A1657098468B2uL, 0x4ACD303BE6856964uL),
                    (+1, -32, 0xF465639A8DD92607uL, 0xABCCAF2390A4EDC7uL, 0xB3F29C1C43B147AAuL, 0x9F2C11B50811345DuL),
                    (+1, -36, 0xE1DEB287E14C2F15uL, 0xAB43F0BD17730E76uL, 0xAAEDF16511F7698BuL, 0x91CBA26BC176C073uL),
                    (+1, -40, 0xC0B0C98B3687CB14uL, 0x0D61807B8D8CE6FEuL, 0x81F087714AA5175CuL, 0xD8C9AB7A581E38C9uL),
                    (+1, -44, 0x98A4B26AC3C54B9FuL, 0x8A1B12AE57612429uL, 0x132791D1EDB9F524uL, 0x828261CE95EB1396uL),
                    (+1, -49, 0xE1B7421D82010F33uL, 0xD8ABF8D4E52501A8uL, 0xF8D26F0FCAB75AE1uL, 0x4BD93304A357EBDBuL),
                ];

                int max_degree = int.Max(coarse_degree, int.Max(fine_degree, CorrectionDegree));
                qdouble[] coefficients = new qdouble[max_degree + 1];
                Array.Copy(initial, coefficients, int.Min(initial.Length, coefficients.Length));
                for (int i = initial.Length; i < coefficients.Length; i++) {
                    coefficients[i] = coefficients[i - 1] * Ln2 / (double)i;
                }

                return coefficients;
            }

            private static qdouble[] GenerateTable() {
                qdouble[] table = new qdouble[2 * pow2_table_size];
                table[0] = table[pow2_table_size] = 1d;

                for (int i = 1; i < pow2_table_size; i++) {
                    table[i] = Pow2Polynomial(double.ScaleB(i, -pow2_level), coarse_degree);
                    table[pow2_table_size + i] = Pow2Polynomial(double.ScaleB(i, -2 * pow2_level), fine_degree);
                }

                return table;
            }
        }

        private static class Pow10Consts {
            public static readonly (int exponent, qdouble fraction)[] Table = GenerateTable();

            private static (int exponent, qdouble fraction)[] GenerateTable() {
                qdouble[] powers = new qdouble[9];
                powers[0] = 10d;
                for (int i = 1; i < powers.Length; i++) {
                    powers[i] = powers[i - 1] * powers[i - 1];
                }

                return GenerateIntegerPowerTable(powers, 1 - pow10_min);
            }
        }

        private static class ExpConsts {
            public static readonly (int exponent, qdouble fraction)[] Table = GenerateIntegerPowerTable([
                E,
                (+1, 2, 0xEC7325C6A6ED6E61uL, 0x9D1DD1035B455DD4uL, 0x23D73D7B27910FD6uL, 0xB3DAEF2EFA213E29uL),
                (+1, 5, 0xDA64817139D2C33CuL, 0x6B69DFEDC9EDCB68uL, 0x16535430BA26DD2CuL, 0xE628B96F399A9FA1uL),
                (+1, 11, 0xBA4F53EA38636F85uL, 0xF007042540AE8EF3uL, 0x3225E9A7AB4F4473uL, 0xA86D4A8FDD1A5B82uL),
                (+1, 23, 0x87975E8540010249uL, 0x11F8B84415AF72F7uL, 0xEDD33C5ABBFF9CBEuL, 0xF8AAC10733387687uL),
                (+1, 46, 0x8FA1FE625B3163ECuL, 0x23C4200C210BA03AuL, 0x3ACFCE835E85C93FuL, 0x25487A321A378D03uL),
                (+1, 92, 0xA12CC167ACBE6902uL, 0xE71EADA76D818BABuL, 0x02A5E95DF1A559D8uL, 0xDBBEBC9303B162BDuL),
                (+1, 184, 0xCAF2A62EEA10BBFAuL, 0x9FA6A90CEF88E51DuL, 0xCC6DCB4E2C8DFCDDuL, 0x664A935FEA8258A7uL),
                (+1, 369, 0xA0E3D440A5F5D071uL, 0x919807BBBED32C2AuL, 0x48D879EA4ABAD4ADuL, 0xD9B4BC3B0EA3D76AuL),
                (+1, 738, 0xCA3B2825D4297360uL, 0x4E42B3E00E2D3324uL, 0x2369B4351EE9C475uL, 0xF406700F44B3D8E0uL),
            ], 1 - exp_min);
        }
    }
}
