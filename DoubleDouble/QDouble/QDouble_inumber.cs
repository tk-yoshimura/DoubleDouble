using System.Diagnostics;
using System.Globalization;
using System.Numerics;

namespace DoubleDouble {
    public sealed partial class qdouble :
        INumber<qdouble>,
        ISignedNumber<qdouble>,
        IMinMaxValue<qdouble>,
        IEqualityComparer<qdouble>,
        IFloatingPointConstants<qdouble>,
        IRootFunctions<qdouble>,
        IExponentialFunctions<qdouble>,
        ILogarithmicFunctions<qdouble> {

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static qdouble Zero { get; } = 0d;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static qdouble One { get; } = 1d;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static qdouble MinusOne { get; } = -1d;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static qdouble PlusZero => Zero;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static qdouble MinusZero { get; } = -0d;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static qdouble AdditiveIdentity => Zero;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static qdouble MultiplicativeIdentity => One;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static qdouble NegativeOne => MinusOne;

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public const int NormalMinExponent = -binary_unit_exponent + 4 * (FloatSplitter.MantissaBits + 1);
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static qdouble Epsilon { get; } = double.ScaleB(1d, NormalMinExponent);
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static qdouble MaxValue { get; } = new qdouble(double.MaxValue, new ddouble(double.ScaleB(1d, 970), -double.Epsilon));
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static qdouble MinValue { get; } = -MaxValue;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static qdouble NaN { get; } = double.NaN;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static qdouble PositiveInfinity { get; } = double.PositiveInfinity;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static qdouble NegativeInfinity { get; } = double.NegativeInfinity;

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        static int INumberBase<qdouble>.Radix => 2;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        static qdouble IFloatingPointConstants<qdouble>.Pi => Pi;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        static qdouble IFloatingPointConstants<qdouble>.E => E;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        static qdouble IFloatingPointConstants<qdouble>.Tau => Ldexp(Pi, 1);

        public static int Sign(qdouble value) => ddouble.Sign(value.hi);
        public static bool IsCanonical(qdouble value) => IsFinite(value);
        public static bool IsComplexNumber(qdouble value) => false;
        public static bool IsImaginaryNumber(qdouble value) => false;
        public static bool IsRealNumber(qdouble value) => !IsNaN(value);
        public static bool IsFinite(qdouble value) => ddouble.IsFinite(value.hi);
        public static bool IsInfinity(qdouble value) => ddouble.IsInfinity(value.hi);
        public static bool IsNaN(qdouble value) => ddouble.IsNaN(value.hi);
        public static bool IsNegative(qdouble value) => ddouble.IsNegative(value.hi);
        public static bool IsNegativeInfinity(qdouble value) => ddouble.IsNegativeInfinity(value.hi);
        public static bool IsPositive(qdouble value) => ddouble.IsPositive(value.hi);
        public static bool IsPositiveInfinity(qdouble value) => ddouble.IsPositiveInfinity(value.hi);
        public static bool IsZero(qdouble value) => ddouble.IsZero(value.hi);
        public static bool IsPlusZero(qdouble value) => ddouble.IsPlusZero(value.hi);
        public static bool IsMinusZero(qdouble value) => ddouble.IsMinusZero(value.hi);

        public static bool IsNormal(qdouble value) => IsFinite(value) && Abs(value) >= Epsilon;
        public static bool IsSubnormal(qdouble value) => IsFinite(value) && !IsZero(value) && Abs(value) < Epsilon;

        public static bool IsInteger(qdouble value) => IsFinite(value) && (value.BinaryUnits() % binary_denominator).IsZero;

        public static bool IsEvenInteger(qdouble value) =>
            IsFinite(value) && (value.BinaryUnits() % (binary_denominator << 1)).IsZero;

        public static bool IsOddInteger(qdouble value) =>
            IsFinite(value) && BigInteger.Abs(value.BinaryUnits() % (binary_denominator << 1)) == binary_denominator;

        public static qdouble Clamp(qdouble value, qdouble min, qdouble max) {
            if (!(min <= max)) {
                throw new ArgumentException($"{nameof(min)},{nameof(max)}");
            }

            return Min(Max(value, min), max);
        }

        public static qdouble MaxMagnitude(qdouble x, qdouble y) => IsNaN(x) || Abs(x) > Abs(y) ? x : y;
        public static qdouble MaxMagnitudeNumber(qdouble x, qdouble y) => IsNaN(y) || Abs(x) > Abs(y) ? x : y;
        public static qdouble MinMagnitude(qdouble x, qdouble y) => IsNaN(x) || Abs(x) < Abs(y) ? x : y;
        public static qdouble MinMagnitudeNumber(qdouble x, qdouble y) => IsNaN(y) || Abs(x) < Abs(y) ? x : y;

        public static qdouble MaxNumber(qdouble x, qdouble y) => IsNaN(x) ? y : IsNaN(y) ? x : Max(x, y);
        public static qdouble MinNumber(qdouble x, qdouble y) => IsNaN(x) ? y : IsNaN(y) ? x : Min(x, y);

        public static qdouble Exp2(qdouble x) => Pow2(x);
        public static qdouble Exp10(qdouble x) => Pow10(x);
        public static qdouble ExpM1(qdouble x) => ILogB(x) < -2 ? SmallExponentialMinusOne(x, LbE) : Exp(x) - 1d;
        public static qdouble Exp2M1(qdouble x) => ILogB(x) < -2 ? SmallExponentialMinusOne(x, One) : Pow2(x) - 1d;
        public static qdouble Exp10M1(qdouble x) => ILogB(x) < -2 ? SmallExponentialMinusOne(x, Lb10) : Pow10(x) - 1d;

        public static qdouble LogP1(qdouble x) => Log1p(x);
        public static qdouble Log2P1(qdouble x) => ILogB(x) < -1 ? Log1p(x) * LbE : Log2(1d + x);
        public static qdouble Log10P1(qdouble x) => ILogB(x) < -1 ? Log1p(x) * LogConsts.Log10E : Log10(1d + x);

        public static qdouble Parse(string s, NumberStyles style, IFormatProvider provider) => Parse(s);
        public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out qdouble result) => TryParse(s, out result);
        public static qdouble Parse(string s, IFormatProvider provider) => Parse(s);
        public static bool TryParse(string s, IFormatProvider provider, out qdouble result) => TryParse(s, out result);
        public static qdouble Parse(ReadOnlySpan<char> s, IFormatProvider provider) => Parse(s.ToString());
        public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider provider, out qdouble result) => TryParse(s.ToString(), out result);
        public static qdouble Parse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider provider) => Parse(s.ToString());
        public static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider provider, out qdouble result) => TryParse(s.ToString(), out result);

        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider provider) {
            string value = format.IsEmpty ? ToString() : ToString(format.ToString(), provider);
            if (value.TryCopyTo(destination)) {
                charsWritten = value.Length;
                return true;
            }

            charsWritten = 0;
            return false;
        }

        public bool Equals(qdouble x, qdouble y) => x is null ? y is null : x.Equals(y);

        public int GetHashCode(qdouble value) {
            ArgumentNullException.ThrowIfNull(value);

            return value.GetHashCode();
        }
    }
}
