using System.Globalization;
using Calculator.ExpressionModel;
using Calculator.Operators;
using Essentials.Calculator;
using Essentials.ErrorType;
using Essentials.Numerics;
using Essentials.ResultType;

namespace Tests;

[TestFixture]
public class ExpressionParsingTests
{
    private sealed class NodeComparer : IEqualityComparer<ExpressionNode>
    {
        public static readonly NodeComparer Instance = new();

        public bool Equals(ExpressionNode? x, ExpressionNode? y) => (x, y) switch
        {
            _ when ReferenceEquals(x, y) => true,
            (NumberNode left, NumberNode right) => Equals(left.Value, right.Value),
            (PrefixNode left, PrefixNode right) =>
                ReferenceEquals(left.Definition, right.Definition) &&
                Equals(left.Operand, right.Operand),
            (PostfixNode left, PostfixNode right) =>
                ReferenceEquals(left.Definition, right.Definition) &&
                Equals(left.Operand, right.Operand),
            (BinaryNode left, BinaryNode right) =>
                ReferenceEquals(left.Definition, right.Definition) &&
                Equals(left.Left, right.Left) && Equals(left.Right, right.Right),
            _ => false
        };

        public int GetHashCode(ExpressionNode obj) => 0;
    }

    private static readonly OperatorToken[] BinaryOperators =
    [
        PlusToken.Instance,
        MinusToken.Instance,
        TimesToken.Instance,
        DivToken.Instance,
        CaretToken.Instance,
        PercentToken.Instance
    ];

    private static readonly OperatorToken[] LeftSideUnaryOperators =
    [
        SinToken.Instance,
        CosToken.Instance,
        TanToken.Instance,
        CotToken.Instance,
        SecToken.Instance,
        CscToken.Instance,
        AsinToken.Instance,
        AcosToken.Instance,
        AtanToken.Instance,
        AcotToken.Instance,
        AsecToken.Instance,
        AcscToken.Instance,
        SinhToken.Instance,
        CoshToken.Instance,
        TanhToken.Instance,
        CothToken.Instance,
        SechToken.Instance,
        CschToken.Instance,
        AsinhToken.Instance,
        AcoshToken.Instance,
        AtanhToken.Instance,
        AcothToken.Instance,
        AsechToken.Instance,
        AcschToken.Instance,
        SqrtToken.Instance,
        CbrtToken.Instance,
        LogToken.Instance,
        LnToken.Instance
    ];

    private static IEnumerable<TestCaseData> BinaryOperatorCases() =>
        BinaryOperators.Select(token => new TestCaseData(token)
            .SetName($"{{m}}(Operator:{token.Value})"));

    private static IEnumerable<TestCaseData> LeftSideUnaryOperatorCases() =>
        LeftSideUnaryOperators.Select(token => new TestCaseData(token)
            .SetName($"{{m}}(Operator:{token.Value})"));

    private static IEnumerable<TestCaseData> MultiplicativeOperators() =>
        BinaryOperators
            .Where(token => token is not (PlusToken or MinusToken))
            .Select(token => new TestCaseData(token)
                .SetName($"{{m}}(Operator:{token.Value})"));

    private TokenSession _session;

    [SetUp]
    public void Setup() => _session = new TokenSession();

    private static NumberToken NumberPart(string value) => new(value, DecimalSeparator.Period);

    private static Number Double(double value) =>
        Number.Parse(value.ToString("R", CultureInfo.InvariantCulture),
            CultureInfo.InvariantCulture);

    private void TypeNumber(string digits) => _session.TypeNumber(digits);

    private void Add(IToken token) => _session.Add(token);

    private void Paste(IReadOnlyList<IToken> sequence) => _session.Paste(sequence);

    private static NumberNode Num(Number value) => new(value);

    private static BinaryNode Bin(
        OperatorToken token, ExpressionNode left, ExpressionNode right) =>
        new(OperatorCatalog.BinaryByToken[token], left, right);

    private static PrefixNode Pre(OperatorToken token, ExpressionNode operand) =>
        new(OperatorCatalog.PrefixByToken[token], operand);

    private static PostfixNode Post(OperatorToken token, ExpressionNode operand) =>
        new(OperatorCatalog.PostfixByToken[token], operand);

    private ExpressionNode Parsed()
    {
        ExpressionNode? node = null;
        string? failure = null;

        Parse().Switch(parsed => node = parsed, error => failure = error.GetType().Name);

        Assert.That(failure, Is.Null, "Expected a node");
        return node!;
    }

    private void AssertNode(ExpressionNode expected) =>
        Assert.That(Parsed(), Is.EqualTo(expected).Using(NodeComparer.Instance));

    private Error Error()
    {
        Error? error = null;
        var succeeded = false;

        Parse().Switch(_ => succeeded = true, parsedError => error = parsedError);

        Assert.That(succeeded, Is.False, "Expected an error");

        return error!;
    }

    private Result<ExpressionNode> Parse() => _session.Parse();

    [Test]
    public void EmptyInputIsNotAnExpression() =>
        Assert.That(Error(), Is.TypeOf<EmptyExpression>());

    [Test]
    public void SingleNumberIsNotAnExpression()
    {
        TypeNumber("5");

        Assert.That(Error(), Is.TypeOf<EmptyExpression>());
    }

    [Test]
    public void SingleDecimalNumberIsNotAnExpression()
    {
        TypeNumber("15");
        Add(NumberPart("."));
        TypeNumber("5");

        Assert.That(Error(), Is.TypeOf<EmptyExpression>());
    }

    [Test]
    public void SingleConstantIsParsedAsNumberNode()
    {
        Add(PiToken.Instance);

        AssertNode(Num(Number.Pi));
    }

    [Test]
    public void SingleECoIsParsedAsNumberNode()
    {
        Add(EToken.Instance);

        AssertNode(Num(Number.E));
    }

    [Test]
    public void SingleFactorialIsRejected()
    {
        Add(ExclamationMarkToken.Instance);

        Assert.That(Error(), Is.EqualTo(
            new InvalidRightSideUnaryOperatorUse(ExclamationMarkToken.Instance)));
    }

    [Test]
    public void SingleClosedBracketIsNotEvaluated()
    {
        Add(ClosedBracketToken.Instance);

        Assert.That(Error(), Is.TypeOf<ExpressionNotEvaluated>());
    }

    [TestCase(DecimalSeparator.Period, "1.5", 1.5)]
    [TestCase(DecimalSeparator.Comma, "1,5", 1.5)]
    [TestCase(DecimalSeparator.Period, "1234.5", 1234.5)]
    [TestCase(DecimalSeparator.Comma, "1234,5", 1234.5)]
    public void DecimalSeparatorIsTakenFromTheSuppliedFormat(
        DecimalSeparator decimalSeparator, string value, double expected)
    {
        _session.DecimalSeparator = decimalSeparator;
        _session.Info.NumberDecimalSeparator = ((char)decimalSeparator).ToString();
        Paste([NumberPart(value)]);
        Add(PlusToken.Instance);
        TypeNumber("2");

        AssertNode(Bin(PlusToken.Instance, Num(Double(expected)), Num(Number.CreateUnsafe(2))));
    }

    [Test]
    public void NumberAndOperatorFormBinaryNode()
    {
        TypeNumber("1");
        Add(PlusToken.Instance);
        TypeNumber("2");

        AssertNode(Bin(PlusToken.Instance, Num(Number.CreateUnsafe(1)), Num(Number.CreateUnsafe(2))));
    }

    [TestCaseSource(nameof(BinaryOperatorCases))]
    public void BinaryOperatorBetweenNumbersFormsBinaryNode(OperatorToken op)
    {
        TypeNumber("12");
        Add(op);
        TypeNumber("34");

        AssertNode(Bin(op, Num(Number.CreateUnsafe(12)), Num(Number.CreateUnsafe(34))));
    }

    [Test]
    public void DecimalNumberIsParsedToItsValue()
    {
        TypeNumber("1");
        Add(NumberPart("."));
        TypeNumber("5");
        Add(PlusToken.Instance);
        TypeNumber("2");

        AssertNode(Bin(PlusToken.Instance, Num(Double(1.5)), Num(Number.CreateUnsafe(2))));
    }

    [Test]
    public void ExponentNotationIsParsedToItsValue()
    {
        Paste([NumberPart("1E+5")]);
        Add(PlusToken.Instance);
        TypeNumber("1");

        AssertNode(Bin(PlusToken.Instance, Num(Number.CreateUnsafe(100000)), Num(Number.CreateUnsafe(1))));
    }

    [Test]
    public void LeadingZerosAreParsedToTheirNumericValue()
    {
        TypeNumber("00012");
        Add(PlusToken.Instance);
        TypeNumber("1");

        AssertNode(Bin(PlusToken.Instance, Num(Number.CreateUnsafe(12)), Num(Number.CreateUnsafe(1))));
    }

    [Test]
    public void ExponentOverflowIsRejectedAsUnparsableNumber()
    {
        Paste([NumberPart($"1E+{Number.MaxWholeDigits + 1}")]);
        Add(PlusToken.Instance);
        TypeNumber("1");

        Assert.That(Error(), Is.TypeOf<NumberFormatError>());
    }

    [Test]
    public void NumberTooLongForDoubleIsRejectedAsUnparsableNumber()
    {
        Paste([NumberPart("1.2.3")]);
        Add(PlusToken.Instance);
        TypeNumber("1");

        Assert.That(Error(), Is.TypeOf<NumberFormatError>());
    }

    [Test]
    public void DecimalSeparatorWithoutDigitsIsRejectedAsUnparsableNumber()
    {
        Add(NumberPart("."));
        Add(PlusToken.Instance);
        TypeNumber("1");

        Assert.That(Error(), Is.TypeOf<NumberFormatError>());
    }

    [Test]
    public void TrailingDecimalSeparatorIsAcceptedAsWholeNumber()
    {
        TypeNumber("5");
        Add(NumberPart("."));
        Add(PlusToken.Instance);
        TypeNumber("1");

        AssertNode(Bin(PlusToken.Instance, Num(Number.CreateUnsafe(5)), Num(Number.CreateUnsafe(1))));
    }

    [TestCaseSource(nameof(BinaryOperatorCases))]
    public void ExpressionEndingWithBinaryOperatorIsRejected(OperatorToken op)
    {
        TypeNumber("1");
        Add(op);

        Assert.That(Error(), Is.TypeOf<InvalidExpressionEnd>());
    }

    [Test]
    public void SingleAdditiveOperatorIsRejectedAsExpressionEnd()
    {
        Add(PlusToken.Instance);

        Assert.That(Error(), Is.TypeOf<InvalidExpressionEnd>());
    }

    [Test]
    public void SingleNegationOperatorIsRejectedAsExpressionEnd()
    {
        Add(MinusToken.Instance);

        Assert.That(Error(), Is.TypeOf<InvalidExpressionEnd>());
    }

    [TestCaseSource(nameof(MultiplicativeOperators))]
    public void SingleMultiplicativeOperatorIsRejectedAsInvalidUse(OperatorToken op)
    {
        Add(op);

        Assert.That(Error(), Is.EqualTo(new InvalidBinaryOperatorUse(op)));
    }

    [Test]
    public void SingleOpenBracketIsRejectedAsExpressionEnd()
    {
        Add(OpenBracketToken.Instance);

        Assert.That(Error(), Is.TypeOf<InvalidExpressionEnd>());
    }

    [TestCaseSource(nameof(LeftSideUnaryOperatorCases))]
    public void SingleLeftSideUnaryOperatorIsRejectedAsExpressionEnd(OperatorToken op)
    {
        Add(op);

        Assert.That(Error(), Is.TypeOf<InvalidExpressionEnd>());
    }

    [TestCaseSource(nameof(LeftSideUnaryOperatorCases))]
    public void LeftSideUnaryOperatorBeforeNumberFormsPrefixNode(OperatorToken op)
    {
        Add(op);
        TypeNumber("2");

        AssertNode(Pre(op, Num(Number.CreateUnsafe(2))));
    }

    [TestCaseSource(nameof(LeftSideUnaryOperatorCases))]
    public void LeftSideUnaryOperatorAfterNumberBecomesImplicitMultiplication(OperatorToken op)
    {
        TypeNumber("2");
        Add(op);
        TypeNumber("3");

        AssertNode(Bin(TimesToken.Instance,
            Num(Number.CreateUnsafe(2)), Pre(op, Num(Number.CreateUnsafe(3)))));
    }

    [TestCaseSource(nameof(MultiplicativeOperators))]
    public void MultiplicativeOperatorAfterLeftSideUnaryIsRejectedAsInvalidUse(OperatorToken op)
    {
        Add(SinToken.Instance);
        Add(op);

        Assert.That(Error(), Is.EqualTo(new InvalidBinaryOperatorUse(op)));
    }

    [Test]
    public void AdditiveOperatorAfterLeftSideUnaryIsRejectedAsExpressionEnd()
    {
        Add(SinToken.Instance);
        Add(PlusToken.Instance);

        Assert.That(Error(), Is.TypeOf<InvalidExpressionEnd>());
    }

    [TestCaseSource(nameof(MultiplicativeOperators))]
    public void MultiplicativeOperatorAfterBinaryOperatorIsRejectedAsInvalidUse(OperatorToken op)
    {
        TypeNumber("1");
        Add(TimesToken.Instance);
        Add(op);

        Assert.That(Error(), Is.EqualTo(new InvalidBinaryOperatorUse(op)));
    }

    [Test]
    public void GroupingChangesPrecedenceInTheTree()
    {
        TypeNumber("1");
        Add(PlusToken.Instance);
        Add(OpenBracketToken.Instance);
        TypeNumber("2");
        Add(PlusToken.Instance);
        TypeNumber("3");
        Add(ClosedBracketToken.Instance);
        Add(TimesToken.Instance);
        TypeNumber("4");

        AssertNode(Bin(PlusToken.Instance,
            Num(Number.CreateUnsafe(1)),
            Bin(TimesToken.Instance,
                Bin(PlusToken.Instance, Num(Number.CreateUnsafe(2)), Num(Number.CreateUnsafe(3))),
                Num(Number.CreateUnsafe(4)))));
    }

    [Test]
    public void NestedGroupingProducesTheInnerNode()
    {
        Add(OpenBracketToken.Instance);
        Add(OpenBracketToken.Instance);
        TypeNumber("1");
        Add(ClosedBracketToken.Instance);
        Add(ClosedBracketToken.Instance);

        AssertNode(Num(Number.CreateUnsafe(1)));
    }

    [Test]
    public void OpenBracketAfterNumberBecomesImplicitMultiplication()
    {
        TypeNumber("2");
        Add(OpenBracketToken.Instance);
        TypeNumber("3");
        Add(ClosedBracketToken.Instance);

        AssertNode(Bin(TimesToken.Instance,
            Num(Number.CreateUnsafe(2)), Num(Number.CreateUnsafe(3))));
    }

    [Test]
    public void NumberAfterClosedBracketBecomesImplicitMultiplication()
    {
        TypeNumber("2");
        Add(ClosedBracketToken.Instance);
        TypeNumber("3");

        AssertNode(Bin(TimesToken.Instance,
            Num(Number.CreateUnsafe(2)), Num(Number.CreateUnsafe(3))));
    }

    [Test]
    public void ClosedBracketAfterBinaryOperatorIsRejected()
    {
        TypeNumber("1");
        Add(PlusToken.Instance);
        Add(ClosedBracketToken.Instance);

        Assert.That(Error(), Is.TypeOf<InvalidGroupingEndOperatorUse>());
    }

    [Test]
    public void EmptyGroupingIsRejected()
    {
        TypeNumber("1");
        Add(PlusToken.Instance);
        Add(OpenBracketToken.Instance);
        Add(ClosedBracketToken.Instance);

        Assert.That(Error(), Is.TypeOf<ExpressionContainsEmptyGrouping>());
    }

    [Test]
    public void NestedEmptyGroupingIsRejected()
    {
        Add(OpenBracketToken.Instance);
        Add(OpenBracketToken.Instance);
        Add(ClosedBracketToken.Instance);

        Assert.That(Error(), Is.TypeOf<ExpressionContainsEmptyGrouping>());
    }

    [Test]
    public void ClosedBracketAfterLeftSideUnaryOperatorIsRejected()
    {
        Add(SinToken.Instance);
        Add(ClosedBracketToken.Instance);

        Assert.That(Error(), Is.TypeOf<InvalidGroupingEndOperatorUse>());
    }

    [Test]
    public void ClosedBracketAfterLeftSideUnaryOperatorInExpressionIsRejected()
    {
        TypeNumber("2");
        Add(PlusToken.Instance);
        Add(SinToken.Instance);
        Add(ClosedBracketToken.Instance);

        Assert.That(Error(), Is.TypeOf<InvalidGroupingEndOperatorUse>());
    }

    [Test]
    public void LeftSideUnaryOperatorAfterClosedBracketIsRejectedAsExpressionEnd()
    {
        Add(OpenBracketToken.Instance);
        TypeNumber("2");
        Add(ClosedBracketToken.Instance);
        Add(SinToken.Instance);

        Assert.That(Error(), Is.TypeOf<InvalidExpressionEnd>());
    }

    [Test]
    public void GroupingAtStartWithNumberIsNotEvaluated()
    {
        Add(ClosedBracketToken.Instance);
        TypeNumber("2");
        Add(OpenBracketToken.Instance);
        TypeNumber("3");
        Add(ClosedBracketToken.Instance);

        Assert.That(Error(), Is.TypeOf<ExpressionNotEvaluated>());
    }

    [Test]
    public void GroupingAfterImplicitlyMultipliedUnaryOperatorBecomesImplicitMultiplication()
    {
        TypeNumber("2");
        Add(SinToken.Instance);
        Add(OpenBracketToken.Instance);
        TypeNumber("3");
        Add(ClosedBracketToken.Instance);

        AssertNode(Bin(TimesToken.Instance,
            Num(Number.CreateUnsafe(2)), Pre(SinToken.Instance, Num(Number.CreateUnsafe(3)))));
    }

    [Test]
    public void UnclosedGroupingIsAccepted()
    {
        TypeNumber("1");
        Add(PlusToken.Instance);
        Add(OpenBracketToken.Instance);
        TypeNumber("2");

        AssertNode(Bin(PlusToken.Instance,
            Num(Number.CreateUnsafe(1)), Num(Number.CreateUnsafe(2))));
    }

    [Test]
    public void UnopenedGroupingIsAccepted()
    {
        TypeNumber("2");
        Add(TimesToken.Instance);
        TypeNumber("3");
        Add(ClosedBracketToken.Instance);

        AssertNode(Bin(TimesToken.Instance,
            Num(Number.CreateUnsafe(2)), Num(Number.CreateUnsafe(3))));
    }

    [Test]
    public void FactorialAfterNumberFormsPostfixNode()
    {
        TypeNumber("2");
        Add(ExclamationMarkToken.Instance);

        AssertNode(Post(ExclamationMarkToken.Instance, Num(Number.CreateUnsafe(2))));
    }

    [Test]
    public void RepeatedFactorialStacksPostfixNodes()
    {
        TypeNumber("2");
        Add(ExclamationMarkToken.Instance);
        Add(ExclamationMarkToken.Instance);

        AssertNode(Post(ExclamationMarkToken.Instance,
            Post(ExclamationMarkToken.Instance, Num(Number.CreateUnsafe(2)))));
    }

    [Test]
    public void FactorialAfterClosedBracketFormsPostfixNode()
    {
        Add(OpenBracketToken.Instance);
        TypeNumber("2");
        Add(ClosedBracketToken.Instance);
        Add(ExclamationMarkToken.Instance);

        AssertNode(Post(ExclamationMarkToken.Instance, Num(Number.CreateUnsafe(2))));
    }

    [Test]
    public void FactorialBeforeGroupingBecomesImplicitMultiplication()
    {
        TypeNumber("2");
        Add(ExclamationMarkToken.Instance);
        Add(OpenBracketToken.Instance);
        TypeNumber("3");
        Add(ClosedBracketToken.Instance);

        AssertNode(Bin(TimesToken.Instance,
            Post(ExclamationMarkToken.Instance, Num(Number.CreateUnsafe(2))),
            Num(Number.CreateUnsafe(3))));
    }

    [Test]
    public void FactorialBeforeMultiplicativeOperatorIsRejected()
    {
        Add(ExclamationMarkToken.Instance);
        Add(TimesToken.Instance);
        TypeNumber("1");

        Assert.That(Error(), Is.EqualTo(
            new InvalidRightSideUnaryOperatorUse(ExclamationMarkToken.Instance)));
    }

    [Test]
    public void MultiplicativeOperatorBeforeFactorialIsRejected()
    {
        TypeNumber("2");
        Add(TimesToken.Instance);
        Add(ExclamationMarkToken.Instance);

        Assert.That(Error(), Is.EqualTo(
            new InvalidRightSideUnaryOperatorUse(ExclamationMarkToken.Instance)));
    }

    [Test]
    public void NumberAfterFactorialBecomesImplicitMultiplication()
    {
        TypeNumber("2");
        Add(ExclamationMarkToken.Instance);
        TypeNumber("3");

        AssertNode(Bin(TimesToken.Instance,
            Post(ExclamationMarkToken.Instance, Num(Number.CreateUnsafe(2))),
            Num(Number.CreateUnsafe(3))));
    }

    [Test]
    public void ConstantAfterNumberBecomesImplicitMultiplication()
    {
        TypeNumber("2");
        Add(PiToken.Instance);

        AssertNode(Bin(TimesToken.Instance,
            Num(Number.CreateUnsafe(2)), Num(Number.Pi)));
    }

    [Test]
    public void ConstantBeforeNumberBecomesImplicitMultiplication()
    {
        Add(PiToken.Instance);
        TypeNumber("2");

        AssertNode(Bin(TimesToken.Instance,
            Num(Number.Pi), Num(Number.CreateUnsafe(2))));
    }

    [Test]
    public void ConsecutiveConstantsBecomeImplicitMultiplication()
    {
        Add(PiToken.Instance);
        Add(PiToken.Instance);

        AssertNode(Bin(TimesToken.Instance, Num(Number.Pi), Num(Number.Pi)));
    }

    [Test]
    public void NumberChainAroundConstantBecomesLeftAssociatedMultiplication()
    {
        TypeNumber("2");
        Add(PiToken.Instance);
        TypeNumber("3");

        AssertNode(Bin(TimesToken.Instance,
            Bin(TimesToken.Instance, Num(Number.CreateUnsafe(2)), Num(Number.Pi)),
            Num(Number.CreateUnsafe(3))));
    }

    [Test]
    public void ConstantChainBecomesLeftAssociatedMultiplication()
    {
        TypeNumber("3");
        Add(EToken.Instance);
        Add(EToken.Instance);
        Add(PlusToken.Instance);
        TypeNumber("1");

        AssertNode(Bin(PlusToken.Instance,
            Bin(TimesToken.Instance,
                Bin(TimesToken.Instance, Num(Number.CreateUnsafe(3)), Num(Number.E)),
                Num(Number.E)),
            Num(Number.CreateUnsafe(1))));
    }

    [Test]
    public void ConstantsSeparatedByOperatorAreNotMultiplied()
    {
        Add(PiToken.Instance);
        Add(PlusToken.Instance);
        Add(PiToken.Instance);

        AssertNode(Bin(PlusToken.Instance, Num(Number.Pi), Num(Number.Pi)));
    }

    [Test]
    public void ConstantAfterExplicitMultiplicationFormsSameNode()
    {
        TypeNumber("2");
        Add(TimesToken.Instance);
        Add(PiToken.Instance);

        AssertNode(Bin(TimesToken.Instance,
            Num(Number.CreateUnsafe(2)), Num(Number.Pi)));
    }

    [Test]
    public void LeftSideUnaryOperatorBetweenOperatorsKeepsItsOwnNode()
    {
        TypeNumber("2");
        Add(MinusToken.Instance);
        Add(SinToken.Instance);
        TypeNumber("1");

        AssertNode(Bin(MinusToken.Instance,
            Num(Number.CreateUnsafe(2)), Pre(SinToken.Instance, Num(Number.CreateUnsafe(1)))));
    }
}
