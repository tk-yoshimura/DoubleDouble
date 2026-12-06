using static DoubleDouble.ddouble.Consts.IncompleteBeta;

namespace DoubleDouble {
    public partial struct ddouble {
        public static ddouble InverseIncompleteBeta(ddouble x, ddouble a, ddouble b) {
            if (x < 0d || !(x <= 1d) || !(a > 0d) || !(b > 0d)) {
                return NaN;
            }

            if (a + b - Max(a, b) > MaxABRegularized) {
                throw new ArgumentOutOfRangeException(
                    $"In the calculation of the IncompleteBetaRegularized function, " +
                    $"{nameof(a)}+{nameof(b)}-max({nameof(a)},{nameof(b)}) greater than" +
                    $" {MaxABRegularized} is not supported."
                );
            }

            if (IsZero(x)) {
                return 0d;
            }
            if (x == 1d) {
                return 1d;
            }

            if (a == 1d && IsFinite(b)) {
                if (b == 2d && x <= 0.5d) {
                    return x / (1d + Sqrt(1d - x));
                }
                if (b == 2d) {
                    return 1d - Sqrt(1d - x);
                }
                return -Expm1(Log1p(-x) / b);
            }
            if (b == 1d && IsFinite(a)) {
                ddouble power = Log2(x) / a;
                return power > -0.125d ? 1d + Pow2m1(power) : Pow2(power);
            }

            if (ILogB(x) < -32 && InverseIncompleteBetaUtil.TryLowerTail(a, b, x, out ddouble lower)) {
                return lower;
            }

            ddouble upper = 1d - x;
            if (ILogB(upper) < -32 && InverseIncompleteBetaUtil.TryLowerTail(b, a, upper, out ddouble complement)) {
                return 1d - complement;
            }

            return InverseIncompleteBetaUtil.Kernel(a, b, x, Log(x), Log1p(-x));
        }

        internal static class InverseIncompleteBetaUtil {
            const int RootFindMaxIter = 64;

            public static bool TryLowerTail(ddouble a, ddouble b, ddouble p, out ddouble x) {
                ddouble seed = (Log2(p) + (LogBeta(a, b) + Log(a)) * LbE) / a;
                ddouble max_log_x = Log2((a + 1d) / (a + b + 2d));
                x = Zero;
                if (!(seed < max_log_x - 1d)) {
                    return false;
                }
                if (seed <= -1080d) {
                    return true;
                }

                ddouble log_x = seed;
                for (int i = 0; i < RootFindMaxIter; i++) {
                    x = Pow2(log_x);
                    ddouble f = IncompleteBetaCFrac.Value(x, a, b);
                    ddouble residual = a * (log_x - seed) + b * Log1p(-x) * LbE - Log2(f / a);
                    ddouble step = residual * (1d - x) / f;
                    if (!IsFinite(step)) {
                        return false;
                    }

                    ddouble next = log_x - Clamp(step, -4d, 4d);
                    if (next >= max_log_x) {
                        return false;
                    }
                    if (next == log_x || Abs(step) <= Abs(log_x) * 5e-32) {
                        x = Pow2(next);
                        return true;
                    }

                    log_x = next;
                }

                return false;
            }

            public static ddouble Kernel(ddouble a, ddouble b, ddouble p, ddouble lnp_lower, ddouble lnp_upper) {
                double thr = (a.hi + 1d) / (a.hi + b.hi + 1d);

                ddouble lnbeta = LogBeta(a, b), abm2 = a + b - 2d, am1 = a - 1d;
                ddouble prev_dx = 0d;

                ddouble x = Clamp(p, 1 / 65536d, 65535 / 65536d);

                for (int i = 0, convergence_times = 0; i < RootFindMaxIter && convergence_times < 2; i++) {
                    bool lower = x < thr;

                    ddouble xr = 1d - x;

                    ddouble f = lower
                        ? IncompleteBetaCFrac.Value(x, a, b)
                        : IncompleteBetaCFrac.Value(xr, b, a);

                    ddouble lnv = Log(x);
                    ddouble y = a * Log(x) + b * Log(xr) - lnbeta - Log(f);

                    ddouble delta = lower ? (y - lnp_lower) : (y - lnp_upper);
                    ddouble r = delta * (abm2 * x - am1 + f);

                    ddouble dx = (double.Abs(r.hi) <= double.Abs(f.hi) * 6.25e-2)
                        ? (delta * x * xr) / (f + Ldexp(r, -1))
                        : (delta * x * xr) / f;

                    if (IsNaN(dx)) {
                        break;
                    }
                    if (dx.hi * prev_dx.hi < 0d) {
                        dx = Ldexp(dx, -1);
                    }

                    x = Clamp(lower ? (x - dx) : (x + dx), Ldexp(x, -16), 1d - Ldexp(xr, -16));

                    if (double.Abs(dx.hi) <= double.Abs(x.hi) * 5e-32) {
                        break;
                    }

                    if (double.Abs(dx.hi) <= double.Abs(x.hi) * 1e-28) {
                        convergence_times++;
                    }

                    prev_dx = dx;
                }

                return x;
            }
        }
    }
}