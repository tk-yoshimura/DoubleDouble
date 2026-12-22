# Branch coverage report

The table covers functions investigated in the May and December 2026 coverage changes (`12570c7`, `d4e5126`, `c7c4ffb`, `c9c45a0`, `1629416`) and in the issue records in this directory. This round follows the previously unreviewed low-coverage rows starting with Carlson RF and CosPiHalf.

The baseline Debug run represented by `4510428` passed 1,028 `DoubleDoubleTest` cases. The follow-up passed 1,042. Both used Coverlet 6.0.4 in single-hit mode. Percentages use covered branch outcomes divided by instrumented branch outcomes. Rows with multiple overloads sum their branch counts. `N/A` denotes zero instrumented branch outcomes.

| Function | Coverage | Note | Date |
| --- | ---: | --- | --- |
| `ddouble from binary tuple` | 100% | 10/10 branches covered. Binary tuple validation. | 2026-12-22 |
| `ddouble to decimal` | 100% | 20/20 branches covered. Decimal range and rounding checks. | 2026-12-22 |
| `ddouble to float` | N/A | 0/0 instrumented branches. Binary32 conversion. | 2026-12-22 |
| `ddouble to long` | 100% | 20/20 branches covered. Signed 64-bit integer conversion. | 2026-12-22 |
| `ddouble.AdjustScale` | 100% | 36/36 branches covered. | 2026-12-22 |
| `ddouble.Agm` | 100% | 24/24 branches covered. Previously 26/28. Removed a zero check after scaling, which keeps both operands positive because their exponent gap is below 60. Tests cover positive subnormals and both sides of the approximation cutoff. | 2026-12-22 |
| `ddouble.Atan2` | 100% | 22/22 branches covered. | 2026-12-22 |
| `ddouble.Atan2Pi` | 100% | 22/22 branches covered. | 2026-12-22 |
| `ddouble.BarnesG` | 100% | 22/22 branches covered. | 2026-12-22 |
| `ddouble.Bernoulli` | 100% | 44/44 branches covered. | 2026-12-22 |
| `ddouble.BesselI` | 100% | 32/32 branches covered. | 2026-12-22 |
| `ddouble.BesselJ` | 100% | 24/24 branches covered. | 2026-12-22 |
| `ddouble.BesselK` | 100% | 32/32 branches covered. | 2026-12-22 |
| `ddouble.BesselY` | 100% | 28/28 branches covered. | 2026-12-22 |
| `ddouble.Beta` | 100% | 18/18 branches covered. | 2026-12-22 |
| `ddouble.Binomial` | 100% | 20/20 branches covered. | 2026-12-22 |
| `ddouble.BitDecrement` | N/A | 0/0 instrumented branches. | 2026-12-22 |
| `ddouble.BitIncrement` | N/A | 0/0 instrumented branches. | 2026-12-22 |
| `ddouble.CarlsonRC` | 100% | 24/24 branches covered. Scaling retains the precision of both words of the smallest square root. Tests verify the logarithmic limit across extreme exponent gaps. | 2026-12-22 |
| `ddouble.CarlsonRD` | 100% | 28/28 branches covered. | 2026-12-22 |
| `ddouble.CarlsonRF` | 100% | 32/32 branches covered. Previously 41/44. Tests verify extreme exponent gaps and all positions of two signed zeros. Equal arguments route to RC, so the later two-zero check was unreachable. | 2026-12-22 |
| `ddouble.CarlsonRG` | 97.06% | 33/34 branches covered. Uncovered outcomes at [L305](../DoubleDouble/DDouble/DDouble_carlsonintegral.cs#L305). | 2026-12-22 |
| `ddouble.CarlsonRJ` | 100% | 50/50 branches covered. | 2026-12-22 |
| `ddouble.ChebyshevT` | 100% | 10/10 branches covered. | 2026-12-22 |
| `ddouble.ChebyshevU` | 100% | 10/10 branches covered. | 2026-12-22 |
| `ddouble.Clamp` | 100% | 2/2 branches covered. | 2026-12-22 |
| `ddouble.Clausen` | 100% | 10/10 branches covered. | 2026-12-22 |
| `ddouble.CompareTo` | 100% | 14/14 branches covered. | 2026-12-22 |
| `ddouble.CosPi` | N/A | 0/0 instrumented branches. Forwards to CosPiHalf, which is measured separately. The public cosine and sine functions return NaN when doubling the argument overflows. Tests exercise the boundary and both signs. | 2026-12-22 |
| `ddouble.CosPiHalf` | 93.75% | 15/16 branches covered. Uncovered outcomes at [L133](../DoubleDouble/DDouble/DDouble_sincos.cs#L133). Sparse phase offsets remain visible for huge finite arguments passed directly to this half-angle evaluator. The sole uncovered outcome is the Debug range assertion. | 2026-12-22 |
| `ddouble.Cyclotomic` | 100% | 4/4 branches covered. | 2026-12-22 |
| `ddouble.DirichletEta` | 100% | 6/6 branches covered. | 2026-12-22 |
| `ddouble.EllipticE` | 100% | 12/12 branches covered. | 2026-12-22 |
| `ddouble.EllipticK` | 100% | 12/12 branches covered. | 2026-12-22 |
| `ddouble.EllipticPi` | 100% | 18/18 branches covered. | 2026-12-22 |
| `ddouble.EllipticTheta` | 100% | 5/5 branches covered. | 2026-12-22 |
| `ddouble.En` | 100% | 40/40 branches covered. | 2026-12-22 |
| `ddouble.Equals` | 100% | 10/10 branches covered. | 2026-12-22 |
| `ddouble.Exp` | 100% | 8/8 branches covered. | 2026-12-22 |
| `ddouble.FresnelC` | 100% | 10/10 branches covered. | 2026-12-22 |
| `ddouble.FresnelF` | 100% | 10/10 branches covered. | 2026-12-22 |
| `ddouble.FresnelG` | 100% | 10/10 branches covered. | 2026-12-22 |
| `ddouble.FresnelS` | 100% | 10/10 branches covered. | 2026-12-22 |
| `ddouble.Frexp` | 100% | 14/14 branches covered. | 2026-12-22 |
| `ddouble.Gamma` | 78.26% | 36/46 branches covered. Examples of uncovered outcomes at [L38](../DoubleDouble/DDouble/DDouble_gamma.cs#L38), [L50](../DoubleDouble/DDouble/DDouble_gamma.cs#L50). Negative half-integer regressions verify both reflection paths and signed underflow. All ten uncovered outcomes belong to Debug assertions. | 2026-12-22 |
| `ddouble.GegenbauerC` | 100% | 12/12 branches covered. | 2026-12-22 |
| `ddouble.GeometricMean` | 100% | 20/20 branches covered. | 2026-12-22 |
| `ddouble.GetHashCode` | N/A | 0/0 instrumented branches. | 2026-12-22 |
| `ddouble.HermiteH` | 100% | 12/12 branches covered. | 2026-12-22 |
| `ddouble.HurwitzZeta` | 100% | 28/28 branches covered. | 2026-12-22 |
| `ddouble.Hypot` | 100% | 10/10 branches covered. | 2026-12-22 |
| `ddouble.IncompleteBeta` | 100% | 16/16 branches covered. | 2026-12-22 |
| `ddouble.IncompleteBetaRegularized` | 100% | 30/30 branches covered. | 2026-12-22 |
| `ddouble.InverseIncompleteBeta` | 100% | 38/38 branches covered. | 2026-12-22 |
| `ddouble.InverseIncompleteGammaUtil.Kernel` | 91.67% | 22/24 branches covered. Uncovered outcomes in the [iteration bound](../DoubleDouble/DDouble/DDouble_invincompgamma.cs#L130) and the [NaN correction guard](../DoubleDouble/DDouble/DDouble_invincompgamma.cs#L147). Shape-one cases exercise the continued-fraction switch, and shape-two cases verify the upper tail down to the least positive subnormal. Neither iteration-limit exhaustion nor a NaN correction was observed on these valid inputs. | 2026-12-22 |
| `ddouble.InverseIncompleteGammaUtil.SmallShapeUpper` | 100% | 16/16 branches covered. | 2026-12-22 |
| `ddouble.InverseLowerIncompleteGamma` | 100% | 16/16 branches covered. The shared inverse solver is listed under InverseIncompleteGammaUtil. | 2026-12-22 |
| `ddouble.InverseUpperIncompleteGamma` | 100% | 16/16 branches covered. The shared inverse solver is listed under InverseIncompleteGammaUtil. | 2026-12-22 |
| `ddouble.IsEvenInteger` | 100% | 2/2 branches covered. | 2026-12-22 |
| `ddouble.IsInteger` | 100% | 2/2 branches covered. | 2026-12-22 |
| `ddouble.IsOddInteger` | 100% | 2/2 branches covered. | 2026-12-22 |
| `ddouble.JacobiCn` | 100% | 20/20 branches covered. | 2026-12-22 |
| `ddouble.JacobiDn` | 100% | 16/16 branches covered. | 2026-12-22 |
| `ddouble.JacobiP` | 100% | 8/8 branches covered. | 2026-12-22 |
| `ddouble.JacobiSn` | 100% | 18/18 branches covered. | 2026-12-22 |
| `ddouble.KeplerE` | 100% | 32/32 branches covered. | 2026-12-22 |
| `ddouble.KeplerEUtil.Elliptic.InitValue` | 100% | 6/6 branches covered. | 2026-12-22 |
| `ddouble.KeplerEUtil.Elliptic.TrigonIter` | 100% | 8/8 branches covered. | 2026-12-22 |
| `ddouble.KeplerEUtil.Hyperbolic.HyperbolicIter` | 100% | 8/8 branches covered. | 2026-12-22 |
| `ddouble.KeplerEUtil.Hyperbolic.Value` | 100% | 12/12 branches covered. | 2026-12-22 |
| `ddouble.KeplerEUtil.RootFind.Iter` | 100% | 8/8 branches covered. | 2026-12-22 |
| `ddouble.LaguerreL` | 100% | 18/18 branches covered. | 2026-12-22 |
| `ddouble.Ldexp` | 100% | 2/2 branches covered. Measured in the scaling constructor called by Ldexp and ScaleB. | 2026-12-22 |
| `ddouble.LegendreP` | 100% | 28/28 branches covered. | 2026-12-22 |
| `ddouble.Log` | 100% | 6/6 branches covered. | 2026-12-22 |
| `ddouble.LogBarnesG` | 100% | 18/18 branches covered. | 2026-12-22 |
| `ddouble.LogBeta` | 100% | 18/18 branches covered. | 2026-12-22 |
| `ddouble.LogGamma` | 96.88% | 31/32 branches covered. Uncovered outcomes at [L180](../DoubleDouble/DDouble/DDouble_gamma.cs#L180). | 2026-12-22 |
| `ddouble.LowerIncompleteGamma` | 100% | 10/10 branches covered. | 2026-12-22 |
| `ddouble.LowerIncompleteGammaRegularized` | 100% | 16/16 branches covered. | 2026-12-22 |
| `ddouble.MathieuA` | 100% | 12/12 branches covered. | 2026-12-22 |
| `ddouble.MathieuB` | 100% | 14/14 branches covered. | 2026-12-22 |
| `ddouble.MathieuC` | 100% | 12/12 branches covered. Previously 11/12. The empty-coefficient path returns NaN when the default count exceeds the array limit. | 2026-12-22 |
| `ddouble.MathieuS` | 100% | 14/14 branches covered. Previously 13/14. The empty-coefficient path returns NaN when the default count exceeds the array limit. The origin retains its signed zero. | 2026-12-22 |
| `ddouble.MathieuUtil.GenerateCCoef` | 93.33% | 28/30 branches covered. Uncovered outcomes at [L447](../DoubleDouble/DDouble/DDouble_mathieu.cs#L447), [L456](../DoubleDouble/DDouble/DDouble_mathieu.cs#L456). Previously 26/28. Added the oversized-count path before allocating the coefficient array. | 2026-12-22 |
| `ddouble.MathieuUtil.GenerateCCoefZeroShifted` | 89.29% | 25/28 branches covered. Uncovered outcomes at [L559](../DoubleDouble/DDouble/DDouble_mathieu.cs#L559), [L568](../DoubleDouble/DDouble/DDouble_mathieu.cs#L568). Previously 23/26. The first-order series uses an ILogB cutoff. | 2026-12-22 |
| `ddouble.MathieuUtil.GenerateSCoef` | 92.86% | 26/28 branches covered. Uncovered outcomes at [L621](../DoubleDouble/DDouble/DDouble_mathieu.cs#L621), [L630](../DoubleDouble/DDouble/DDouble_mathieu.cs#L630). Previously 24/26. Added the oversized-count path before allocating the coefficient array. | 2026-12-22 |
| `ddouble.MathieuUtil.GenerateSCoefZeroShifted` | 87.5% | 21/24 branches covered. Uncovered outcomes at [L723](../DoubleDouble/DDouble/DDouble_mathieu.cs#L723), [L732](../DoubleDouble/DDouble/DDouble_mathieu.cs#L732). Previously 19/22. The first-order series uses an ILogB cutoff. | 2026-12-22 |
| `ddouble.MaxMagnitude` | 100% | 8/8 branches covered. | 2026-12-22 |
| `ddouble.MaxMagnitudeNumber` | 100% | 4/4 branches covered. | 2026-12-22 |
| `ddouble.MinMagnitude` | 100% | 8/8 branches covered. | 2026-12-22 |
| `ddouble.MinMagnitudeNumber` | 100% | 4/4 branches covered. | 2026-12-22 |
| `ddouble.Multiply` | 100% | 14/14 branches covered. Previously 13/14. The overflow midpoint regression checks both the compensated product and quad-double multiplication for both signs, including the neighboring true-overflow case. | 2026-12-22 |
| `ddouble.operator /` | 100% | 30/30 branches covered. Includes the double/ddouble, ddouble/double, and ddouble/ddouble overloads. | 2026-12-22 |
| `ddouble.operator + (unary)` | N/A | 0/0 instrumented branches. | 2026-12-22 |
| `ddouble.OwenT` | 100% | 18/18 branches covered. | 2026-12-22 |
| `ddouble.Parse` | N/A | 0/0 instrumented branches. ParseText and TryParseText are measured separately. | 2026-12-22 |
| `ddouble.ParseText` | 100% | 4/4 branches covered. | 2026-12-22 |
| `ddouble.Polygamma` | 100% | 24/24 branches covered. | 2026-12-22 |
| `ddouble.Polylog` | 100% | 16/16 branches covered. | 2026-12-22 |
| `ddouble.Pow` | 100% | 56/56 branches covered. | 2026-12-22 |
| `ddouble.Pow2` | 100% | 16/16 branches covered. | 2026-12-22 |
| `ddouble.RcpGamma` | 100% | 16/16 branches covered. Previously 17/18. The earlier domain checks guarantee a finite input at the tiny-argument cutoff. Tests cover the cutoff and large negative reflection within the finite phase range. | 2026-12-22 |
| `ddouble.RiemannZeta` | 100% | 32/32 branches covered. | 2026-12-22 |
| `ddouble.RootN` | 100% | 20/20 branches covered. | 2026-12-22 |
| `ddouble.StruveH` | 100% | 20/20 branches covered. | 2026-12-22 |
| `ddouble.StruveK` | 100% | 16/16 branches covered. | 2026-12-22 |
| `ddouble.StruveL` | 100% | 16/16 branches covered. | 2026-12-22 |
| `ddouble.StruveM` | 100% | 20/20 branches covered. | 2026-12-22 |
| `ddouble.ToString` | 100% | 10/10 branches covered. ToStringCore is measured separately. | 2026-12-22 |
| `ddouble.ToStringCore` | 95% | 19/20 branches covered. Uncovered outcomes at [L175](../DoubleDouble/DDouble/DDouble_tostr.cs#L175). | 2026-12-22 |
| `ddouble.TruncateMantissa` | 100% | 4/4 branches covered. | 2026-12-22 |
| `ddouble.TryConvertFromChecked` | 100% | 24/24 branches covered. | 2026-12-22 |
| `ddouble.TryConvertFromSaturating` | N/A | 0/0 instrumented branches. | 2026-12-22 |
| `ddouble.TryConvertFromTruncating` | N/A | 0/0 instrumented branches. | 2026-12-22 |
| `ddouble.TryConvertToChecked` | 100% | 10/10 branches covered. | 2026-12-22 |
| `ddouble.TryConvertToSaturating` | 100% | 10/10 branches covered. | 2026-12-22 |
| `ddouble.TryConvertToTruncating` | N/A | 0/0 instrumented branches. | 2026-12-22 |
| `ddouble.TryFormat` | 100% | 2/2 branches covered. ToStringCore is measured separately. | 2026-12-22 |
| `ddouble.TryParse` | N/A | 0/0 instrumented branches. TryParseText is measured separately. | 2026-12-22 |
| `ddouble.TryParseText` | 100% | 76/76 branches covered. | 2026-12-22 |
| `ddouble.UpperIncompleteGamma` | 100% | 12/12 branches covered. | 2026-12-22 |
| `ddouble.UpperIncompleteGammaRegularized` | 100% | 16/16 branches covered. | 2026-12-22 |
| `ddouble.WeberE` | 100% | 16/16 branches covered. | 2026-12-22 |
| `ddouble.ZernikeR` | 100% | 18/18 branches covered. | 2026-12-22 |
| `DoubleDoubleEnumerableExpand.Accumulate` | 100% | 8/8 branches covered. Shared compensated accumulation for Sum and Average. | 2026-12-22 |
| `DoubleDoubleEnumerableExpand.Average` | 100% | 2/2 branches covered. | 2026-12-22 |
| `DoubleDoubleEnumerableExpand.Sum` | 100% | 2/2 branches covered. | 2026-12-22 |
| `qdouble from binary tuple` | 100% | 16/16 branches covered. Binary tuple validation. | 2026-12-22 |
| `qdouble to ddouble` | 100% | 2/2 branches covered. Double-double conversion. | 2026-12-22 |
| `qdouble to double` | 93.75% | 15/16 branches covered. Uncovered outcomes at [L72](../DoubleDouble/QDouble/QDouble.cs#L72). Binary64 conversion. Tests cover even and odd binary64 midpoints and sparse residuals on either side. The late tie check remains uncovered because the exact midpoint cases tested take the zero-residual path. | 2026-12-22 |
| `qdouble.AddUnitChecked` | 100% | 4/4 branches covered. Shared implementation for checked increment and decrement. | 2026-12-22 |
| `qdouble.AdjustScale` | N/A | 0/0 instrumented branches. | 2026-12-22 |
| `qdouble.AdjustScaleValue` | 100% | 4/4 branches covered. | 2026-12-22 |
| `qdouble.CompareTo` | 100% | 8/8 branches covered. | 2026-12-22 |
| `qdouble.CosPi` | N/A | 0/0 instrumented branches. | 2026-12-22 |
| `qdouble.Equals` | 100% | 12/12 branches covered. | 2026-12-22 |
| `qdouble.Exp10M1` | 100% | 2/2 branches covered. | 2026-12-22 |
| `qdouble.FromInteger` | 100% | 8/8 branches covered. | 2026-12-22 |
| `qdouble.GetScaleShift` | 100% | 4/4 branches covered. | 2026-12-22 |
| `qdouble.Hypot` | 100% | 14/14 branches covered. | 2026-12-22 |
| `qdouble.IsEvenInteger` | 100% | 2/2 branches covered. | 2026-12-22 |
| `qdouble.IsNormal` | 100% | 2/2 branches covered. | 2026-12-22 |
| `qdouble.IsOddInteger` | 100% | 2/2 branches covered. | 2026-12-22 |
| `qdouble.IsSubnormal` | 100% | 4/4 branches covered. | 2026-12-22 |
| `qdouble.Log10P1` | 100% | 2/2 branches covered. | 2026-12-22 |
| `qdouble.Log2P1` | 100% | 2/2 branches covered. | 2026-12-22 |
| `qdouble.MaxMagnitude` | 100% | 4/4 branches covered. | 2026-12-22 |
| `qdouble.MaxMagnitudeNumber` | 100% | 4/4 branches covered. | 2026-12-22 |
| `qdouble.MaxNumber` | 100% | 4/4 branches covered. | 2026-12-22 |
| `qdouble.MinMagnitude` | 100% | 4/4 branches covered. | 2026-12-22 |
| `qdouble.MinMagnitudeNumber` | 100% | 4/4 branches covered. | 2026-12-22 |
| `qdouble.MinNumber` | 100% | 4/4 branches covered. | 2026-12-22 |
| `qdouble.operator *` | 100% | 4/4 branches covered. Includes the double and ddouble scalar overloads. | 2026-12-22 |
| `qdouble.operator %` | 100% | 40/40 branches covered. Previously 33/40. Tests exercise both quotient corrections, signed exact multiples, and the full-scale overflow retry. | 2026-12-22 |
| `qdouble.operator checked --` | N/A | 0/0 instrumented branches. | 2026-12-22 |
| `qdouble.operator checked ++` | N/A | 0/0 instrumented branches. | 2026-12-22 |
| `qdouble.Parse` | 100% | 22/22 branches covered. | 2026-12-22 |
| `qdouble.Pow` | 100% | 38/38 branches covered. | 2026-12-22 |
| `qdouble.RoundBinary` | 100% | 6/6 branches covered. | 2026-12-22 |
| `qdouble.ScaleB` | 100% | 2/2 branches covered. Measured in the Ldexp overload that handles scaling. | 2026-12-22 |
| `qdouble.ToDecimal` | 100% | 18/18 branches covered. | 2026-12-22 |
| `qdouble.TryConvertFrom` | 100% | 40/40 branches covered. Shared implementation for checked, saturating, and truncating conversions. | 2026-12-22 |
| `qdouble.TryConvertTo` | 100% | 14/14 branches covered. Shared implementation for checked, saturating, and truncating conversions. | 2026-12-22 |
| `qdouble.TryFormat` | 100% | 4/4 branches covered. | 2026-12-22 |
| `qdouble.TryParse` | N/A | 0/0 instrumented branches. | 2026-12-22 |
| `QuadDoubleEnumerableExpand.Average` | 100% | 4/4 branches covered. | 2026-12-22 |
| `QuadDoubleEnumerableExpand.Max` | N/A | 0/0 instrumented branches. | 2026-12-22 |
| `QuadDoubleEnumerableExpand.MaxIndex` | N/A | 0/0 instrumented branches. | 2026-12-22 |
| `QuadDoubleEnumerableExpand.Min` | N/A | 0/0 instrumented branches. | 2026-12-22 |
| `QuadDoubleEnumerableExpand.MinIndex` | N/A | 0/0 instrumented branches. | 2026-12-22 |
| `QuadDoubleEnumerableExpand.Sum` | 100% | 2/2 branches covered. | 2026-12-22 |
| `ResourceUnpack.NumTable` | 100% | 8/8 branches covered. | 2026-12-22 |
| `ResourceUnpack.NumTableX2` | 100% | 8/8 branches covered. | 2026-12-22 |
| `ResourceUnpack.NumTableX4` | 100% | 8/8 branches covered. | 2026-12-22 |
| `UInt128.DivRem` | 91.94% | 57/62 branches covered. Examples of uncovered outcomes at [L230](../DoubleDouble/UInt128/UInt128_arithmetics.cs#L230), [L306](../DoubleDouble/UInt128/UInt128_arithmetics.cs#L306). Includes the scalar divisor checks used by the division and remainder operators. Previously 58/64. Removed a duplicate comparison after the smaller-dividend guard. The five remaining uncovered outcomes belong to Debug assertions. | 2026-12-22 |
| `UInt128.Equals` | 100% | 4/4 branches covered. | 2026-12-22 |
| `UInt128.LeftShift` | 100% | 4/4 branches covered. | 2026-12-22 |
| `UInt128.operator /` | 100% | 10/10 branches covered. Includes the uint/UInt128 and ulong/UInt128 overloads. | 2026-12-22 |
| `UInt128.operator %` | 100% | 10/10 branches covered. Includes the uint/UInt128 and ulong/UInt128 overloads. | 2026-12-22 |
| `UInt128.Parse` | 100% | 8/8 branches covered. | 2026-12-22 |
| `UInt128.RightShift` | 100% | 4/4 branches covered. | 2026-12-22 |
| `UInt128.RoundDiv` | 100% | 2/2 branches covered. | 2026-12-22 |
| `UInt128.TryParse` | 100% | 12/12 branches covered. | 2026-12-22 |
| `UInt128.TryParseDecimal` | 100% | 16/16 branches covered. Previously 15/16. Tests reject empty spans and lone line feeds, including the empty digit group reached after stripping the line feed. | 2026-12-22 |
