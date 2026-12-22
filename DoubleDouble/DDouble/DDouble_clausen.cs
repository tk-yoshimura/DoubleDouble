using DoubleDouble.Utils;
using System.Collections.ObjectModel;
using System.Diagnostics;
using static DoubleDouble.ddouble.Consts.Clausen;

namespace DoubleDouble {
    public partial struct ddouble {
        public static ddouble Clausen(ddouble x, bool normalized = false) {
            if (!IsFinite(x)) {
                return NaN;
            }
            if (IsNegative(x)) {
                return -Clausen(-x, normalized);
            }

            if (!normalized) {
                if (x.hi < Epsilon.hi) {
                    return ClausenUtil.LeadingTerm(x, normalized: false);
                }
                x *= RcpPi;
            }

            x = FastModPower2(x, 1, 2d);

            if (x == 0d) {
                return 0d;
            }

            return (x <= 1d) ? ClausenUtil.Kernel(x) : -ClausenUtil.Kernel(2d - x);
        }

        internal static class ClausenUtil {
            public static ddouble Kernel(ddouble x) {
                Debug.Assert(x >= 0d && x <= 1d, nameof(x));

                if (x <= 0.25d) {
                    return NearZero(x);
                }
                else {
                    return PadeApprox(x);
                }
            }

            private static ddouble NearZero(ddouble x) {
                Debug.Assert(x >= 0d && x <= 0.25d, nameof(x));

                if (x.hi < Epsilon.hi) {
                    return LeadingTerm(x, normalized: true);
                }

                ddouble x2 = x * x;
                ddouble c = -Log(x * PiDivE * (1d - Ldexp(x2, -2)));

                ddouble s = NearZeroTable[0];
                for (int i = 1; i < NearZeroTable.Count; i++) {
                    s = s * x2 + NearZeroTable[i];
                }
                s *= x2;

                ddouble y = (s + c) * x * Pi;

                return y;
            }

            public static ddouble LeadingTerm(ddouble x, bool normalized) {
                if (IsZero(x)) {
                    return 0d;
                }

                ddouble log_x = Log(x);
                ddouble factor = normalized ? (-log_x - LogPiDivE) * Pi : 1d - log_x;

                // Round in units of the smallest subnormal before restoring the exponent.
                ddouble units = Ldexp(x, BinaryRounding.UnitExponent) * factor;
                return Ldexp(Round(units), -BinaryRounding.UnitExponent);
            }

            private static ddouble PadeApprox(ddouble x) {
                Debug.Assert(x >= 0.25d && x <= 1d, nameof(x));

                if (x == 1d) {
                    return 0d;
                }

                int n = (int)Floor(Ldexp(x, 2));
                ddouble v = x - Ldexp(n, -2);

                ReadOnlyCollection<(ddouble c, ddouble d)> table = PadeTables[n - 1];

                (ddouble sc, ddouble sd) = table[0];
                for (int i = 1; i < table.Count; i++) {
                    (ddouble c, ddouble d) = table[i];

                    sc = sc * v + c;
                    sd = sd * v + d;
                }

                Debug.Assert(sd > 0.5d, $"[Clausen x={x}] Too small pade denom!!");

                ddouble y = sc / sd * (x * (1d - x));

                return y;
            }
        }

        internal static partial class Consts {
            public static class Clausen {
                public static readonly ReadOnlyCollection<ddouble> NearZeroTable;
                public static readonly ReadOnlyCollection<ReadOnlyCollection<(ddouble c, ddouble d)>> PadeTables;
                public static readonly ddouble PiDivE = (+1, 0, 0x93EEDFB138EDEF7EuL, 0xE1DC499E64F8915AuL);
                public static readonly ddouble LogPiDivE = (+1, -3, 0x94341239E86F42F5uL, 0x7E55B1AA10FD2661uL);

                static Clausen() {
                    Dictionary<string, ReadOnlyCollection<ddouble>> nearzero_tables =
                        ResourceUnpack.NumTable(Resource.ClausenTable_NearZero, reverse: true);

                    Dictionary<string, ReadOnlyCollection<(ddouble c, ddouble d)>> pade_tables =
                        ResourceUnpack.NumTableX2(Resource.ClausenTable_Pade, reverse: true);

                    NearZeroTable = nearzero_tables["NearZeroTable"];

                    PadeTables = Array.AsReadOnly(new ReadOnlyCollection<(ddouble c, ddouble d)>[] {
                        pade_tables["PadeX0p25Table"],
                        pade_tables["PadeX0p50Table"],
                        pade_tables["PadeX0p75Table"]
                    });
                }
            }
        }
    }
}
