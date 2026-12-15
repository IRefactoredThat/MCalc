using Essentials.Calculator;
using Essentials.ErrorType;
using Essentials.ResultType;

namespace Calculator.Operators;

/// <summary>
/// Contains the operator definitions and the token lookups derived from them.
/// </summary>
internal static class OperatorCatalog
{
    private static readonly BinaryOperatorDefinition[] BinaryDefinitions =
    [
        new(OrToken.Instance, 5, false,
            static (left, right) => left.BitwiseOr(right, OrToken.Instance)),

        new(NorToken.Instance, 5, false,
            static (left, right) => left.BitwiseNor(right, NorToken.Instance)),

        new(XorToken.Instance, 6, false,
            static (left, right) => left.BitwiseXor(right, XorToken.Instance)),

        new(XnorToken.Instance, 6, false,
            static (left, right) => left.BitwiseXnor(right, XnorToken.Instance)),

        new(AndToken.Instance, 7, false,
            static (left, right) => left.BitwiseAnd(right, AndToken.Instance)),

        new(NandToken.Instance, 7, false,
            static (left, right) => left.BitwiseNand(right, NandToken.Instance)),

        new(LshToken.Instance, 8, false,
            static (left, right) => left.ShiftLeft(right, LshToken.Instance)),

        new(RshToken.Instance, 8, false,
            static (left, right) => left.ShiftRight(right, RshToken.Instance)),

        new(PlusToken.Instance, 10, false,
            static (left, right) => OperatorApplication.Apply(PlusToken.Instance, left.AddTo, right)),

        new(MinusToken.Instance, 10, false,
            static (left, right) => OperatorApplication.Apply(MinusToken.Instance, left.SubtractFrom, right)),

        new(TimesToken.Instance, 20, false,
            static (left, right) => OperatorApplication.Apply(TimesToken.Instance, left.MultiplyWith, right)),

        new(DivToken.Instance, 20, false,
            static (left, right) => right.IsZero()
                ? new ZeroDivision()
                : OperatorApplication.Apply(DivToken.Instance, left.DivideWith, right)),

        new(CaretToken.Instance, 30, true,
            static (left, right) => OperatorApplication.Apply(CaretToken.Instance, left.PowWith, right)),

        new(PercentToken.Instance, 20, false,
            static (left, right) => right.IsZero()
                ? left.ToResult()
                : OperatorApplication.Apply(PercentToken.Instance, left.ModuloWith, right)),
    ];

    private static readonly PrefixOperatorDefinition[] PrefixDefinitions =
    [
        new(PlusToken.Instance, 25,
            static (value, _) => value.ToResult()),

        new(MinusToken.Instance, 25,
            static (value, _) => OperatorApplication.Apply(MinusToken.Instance, value.Negate)),

        new(NotToken.Instance, 40,
            static (value, _) => value.BitwiseNot(NotToken.Instance)),

        new(SqrtToken.Instance, 40,
            static (value, _) => OperatorApplication.Apply(SqrtToken.Instance, value.Sqrt)),

        new(CbrtToken.Instance, 40,
            static (value, _) => OperatorApplication.Apply(CbrtToken.Instance, value.Cbrt)),

        new(LogToken.Instance, 40,
            static (value, _) => OperatorApplication.Apply(LogToken.Instance, value.Log)),

        new(LnToken.Instance, 40,
            static (value, _) => OperatorApplication.Apply(LnToken.Instance, value.Ln)),

        new(SinToken.Instance, 40,
            static (value, mode) => OperatorApplication.Apply(SinToken.Instance, value.Sin, mode)),

        new(CosToken.Instance, 40,
            static (value, mode) => OperatorApplication.Apply(CosToken.Instance, value.Cos, mode)),

        new(TanToken.Instance, 40,
            static (value, mode) => OperatorApplication.Apply(TanToken.Instance, value.Tan, mode)),

        new(CotToken.Instance, 40,
            static (value, mode) => OperatorApplication.Apply(CotToken.Instance, value.Cot, mode)),

        new(SecToken.Instance, 40,
            static (value, mode) => OperatorApplication.Apply(SecToken.Instance, value.Sec, mode)),

        new(CscToken.Instance, 40,
            static (value, mode) => OperatorApplication.Apply(CscToken.Instance, value.Csc, mode)),

        new(AsinToken.Instance, 40,
            static (value, mode) => OperatorApplication.Apply(AsinToken.Instance, value.Asin, mode)),

        new(AcosToken.Instance, 40,
            static (value, mode) => OperatorApplication.Apply(AcosToken.Instance, value.Acos, mode)),

        new(AtanToken.Instance, 40,
            static (value, mode) => OperatorApplication.Apply(AtanToken.Instance, value.Atan, mode)),

        new(AcotToken.Instance, 40,
            static (value, mode) => OperatorApplication.Apply(AcotToken.Instance, value.Acot, mode)),

        new(AsecToken.Instance, 40,
            static (value, mode) => OperatorApplication.Apply(AsecToken.Instance, value.Asec, mode)),

        new(AcscToken.Instance, 40,
            static (value, mode) => OperatorApplication.Apply(AcscToken.Instance, value.Acsc, mode)),

        new(SinhToken.Instance, 40,
            static (value, _) => OperatorApplication.Apply(SinhToken.Instance, value.Sinh)),

        new(CoshToken.Instance, 40,
            static (value, _) => OperatorApplication.Apply(CoshToken.Instance, value.Cosh)),

        new(TanhToken.Instance, 40,
            static (value, _) => OperatorApplication.Apply(TanhToken.Instance, value.Tanh)),

        new(CothToken.Instance, 40,
            static (value, _) => OperatorApplication.Apply(CothToken.Instance, value.Coth)),

        new(SechToken.Instance, 40,
            static (value, _) => OperatorApplication.Apply(SechToken.Instance, value.Sech)),

        new(CschToken.Instance, 40,
            static (value, _) => OperatorApplication.Apply(CschToken.Instance, value.Csch)),

        new(AsinhToken.Instance, 40,
            static (value, _) => OperatorApplication.Apply(AsinhToken.Instance, value.Asinh)),

        new(AcoshToken.Instance, 40,
            static (value, _) => OperatorApplication.Apply(AcoshToken.Instance, value.Acosh)),

        new(AtanhToken.Instance, 40,
            static (value, _) => OperatorApplication.Apply(AtanhToken.Instance, value.Atanh)),

        new(AcothToken.Instance, 40,
            static (value, _) => OperatorApplication.Apply(AcothToken.Instance, value.Acoth)),

        new(AsechToken.Instance, 40,
            static (value, _) => OperatorApplication.Apply(AsechToken.Instance, value.Asech)),

        new(AcschToken.Instance, 40,
            static (value, _) => OperatorApplication.Apply(AcschToken.Instance, value.Acsch)),
    ];

    private static readonly PostfixOperatorDefinition[] PostfixDefinitions =
    [
        new(ExclamationMarkToken.Instance, 50,
            static (value, _) => OperatorApplication.Apply(ExclamationMarkToken.Instance, value.Factorial)),
    ];

    public static readonly IReadOnlyDictionary<OperatorToken, BinaryOperatorDefinition> BinaryByToken =
        BinaryDefinitions.ToDictionary(definition => definition.Token);

    public static readonly IReadOnlyDictionary<OperatorToken, PrefixOperatorDefinition> PrefixByToken =
        PrefixDefinitions.ToDictionary(definition => definition.Token);

    public static readonly IReadOnlyDictionary<OperatorToken, PostfixOperatorDefinition> PostfixByToken =
        PostfixDefinitions.ToDictionary(definition => definition.Token);
}
