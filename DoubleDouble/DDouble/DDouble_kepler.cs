using System.Diagnostics;

namespace DoubleDouble {
    public partial struct ddouble {
        public static ddouble KeplerE(ddouble m, ddouble e, bool centered = false) {
            if (IsNaN(m) || IsNegative(e) || !IsFinite(e)) {
                return NaN;
            }

            if (IsNegative(m)) {
                return -KeplerE(-m, e, centered);
            }

            if (e > 256d) {
                throw new ArgumentOutOfRangeException(
                    nameof(e),
                    "In the calculation of the KeplerE function, eccentricity greater than 256 is not supported."
                );
            }

            if (KeplerEUtil.NearOneE.UseSeries(m, e)) {
                return KeplerEUtil.NearOneE.Value(m, e, centered);
            }

            if (ILogB(m) < -1000) {
                return KeplerE(double.ScaleB(1, -1000), e, centered) * Ldexp(m, 1000);
            }

            if (e <= 1d) {
                if (!IsFinite(m)) {
                    return centered ? NaN : Sign(m) * PositiveInfinity;
                }

                ddouble m_cycle = FastModPower2(m * RcpPi, 1, 2d);

                if (centered) {
                    ddouble y = (m_cycle <= 1d)
                        ? KeplerEUtil.Elliptic.Value(m_cycle, e) - m_cycle
                        : (2d - m_cycle) - KeplerEUtil.Elliptic.Value(2d - m_cycle, e);

                    y *= Pi;

                    return y;
                }
                else {
                    ddouble y = (m_cycle <= 1d)
                        ? KeplerEUtil.Elliptic.Value(m_cycle, e)
                        : 2d - KeplerEUtil.Elliptic.Value(2d - m_cycle, e);

                    y *= Pi;
                    y += m - m_cycle * Pi;
                    y = Max(0d, y);

                    return y;
                }
            }
            else {
                if (!IsFinite(m)) {
                    return centered ? NegativeInfinity : PositiveInfinity;
                }

                ddouble y = KeplerEUtil.Hyperbolic.Value(m, e);

                return centered ? y - m : y;
            }
        }

        internal static class KeplerEUtil {
            public static class Elliptic {
                public static ddouble Value(ddouble m, ddouble e) {
                    Debug.Assert((m >= 0d && m <= 1d), nameof(m));
                    Debug.Assert((e >= 0d && e <= 1d), nameof(e));

                    ddouble m_pi = m * Pi;

                    if (!NearOneE.UseSeries(m_pi, e)) {
                        double ed = double.Min(1d, e.Hi);
                        double xd = InitValue(m.Hi, ed);

                        for (int i = 0; i < 4; i++) {
                            (xd, bool convergenced) = TrigonIter(xd, m_pi.Hi, ed);
                            if (convergenced) {
                                break;
                            }
                        }
                        ddouble x = xd;
                        for (int i = 0; i < 2; i++) {
                            (x, bool convergenced) = TrigonIter(x, m_pi, e);
                            if (convergenced) {
                                break;
                            }
                        }

                        return x;
                    }
                    else {
                        return NearOneE.Value(m_pi, e) * RcpPi;
                    }
                }

                public static double InitValue(double m, double e) {
                    double em1 = 1d - e;

                    double x = (e < 3.90625e-3d)
                        ? m
                        : (em1 - double.Sqrt(em1 * em1 + 4d * e * m)) / (-2d * e);

                    double x2 = x * x;
                    double delta = x * (em1 - e * x2 * (-2d + x)) - m;

                    if (delta == 0d) {
                        return x;
                    }

                    double g1 = em1 - e * x2 * (-6d + x * 4d);
                    double g2 = -12 * e * x * (-1d + x);

                    double dx = (2d * delta * g1) / (2d * g1 * g1 - delta * g2);

                    if (!double.IsFinite(dx)) {
                        return x;
                    }

                    x -= dx;

                    return x;
                }

                public static (double x, bool convergenced) TrigonIter(double x, double m, double e) {
                    double x_pi = x * double.Pi;
                    (double sin, double cos) = double.SinCosPi(x);
                    double esin = e * sin, ecos = e * cos;

                    double delta = x_pi - esin - m;
                    if (double.Abs(delta) <= m * 1e-12) {
                        return (x, convergenced: true);
                    }

                    double g1 = -ecos + 1d;
                    double g2 = esin;
                    double g3 = ecos;
                    double dx = RootFind.Iter(delta, g1, g2, g3) / double.Pi;

                    if (!double.IsFinite(dx)) {
                        return (x, convergenced: true);
                    }

                    bool convergenced = double.Abs(dx) <= double.Abs(x) * 1e-12;
                    x = double.Max(0d, x - dx);

                    return (x, convergenced);
                }

                public static (ddouble x, bool convergenced) TrigonIter(ddouble x, ddouble m, ddouble e) {
                    ddouble x_pi = x * Pi;
                    ddouble sin = SinPi(x), cos = CosPi(x);
                    ddouble esin = e * sin, ecos = e * cos;

                    ddouble delta = x_pi - esin - m;
                    if (double.Abs(delta.Hi) <= m.Hi * 1e-31) {
                        return (x, convergenced: true);
                    }

                    ddouble g1 = -ecos + 1d;
                    ddouble g2 = esin;
                    ddouble g3 = ecos;
                    ddouble dx = RootFind.Iter(delta, g1, g2, g3) * RcpPi;

                    if (!IsFinite(dx)) {
                        return (x, convergenced: true);
                    }

                    bool convergenced = double.Abs(dx.Hi) <= double.Abs(x.Hi) * 1e-31;
                    x = Max(0d, x - dx);

                    return (x, convergenced);
                }
            }

            public static class Hyperbolic {

                public static ddouble Value(ddouble m, ddouble e) {
                    Debug.Assert(m >= 0d, nameof(m));
                    Debug.Assert(e >= 1d, nameof(e));

                    if (ILogB(m) >= 128) {
                        // m = e*exp(x)/2 to working precision even after accounting for x and exp(-x).
                        return (1d + Log2(m) - Log2(e)) * Ln2;
                    }

                    if (!NearOneE.UseSeries(m, e)) {
                        double md = m.Hi, ed = double.Max(1d, e.Hi);
                        double xd = InitValue(md, ed);

                        for (int i = 0; i < 8; i++) {
                            (xd, bool convergenced) = HyperbolicIter(xd, md, ed);
                            if (convergenced) {
                                break;
                            }
                        }
                        ddouble x = xd;
                        for (int i = 0; i < 4; i++) {
                            (x, bool convergenced) = HyperbolicIter(x, m, e);
                            if (convergenced) {
                                break;
                            }
                        }

                        return x;
                    }
                    else {
                        return NearOneE.Value(m, e);
                    }
                }

                public static double InitValue(double m, double e) {
                    if (double.ILogB(m) <= -32) {
                        return 0;
                    }

                    double x = double.Asinh(m / e);

                    if (m >= 10d) {
                        return x;
                    }

                    double u = m / 10, em1 = e - 1;
                    double t = double.Cbrt((double.Sqrt((9d * e * m * m + 8d * em1 * em1 * em1) / e) + 3d * m) / e);
                    double v = t - 6d * em1 / (3d * e * t);

                    x = x * double.Min(1, u) + v * double.Max(0, 1 - u);

                    return x;
                }

                public static (double x, bool convergenced) HyperbolicIter(double x, double m, double e) {
                    double sinh = double.Sinh(x), cosh = double.Cosh(x);
                    double esinh = e * sinh, ecosh = e * cosh;

                    double delta = esinh - x - m;
                    if (double.Abs(delta) <= m * 1e-12) {
                        return (x, convergenced: true);
                    }

                    double g1 = ecosh - 1d;
                    double g2 = esinh;
                    double g3 = ecosh;
                    double dx = RootFind.Iter(delta, g1, g2, g3);

                    if (!double.IsFinite(dx)) {
                        return (x, convergenced: true);
                    }

                    bool convergenced = double.Abs(dx) <= double.Abs(x) * 1e-12;
                    x = double.Max(0d, x - dx);

                    return (x, convergenced);
                }

                public static (ddouble x, bool convergenced) HyperbolicIter(ddouble x, ddouble m, ddouble e) {
                    ddouble sinh = Sinh(x), cosh = Cosh(x);
                    ddouble esinh = e * sinh, ecosh = e * cosh;

                    ddouble delta = esinh - x - m;
                    if (double.Abs(delta.Hi) <= m.Hi * 1e-31) {
                        return (x, convergenced: true);
                    }

                    ddouble g1 = ecosh - 1d;
                    ddouble g2 = esinh;
                    ddouble g3 = ecosh;
                    ddouble dx = RootFind.Iter(delta, g1, g2, g3);

                    if (!IsFinite(dx)) {
                        return (x, convergenced: true);
                    }

                    bool convergenced = double.Abs(dx.Hi) <= double.Abs(x.Hi) * 1e-31;
                    x = Max(0d, x - dx);

                    return (x, convergenced);
                }
            }

            public static class RootFind {
                public static double Iter(double delta, double g1, double g2, double g3) {
                    Debug.Assert(g1 >= 0d, nameof(g1));

                    double omax = g1 * 0.125d;

                    double o3 = delta * (3d * g1 * g2 - delta * g3) / (3d * (2d * g1 * g1 - delta * g2));
                    if (o3 <= omax) {
                        double dx = delta / (g1 - o3);
                        return dx;
                    }

                    double o2 = delta * g2 / (2d * g1);
                    if (o2 <= omax) {
                        double dx = delta / (g1 - o2);
                        return dx;
                    }

                    return delta / g1;
                }

                public static ddouble Iter(ddouble delta, ddouble g1, ddouble g2, ddouble g3) {
                    Debug.Assert(g1 >= 0d, nameof(g1));

                    ddouble omax = Ldexp(g1, -3);

                    ddouble o3 = delta * (3d * g1 * g2 - delta * g3) / (3d * (Ldexp(g1 * g1, 1) - delta * g2));
                    if (o3 <= omax) {
                        ddouble dx = delta / (g1 - o3);
                        return dx;
                    }

                    ddouble o2 = delta * g2 / Ldexp(g1, 1);
                    if (o2 <= omax) {
                        ddouble dx = delta / (g1 - o2);
                        return dx;
                    }

                    return delta / g1;
                }
            }

            public static class NearOneE {
                private static readonly double MaxMeanAnomaly = double.ScaleB(1d, -29);

                public static bool UseSeries(ddouble m, ddouble e) =>
                    m <= MaxMeanAnomaly && ILogB(e - 1d) <= -16;

                public static ddouble Value(ddouble m, ddouble e, bool centered = false) {
                    if (IsZero(m)) {
                        return m;
                    }

                    ddouble offset = Abs(e - 1d);
                    (int mean_exponent, ddouble mean) = Frexp(m);
                    int cubic_exponent = (mean_exponent - 2) / 3; // Floor division for negative exponents.
                    int linear_exponent = IsZero(offset) ? int.MaxValue : mean_exponent - ILogB(offset);
                    int exponent = int.Min(linear_exponent, cubic_exponent);

                    // Solve for the anomaly in units of 2^exponent. The dominant coefficient stays order one.
                    ddouble linear = Ldexp(offset, exponent - mean_exponent);
                    ddouble cubic = Ldexp(e, 3 * exponent - mean_exponent) / 6d;
                    bool linear_dominates = linear_exponent <= cubic_exponent;
                    ddouble x = linear_dominates ? mean / linear : Cbrt(mean / cubic);

                    if (!linear_dominates || ILogB(cubic) >= -108) {
                        // Twice the initial estimate brackets the root, including the elliptic series correction.
                        ddouble lo = 0d, hi = Ldexp(x, 1);
                        bool hyperbolic = e > 1d;
                        for (int i = 0; i < 64; i++) {
                            ddouble square = Square(x);
                            ddouble t = Ldexp(square, 2 * exponent);
                            (ddouble series, ddouble derivative) = CubicSeries(hyperbolic ? t : -t);
                            ddouble cubic_square = cubic * square;
                            ddouble residual = x * (linear + cubic_square * series) - mean;
                            if (Abs(residual) <= mean * 5e-32d) {
                                break;
                            }

                            if (residual > 0d) {
                                hi = x;
                            }
                            else {
                                lo = x;
                            }

                            ddouble next = x - residual / (linear + cubic_square * derivative);
                            if (next == x) {
                                break;
                            }
                            if (!(next > lo && next < hi)) {
                                next = Ldexp(lo + hi, -1);
                            }
                            if (next == lo || next == hi) {
                                break;
                            }

                            x = next;
                        }
                    }

                    return Ldexp(centered ? x - Ldexp(m, -exponent) : x, exponent);
                }

                private static (ddouble value, ddouble derivative) CubicSeries(ddouble t) {
                    ddouble term = 1d, value = 1d, derivative = 3d;
                    if (ILogB(t) < -106) {
                        return (value, derivative);
                    }

                    // The cubic is factored out. Use the sine or sinh Taylor coefficients through x^15.
                    for (int n = 5; n <= 15; n += 2) {
                        term *= t / (n * (n - 1));
                        value += term;
                        derivative += n * term;
                    }

                    return (value, derivative);
                }
            }
        }
    }
}
