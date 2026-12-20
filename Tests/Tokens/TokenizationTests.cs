using Essentials.Calculator;
using NumberValue = Essentials.Numerics.Number;

namespace Tests.Tokens;

[TestFixture]
public class TokenizationTests
{
    private TokenSession _session;

    [SetUp]
    public void Setup() => _session = new TokenSession();

    private static IEnumerable<TestCaseData> AllOperators() =>
        TokenSession.AllOperatorTokens.Select(op => new TestCaseData(op)
            .SetName($"{{m}}(Operator:{op.Value})"));

    private NumberToken Number(string value) => _session.Number(value);

    private NumberToken DecimalSeparatorToken() => _session.DecimalSeparatorToken();

    private void TypeNumber(string digits) => _session.TypeNumber(digits);

    private (string Text, int Position) Add(IToken token) => _session.Add(token);

    private (string Text, int Position) Remove() => _session.Remove();

    private (string Text, int Position) Paste(IReadOnlyList<IToken> sequence) => _session.Paste(sequence);

    private string CurrentText => _session.RenderedText();

    private void MoveCursorTo(int displayPosition) => _session.MoveCursorTo(displayPosition);

    private bool IsAfterThousandSeparator(string text, int position) =>
        position > 0 && text[position - 1] == _session.ThousandSeparator.Character;

    [Test]
    public void TokensAreExposedInInsertionOrder()
    {
        TypeNumber("12");
        Add(PlusToken.Instance);
        TypeNumber("34");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(_session, Has.Count.EqualTo(3));
            Assert.That(_session[0], Is.TypeOf<NumberToken>());
            Assert.That(_session[0].Value, Is.EqualTo("12"));
            Assert.That(_session[1], Is.SameAs(PlusToken.Instance));
            Assert.That(_session[2], Is.TypeOf<NumberToken>());
            Assert.That(_session[2].Value, Is.EqualTo("34"));
            Assert.That(_session.TokenValues,
                Is.EqualTo(["12", "+", "34"]));
        }
    }

    [Test]
    public void ClearEmptiesTokenList()
    {
        TypeNumber("12");
        Add(PlusToken.Instance);
        TypeNumber("34");

        _session.Clear();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(_session, Is.Empty);
            Assert.That(CurrentText, Is.Empty);
        }
    }

    [Test]
    public void TypingDigitsBuildsSingleNumberToken()
    {
        var first = Add(NumberToken.One);
        var second = Add(NumberToken.Two);
        var third = Add(NumberToken.Three);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(first.Text, Is.EqualTo("1"));
            Assert.That(first.Position, Is.EqualTo(1));
            Assert.That(second.Text, Is.EqualTo("12"));
            Assert.That(second.Position, Is.EqualTo(2));
            Assert.That(third.Text, Is.EqualTo("123"));
            Assert.That(third.Position, Is.EqualTo(3));
            Assert.That(_session.Count, Is.EqualTo(1));
            Assert.That(_session[0].Value, Is.EqualTo("123"));
        }
    }

    [Test]
    public void GroupingCountsBackwardsFromTheEndOfTheIntegerPart()
    {
        TypeNumber("1234");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(CurrentText, Is.EqualTo("1 234"));
            Assert.That(_session.DisplayPosition, Is.EqualTo(5));
        }
    }

    [Test]
    public void GroupingKeepsFirstGroupOfOneOrThreeDigits()
    {
        TypeNumber("131231");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(CurrentText, Is.EqualTo("131 231"));
            Assert.That(_session.DisplayPosition, Is.EqualTo(7));
            Assert.That(_session.Count, Is.EqualTo(1));
        }
    }

    [Test]
    public void TypingInsideNumberInsertsDigitIntoTheSameToken()
    {
        TypeNumber("123456");
        MoveCursorTo(2);

        var (text, position) = Add(NumberToken.Nine);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.EqualTo("1 293 456"));
            Assert.That(position, Is.EqualTo(4));
            Assert.That(_session.Count, Is.EqualTo(1));
            Assert.That(_session[0].Value, Is.EqualTo("1293456"));
        }
    }

    [Test]
    public void CursorAfterThousandSeparatorSnapsBackBeforeInsertion()
    {
        TypeNumber("123456");
        MoveCursorTo(4);

        Assert.That(_session.DisplayPosition, Is.EqualTo(3));

        var (text, position) = Add(NumberToken.Nine);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.EqualTo("1 239 456"));
            Assert.That(position, Is.EqualTo(6));
            Assert.That(_session.DisplayPosition, Is.EqualTo(5));
            Assert.That(_session[0].Value, Is.EqualTo("1239456"));
        }
    }

    [Test]
    public void TypingAtStartOfNumberExtendsIt()
    {
        TypeNumber("1234");
        MoveCursorTo(0);

        var (text, position) = Add(NumberToken.Nine);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.EqualTo("91 234"));
            Assert.That(position, Is.EqualTo(1));
            Assert.That(_session.Count, Is.EqualTo(1));
        }
    }

    [Test]
    public void TypingOperatorInsideNumberSplitsItInTwoNumbers()
    {
        TypeNumber("123456");
        MoveCursorTo(2);
        Add(PlusToken.Instance);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(CurrentText, Is.EqualTo("12+3 456"));
            Assert.That(_session.Count, Is.EqualTo(3));
            Assert.That(_session[0].Value, Is.EqualTo("12"));
            Assert.That(_session[1], Is.SameAs(PlusToken.Instance));
            Assert.That(_session[2].Value, Is.EqualTo("3456"));
        }
    }

    [TestCaseSource(nameof(AllOperators))]
    public void OperatorBetweenNumbersIsInsertedWithNumbersOnBothSides(OperatorToken op)
    {
        var beforeOperator = Add(Number("12"));
        var withOperator = Add(op);
        var afterOperator = Add(Number("34"));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(beforeOperator.Position, Is.EqualTo(2));
            Assert.That(withOperator.Text, Is.EqualTo("12" + op.Value));
            Assert.That(withOperator.Position, Is.EqualTo(2 + op.Value.Length));
            Assert.That(afterOperator.Text, Is.EqualTo("12" + op.Value + "34"));
            Assert.That(afterOperator.Position, Is.EqualTo(2 + op.Value.Length + 2));
            Assert.That(_session, Has.Count.EqualTo(3));
            Assert.That(_session[1], Is.SameAs(op));
        }
    }

    [TestCaseSource(nameof(AllOperators))]
    public void CursorInsideOperatorSnapsToNearestBoundary(OperatorToken op)
    {
        Add(Number("12"));
        Add(op);
        Add(Number("34"));

        for (var displayOffset = 1; displayOffset <= op.Value.Length; displayOffset++)
        {
            MoveCursorTo(2 + displayOffset);

            var snapsBeforeOperator = displayOffset <= op.Value.Length / 2;

            Assert.That(_session.DisplayPosition,
                Is.EqualTo(snapsBeforeOperator ? 2 : 2 + op.Value.Length),
                $"cursor {displayOffset} character(s) into '{op.Value}'");
        }
    }

    [Test]
    public void TypingBeforeOperatorMergesIntoPreviousNumber()
    {
        TypeNumber("123");
        Add(PlusToken.Instance);
        MoveCursorTo(3);

        var (text, position) = Add(NumberToken.Four);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.EqualTo("1 234+"));
            Assert.That(position, Is.EqualTo(5));
            Assert.That(_session, Has.Count.EqualTo(2));
            Assert.That(_session[0].Value, Is.EqualTo("1234"));
        }
    }

    [Test]
    public void TypingBeforeOperatorAtStartOfInputInsertsNewNumberToken()
    {
        Add(PlusToken.Instance);
        MoveCursorTo(0);

        var (text, position) = Add(NumberToken.Four);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.EqualTo("4+"));
            Assert.That(position, Is.EqualTo(1));
            Assert.That(_session, Has.Count.EqualTo(2));
            Assert.That(_session[0].Value, Is.EqualTo("4"));
        }
    }

    [Test]
    public void OperatorAfterOperatorStartsNegativeNumber()
    {
        TypeNumber("5");
        Add(TimesToken.Instance);

        var afterSign = Add(MinusToken.Instance);
        var afterDigit = Add(NumberToken.Three);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(afterSign.Text, Is.EqualTo("5×-"));
            Assert.That(afterSign.Position, Is.EqualTo(3));
            Assert.That(afterDigit.Text, Is.EqualTo("5×-3"));
            Assert.That(afterDigit.Position, Is.EqualTo(4));
            Assert.That(_session.TokenValues, Is.EqualTo(["5", "×", "-", "3"]));
        }
    }

    [Test]
    public void MultiCharOperatorAfterOperatorStartsNegativeArgument()
    {
        Add(Number("12"));
        Add(SinToken.Instance);

        var afterSign = Add(MinusToken.Instance);
        var afterDigit = Add(NumberToken.Three);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(afterSign.Text, Is.EqualTo("12sin-"));
            Assert.That(afterSign.Position, Is.EqualTo(6));
            Assert.That(afterDigit.Text, Is.EqualTo("12sin-3"));
            Assert.That(afterDigit.Position, Is.EqualTo(7));
            Assert.That(_session.TokenValues, Is.EqualTo(["12", "sin", "-", "3"]));
        }
    }

    [Test]
    public void OperatorTypedOnFirstHalfOfOperatorIsInsertedInFrontOfIt()
    {
        TypeNumber("5");
        Add(TimesToken.Instance);
        MoveCursorTo(1);

        var (text, position) = Add(PlusToken.Instance);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.EqualTo("5+×"));
            Assert.That(position, Is.EqualTo(2));
            Assert.That(_session.TokenValues, Is.EqualTo(["5", "+", "×"]));
        }
    }

    [Test]
    public void DigitTypedBeforeSignStartsNewNumberToken()
    {
        Add(Number("12"));
        Add(SinToken.Instance);
        Add(MinusToken.Instance);
        Add(NumberToken.Three);
        MoveCursorTo(5);

        var (text, position) = Add(NumberToken.Three);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.EqualTo("12sin3-3"));
            Assert.That(position, Is.EqualTo(6));
            Assert.That(_session.TokenValues,
                Is.EqualTo(["12", "sin", "3", "-", "3"]));
        }
    }

    [Test]
    public void DigitTypedInSecondHalfOfOperatorMovesInFrontOfFollowingSign()
    {
        Add(Number("12"));
        Add(SinToken.Instance);
        Add(MinusToken.Instance);
        Add(NumberToken.Three);
        MoveCursorTo(4);

        var (text, position) = Add(NumberToken.Four);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.EqualTo("12sin4-3"));
            Assert.That(position, Is.EqualTo(6));
            Assert.That(_session.TokenValues,
                Is.EqualTo(["12", "sin", "4", "-", "3"]));
        }
    }

    [Test]
    public void DigitTypedInSecondHalfOfOperatorMergesIntoNumberOnTheRight()
    {
        Add(Number("12"));
        Add(SinToken.Instance);
        Add(Number("34"));
        MoveCursorTo(4);

        var (text, position) = Add(NumberToken.Three);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.EqualTo("12sin334"));
            Assert.That(position, Is.EqualTo(6));
            Assert.That(_session, Has.Count.EqualTo(3));
            Assert.That(_session[2].Value, Is.EqualTo("334"));
        }
    }

    [TestCase(DecimalSeparator.Period, ".")]
    [TestCase(DecimalSeparator.Comma, ",")]
    public void DecimalSeparatorEndsTheIntegerPartThatIsGrouped(
        DecimalSeparator decimalSeparator, string separator)
    {
        _session.DecimalSeparator = decimalSeparator;
        TypeNumber("1234567");
        Add(DecimalSeparatorToken());

        var withSeparator = Add(NumberToken.Five);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(withSeparator.Text, Is.EqualTo($"1 234 567{separator}5"));
            Assert.That(withSeparator.Position, Is.EqualTo(11));
        }
    }

    [TestCase(DecimalSeparator.Period)]
    [TestCase(DecimalSeparator.Comma)]
    public void DecimalSeparatorIsRenderedAccordingToSettings(DecimalSeparator decimalSeparator)
    {
        _session.DecimalSeparator = decimalSeparator;
        TypeNumber("1234567");
        Add(DecimalSeparatorToken());

        var (text, position) = Add(NumberToken.Five);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.EqualTo(decimalSeparator == DecimalSeparator.Comma
                ? "1 234 567,5"
                : "1 234 567.5"));
            Assert.That(position, Is.EqualTo(11));
            Assert.That(_session[0].Value, Is.EqualTo("1234567" + (char)decimalSeparator + "5"));
            Assert.That(_session, Has.Count.EqualTo(1));
        }
    }

    [TestCase(ThousandSeparator.Space, "1 234 567")]
    [TestCase(ThousandSeparator.Comma, "1,234,567")]
    [TestCase(ThousandSeparator.Period, "1.234.567")]
    public void ThousandSeparatorIsRenderedAccordingToSettings(ThousandSeparator thousandSeparator,
        string expectedText)
    {
        _session.ThousandSeparator = thousandSeparator;
        TypeNumber("1234567");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(CurrentText, Is.EqualTo(expectedText));
            Assert.That(_session.DisplayPosition, Is.EqualTo(9));
        }
    }

    [Test]
    public void PastingIntoNumberMergesOnlyTheFirstTokenOfTheSequence()
    {
        TypeNumber("56");

        var (text, position) = Paste([Number("12"), PlusToken.Instance, Number("34")]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.EqualTo("5 612+34"));
            Assert.That(position, Is.EqualTo(8));
            Assert.That(_session, Has.Count.EqualTo(3));
            Assert.That(_session[0].Value, Is.EqualTo("5612"));
            Assert.That(_session[1].Value, Is.EqualTo("+"));
            Assert.That(_session[2].Value, Is.EqualTo("34"));
        }
    }

    [Test]
    public void DigitIsRejectedWhenNumberAlreadyHasMaxWholeDigits()
    {
        var full = new string('1', NumberValue.MaxWholeDigits);
        TypeNumber(full);
        Add(PlusToken.Instance);

        var before = CurrentText;
        MoveCursorTo(before.Length - 2);

        var (text, position) = Add(NumberToken.Four);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.EqualTo(before));
            Assert.That(position, Is.EqualTo(before.Length - 2));
            Assert.That(_session, Has.Count.EqualTo(2));
            Assert.That(_session[0].Value, Is.EqualTo(full));
        }
    }

    [Test]
    public void DecimalPartDoesNotCountTowardMaxWholeDigits()
    {
        var whole = new string('1', NumberValue.MaxWholeDigits);
        TypeNumber(whole);
        Add(DecimalSeparatorToken());
        TypeNumber("5");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(_session.TokenValues, Is.EqualTo([whole + ".5"]));
            Assert.That(_session, Has.Count.EqualTo(1));
        }
    }

    [Test]
    public void DigitIsRejectedInFrontOfOperatorWhenNumberOnTheLeftIsFull()
    {
        var full = new string('1', NumberValue.MaxWholeDigits);
        TypeNumber(full);
        Add(PlusToken.Instance);

        var before = CurrentText;
        MoveCursorTo(before.Length - 1);

        var (text, position) = Add(NumberToken.Four);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.EqualTo(before));
            Assert.That(position, Is.EqualTo(before.Length - 1));
            Assert.That(_session.TokenValues,
                Is.EqualTo([full, "+"]));
        }
    }

    [Test]
    public void DigitIsRejectedInSecondHalfOfOperatorWhenNumberOnTheRightIsFull()
    {
        var full = new string('1', NumberValue.MaxWholeDigits);
        TypeNumber("12");
        Add(SinToken.Instance);
        TypeNumber(full);

        var before = CurrentText;
        MoveCursorTo(4);

        var (text, position) = Add(NumberToken.Four);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.EqualTo(before));
            Assert.That(position, Is.EqualTo(5));
            Assert.That(_session.TokenValues,
                Is.EqualTo(["12", "sin", full]));
        }
    }

    [Test]
    public void PasteOfNumberWithMaxWholeDigitsIsAccepted()
    {
        var full = new string('1', NumberValue.MaxWholeDigits);
        TypeNumber("12");
        Add(PlusToken.Instance);

        var (text, position) = Paste([Number(full)]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(position, Is.EqualTo(text.Length));
            Assert.That(_session.TokenValues, Is.EqualTo(["12", "+", full]));
        }
    }

    [Test]
    public void PasteOfNumberExceedingMaxWholeDigitsIsRejected()
    {
        var tooLong = Number(new string('9', NumberValue.MaxWholeDigits + 1));

        var (text, position) = Paste([tooLong]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(_session, Is.Empty);
            Assert.That(text, Is.Empty);
            Assert.That(position, Is.Zero);
        }
    }

    [Test]
    public void PasteMergingNumbersIsRejectedWhenResultExceedsMaxWholeDigits()
    {
        TypeNumber("12345678");
        Add(SinToken.Instance);
        TypeNumber("87654321");
        Add(SinToken.Instance);
        TypeNumber("87654321");
        MoveCursorTo(12);
        Remove();
        MoveCursorTo(22);
        Remove();
        MoveCursorTo(10);

        var before = CurrentText;
        var (text, position) = Paste(
            [Number(new string('5', NumberValue.MaxWholeDigits))]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.EqualTo(before));
            Assert.That(position, Is.EqualTo(10));
            Assert.That(_session.TokenValues,
                Is.EqualTo(["12345678", "87654321", "87654321"]));
        }
    }

    [Test]
    public void RemoveOnEmptyInputKeepsPositionAtZero()
    {
        var (text, position) = Remove();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.Empty);
            Assert.That(position, Is.Zero);
            Assert.That(_session.Count, Is.Zero);
        }
    }

    [Test]
    public void RemoveDeletesDigitBeforeCursor()
    {
        TypeNumber("1234");

        var (text, position) = Remove();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.EqualTo("123"));
            Assert.That(position, Is.EqualTo(3));
        }
    }

    [Test]
    public void RemoveDeletesSoleDigit()
    {
        TypeNumber("1");

        var (text, position) = Remove();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.Empty);
            Assert.That(position, Is.Zero);
            Assert.That(_session.Count, Is.Zero);
        }
    }

    [Test]
    public void RemoveMergesNumbersSeparatedByOperator()
    {
        TypeNumber("9");
        Add(PlusToken.Instance);
        TypeNumber("34");
        MoveCursorTo(2);

        var (text, position) = Remove();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.EqualTo("934"));
            Assert.That(position, Is.EqualTo(1));
            Assert.That(_session, Has.Count.EqualTo(1));
            Assert.That(_session[0].Value, Is.EqualTo("934"));
        }
    }

    [Test]
    public void RemoveMergesNumbersWhenResultReachesMaxWholeDigits()
    {
        var half = new string('1', NumberValue.MaxWholeDigits / 2);
        TypeNumber(half);
        Add(PlusToken.Instance);
        TypeNumber(half);

        var before = CurrentText;
        var secondNumberStart = before.IndexOf('+') + 1;
        MoveCursorTo(secondNumberStart);

        var (_, position) = Remove();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(position, Is.EqualTo(before.IndexOf('+')));
            Assert.That(_session.TokenValues,
                Is.EqualTo([half + half]));
        }
    }

    [Test]
    public void RemoveAtStartOfNumberAfterNumberRemovesWholePreviousToken()
    {
        TypeNumber("99");
        Add(SinToken.Instance);
        TypeNumber("34");
        MoveCursorTo(4);
        Remove();
        MoveCursorTo(2);

        var (text, position) = Remove();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.EqualTo("34"));
            Assert.That(position, Is.Zero);
            Assert.That(_session, Has.Count.EqualTo(1));
        }
    }

    [Test]
    public void RemoveBeforeOperatorDeletesLastDigitOfPreviousNumber()
    {
        TypeNumber("12");
        Add(PlusToken.Instance);
        MoveCursorTo(2);

        var (text, position) = Remove();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.EqualTo("1+"));
            Assert.That(position, Is.EqualTo(1));
            Assert.That(_session[0].Value, Is.EqualTo("1"));
        }
    }

    [Test]
    public void RemoveAtEndOfMultiCharOperatorRemovesWholeOperator()
    {
        TypeNumber("12");
        Paste([SinToken.Instance, Number("34")]);

        MoveCursorTo(4);
        var (text, position) = Remove();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.EqualTo("1234"));
            Assert.That(position, Is.EqualTo(2));
            Assert.That(_session, Has.Count.EqualTo(2));
            Assert.That(_session[1].Value, Is.EqualTo("34"));
        }
    }

    [Test]
    public void RemoveBeforeOperatorRemovesPreviousMultiCharOperator()
    {
        Paste([SinToken.Instance, PlusToken.Instance]);
        MoveCursorTo(3);

        var (text, position) = Remove();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.EqualTo("+"));
            Assert.That(position, Is.Zero);
            Assert.That(_session, Has.Count.EqualTo(1));
            Assert.That(_session[0], Is.SameAs(PlusToken.Instance));
        }
    }

    [TestCase("1E+15", 2, "1+15", 1)]
    [TestCase("1E+15", 3, "1E15", 2)]
    public void RemoveInFrontOfExponentMarkerSplitsMantissaFromExponent(
        string pastedValue, int removePosition, string expectedText, int expectedPosition)
    {
        Paste([Number(pastedValue)]);
        MoveCursorTo(removePosition);

        var (text, position) = Remove();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.EqualTo(expectedText));
            Assert.That(position, Is.EqualTo(expectedPosition));
        }
    }

    [Test]
    public void ExponentNumbersGroupOnlyTheMantissaIntegerPart()
    {
        var (text, position) = Paste([Number("1234567E+15")]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.EqualTo("1 234 567E+15"));
            Assert.That(position, Is.EqualTo(13));
            Assert.That(_session, Has.Count.EqualTo(1));
        }
    }

    [Test]
    public void PasteIntoEmptyInputInsertsAllTokens()
    {
        var (text, position) = Paste([Number("12"), PlusToken.Instance, Number("34")]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.EqualTo("12+34"));
            Assert.That(position, Is.EqualTo(5));
            Assert.That(_session, Has.Count.EqualTo(3));
        }
    }

    [Test]
    public void PasteEmptySequenceKeepsCaretPosition()
    {
        TypeNumber("12");

        var (text, position) = Paste([]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.EqualTo("12"));
            Assert.That(position, Is.EqualTo(2));
            Assert.That(_session, Has.Count.EqualTo(1));
        }
    }

    [Test]
    public void PasteMergesWithNumberToTheLeft()
    {
        Paste([Number("12"), PlusToken.Instance, Number("34")]);
        MoveCursorTo(5);

        var (text, position) = Paste([Number("5")]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.EqualTo("12+345"));
            Assert.That(position, Is.EqualTo(6));
            Assert.That(_session, Has.Count.EqualTo(3));
            Assert.That(_session[2].Value, Is.EqualTo("345"));
        }
    }

    [Test]
    public void PasteWithCaretInSecondHalfOfOperatorMergesWithTheNumberOnItsRight()
    {
        TypeNumber("12");
        Add(SinToken.Instance);
        TypeNumber("34");
        MoveCursorTo(4);

        var (text, position) = Paste([Number("5")]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.EqualTo("12sin534"));
            Assert.That(position, Is.EqualTo(6));
            Assert.That(_session, Has.Count.EqualTo(3));
            Assert.That(_session[0], Is.EqualTo(Number("12")));
            Assert.That(_session[1], Is.EqualTo(SinToken.Instance));
            Assert.That(_session[2], Is.EqualTo(Number("534")));
        }
    }

    [Test]
    public void PasteMergesWithNumbersOnBothSides()
    {
        Paste([Number("2"), SinToken.Instance, Number("3")]);
        MoveCursorTo(4);
        Remove();
        MoveCursorTo(2);

        var (text, position) = Paste([PlusToken.Instance, Number("7")]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.EqualTo("23+7"));
            Assert.That(position, Is.EqualTo(4));
            Assert.That(_session, Has.Count.EqualTo(3));
        }
    }

    [Test]
    public void PastingNextToAFullNumberIsRejectedWhenItDoesNotFit()
    {
        var almostFull = new string('9', NumberValue.MaxWholeDigits - 1);
        TypeNumber(almostFull);

        var before = CurrentText;
        var (text, position) = Paste([Number("12"), PlusToken.Instance, Number("34")]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.EqualTo(before));
            Assert.That(position, Is.EqualTo(before.Length));
            Assert.That(_session.TokenValues,
                Is.EqualTo([almostFull]));
        }
    }

    [Test]
    public void PasteAfterOperatorInsertsNewNumberToken()
    {
        TypeNumber("12");
        Add(SinToken.Instance);

        var (text, position) = Paste([Number("34")]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.EqualTo("12sin34"));
            Assert.That(position, Is.EqualTo(7));
            Assert.That(_session, Has.Count.EqualTo(3));
        }
    }

    [Test]
    public void CursorSnapsBehindEveryThousandSeparator()
    {
        TypeNumber("1234567");
        var displayLength = CurrentText.Length;

        for (var displayPosition = 0; displayPosition <= displayLength; displayPosition++)
        {
            MoveCursorTo(displayPosition);

            Assert.That(_session.DisplayPosition,
                Is.EqualTo(displayPosition > 0 && IsAfterThousandSeparator(CurrentText,
                    displayPosition)
                    ? displayPosition - 1
                    : displayPosition),
                $"cursor at display position {displayPosition} of '{CurrentText}'");
        }
    }

    [TestCase("-12", "-12")]
    [TestCase("-123", "-123")]
    [TestCase("-1234", "-1 234")]
    [TestCase("-123456", "-123 456")]
    [TestCase("-123456.75", "-123 456.75")]
    [TestCase("-123456789", "-123 456 789")]
    public void NegativeNumberIsGroupedWithoutCountingTheSign(string value, string expectedText)
    {
        var (text, position) = Add(Number(value));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.EqualTo(expectedText));
            Assert.That(position, Is.EqualTo(expectedText.Length));
        }
    }

    [TestCase("-123")]
    [TestCase("-1234")]
    [TestCase("-12345")]
    [TestCase("-123456.75")]
    public void DigitIsInsertedAtTheCursorInsideANegativeNumber(string value)
    {
        Add(Number(value));
        var displayLength = CurrentText.Length;

        for (var displayPosition = 1; displayPosition <= displayLength; displayPosition++)
        {
            _session.Clear();
            Add(Number(value));
            var tokenOffset = CurrentText[..displayPosition].Replace(" ", string.Empty).Length;
            MoveCursorTo(displayPosition);

            Add(NumberToken.Nine);

            Assert.That(string.Concat(_session.TokenValues),
                Is.EqualTo(value.Insert(tokenOffset, "9")),
                $"cursor at display position {displayPosition}");
        }
    }

    [TestCase("1E5", 2, "15")]
    [TestCase("AE", 2, "A")]
    [TestCase("E5", 1, "5")]
    public void RemovingAnEWithoutASignKeepsASingleNumber(
        string value, int cursorPosition, string expected)
    {
        Add(Number(value));
        MoveCursorTo(cursorPosition);

        var (text, position) = Remove();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.EqualTo(expected));
            Assert.That(position, Is.EqualTo(cursorPosition - 1));
            Assert.That(_session.TokenValues, Is.EqualTo([expected]));
        }
    }

    [TestCase("2+5", "-3", "2+5-3", "4")]
    [TestCase("12", "-3", "12-3", "9")]
    public void NegativeNumberInsertedAfterDigitsIsSubtracted(
        string source, string inserted, string expectedText, string expectedValue)
    {
        _session.Type(source);

        var (text, position) = Add(Number(inserted));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.EqualTo(expectedText));
            Assert.That(position, Is.EqualTo(expectedText.Length));
            Assert.That(_session.Value(), Is.EqualTo(NumberValue.Parse(expectedValue)));
        }
    }

    [Test]
    public void DigitInsertedBeforeANegativeNumberMakesASubtraction()
    {
        Add(Number("-5"));
        MoveCursorTo(0);

        Add(NumberToken.Three);

        Assert.That(_session.TokenValues, Is.EqualTo(["3", "-", "5"]));
    }

    [Test]
    public void RemovingTheDigitsOfANegativeNumberLeavesAMinusOperator()
    {
        Add(Number("-5"));

        Remove();

        Assert.That(_session[0], Is.SameAs(MinusToken.Instance));
    }

    [Test]
    public void RemovingTheOperatorBeforeANegativeNumberMakesASubtraction()
    {
        TypeNumber("5");
        Add(TimesToken.Instance);
        Paste([Number("-3")]);
        MoveCursorTo(2);

        Remove();

        Assert.That(_session.TokenValues, Is.EqualTo(["5", "-", "3"]));
    }

    [TestCase(0, "3+412", 3)]
    [TestCase(1, "13+42", 4)]
    [TestCase(2, "123+4", 5)]
    public void ExpressionIsInsertedAtTheCursorInsideANumber(
        int cursorPosition, string expectedText, int expectedPosition)
    {
        TypeNumber("12");
        MoveCursorTo(cursorPosition);

        var (text, position) = Paste([Number("3"), PlusToken.Instance, Number("4")]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.EqualTo(expectedText));
            Assert.That(position, Is.EqualTo(expectedPosition));
        }
    }

    [Test]
    public void ExpressionIsInsertedBeforeAnOperatorAtTheCursor()
    {
        _session.Type("(12)");
        MoveCursorTo(0);

        Paste([Number("3"), TimesToken.Instance]);

        Assert.That(_session.TokenValues, Is.EqualTo(["3", "×", "(", "12", ")"]));
    }

    [TestCase(ThousandSeparator.Period)]
    [TestCase(ThousandSeparator.Space)]
    public void ChangingTheDecimalSeparatorKeepsTheValue(ThousandSeparator thousandSeparator)
    {
        _session.Type("1.5+1");
        _session.DecimalSeparator = DecimalSeparator.Comma;
        _session.ThousandSeparator = thousandSeparator;

        using (Assert.EnterMultipleScope())
        {
            Assert.That(CurrentText, Is.EqualTo("1,5+1"));
            Assert.That(_session.Value(), Is.EqualTo(NumberValue.Parse("2.5",
                System.Globalization.CultureInfo.InvariantCulture)));
        }
    }

    [Test]
    public void RemovingAfterClearDoesNothing()
    {
        _session.Type("12+3");
        _session.Clear();

        Assert.That(Remove().Text, Is.Empty);
    }

    [Test]
    public void LongResultIsAcceptedAndCanBeContinued()
    {
        var binaryResult = new string('1', NumberValue.MaxWholeDigits * 3);
        Add(Number(binaryResult));

        Add(PlusToken.Instance);

        Assert.That(_session.TokenValues, Is.EqualTo([binaryResult, "+"]));
    }

    [TestCase(0)]
    [TestCase(2)]
    public void OperatorNextToANumberKeepsItsToken(int cursorPosition)
    {
        Add(Number("12"));
        var existing = _session[0];
        MoveCursorTo(cursorPosition);

        Add(PlusToken.Instance);

        Assert.That(_session[cursorPosition == 0 ? 1 : 0], Is.SameAs(existing));
    }

    [TestCase("12345E00", "12 345 E00")]
    [TestCase("1E5", "1E5")]
    [TestCase("E00000", "E00 000")]
    [TestCase("-1E2345.8E", "-1E2 345.8E")]
    public void HexadecimalEIsGroupedAsADigit(string value, string expectedText)
    {
        _session.NumeralSystem = Essentials.Numerics.NumeralSystem.Hexadecimal;

        var (text, position) = Add(Number(value));
        MoveCursorTo(text.Length);
        Add(NumberToken.Nine);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.EqualTo(expectedText));
            Assert.That(position, Is.EqualTo(expectedText.Length));
            Assert.That(string.Concat(_session.TokenValues), Is.EqualTo(value + "9"));
        }
    }

    [Test]
    public void ConvertNumbersReplacesOnlyNumberTokens()
    {
        TypeNumber("255");
        Add(PlusToken.Instance);
        TypeNumber("16");

        var (text, position) = _session.ConvertNumbers(number => number.Value switch
        {
            "255" => Number("FF"),
            "16" => Number("10"),
            _ => number
        });

        using (Assert.EnterMultipleScope())
        {
            Assert.That(_session.TokenValues, Is.EqualTo(["FF", "+", "10"]));
            Assert.That(_session[1], Is.SameAs(PlusToken.Instance));
            Assert.That(text, Is.EqualTo("FF+10"));
            Assert.That(position, Is.EqualTo(text.Length));
        }
    }

    [Test]
    public void ConvertNumbersKeepsCursorInsideTheConvertedNumber()
    {
        TypeNumber("100000");
        MoveCursorTo(2);

        var (text, position) = _session.ConvertNumbers(_ => Number("186A0"));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.EqualTo("18 6A0"));
            Assert.That(position, Is.EqualTo(3));
        }
    }

    [Test]
    public void ConvertNumbersOnEmptyInputDoesNothing()
    {
        var (text, position) = _session.ConvertNumbers(
            _ => throw new AssertionException("No number token to convert."));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.Empty);
            Assert.That(position, Is.Zero);
        }
    }

    [Test]
    public void WithoutThousandSeparatorDigitsAreUngroupedAndTheCursorMapsDirectly()
    {
        _session.ThousandSeparator = ThousandSeparator.None;
        TypeNumber("1234567");
        MoveCursorTo(3);

        var (text, position) = Add(NumberToken.Nine);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text, Is.EqualTo("12394567"));
            Assert.That(position, Is.EqualTo(4));
            Assert.That(_session.TokenValues, Is.EqualTo(["12394567"]));
        }
    }
}
