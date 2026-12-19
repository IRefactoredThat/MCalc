using Calculator.ExpressionComposition;
using Calculator.ExpressionModel;
using Essentials.Calculator;
using Essentials.ErrorType;
using Essentials.Numerics;
using Essentials.ResultType;
using Tests.Tokens;

namespace Tests.Nodes;

[TestFixture]
public class IncrementalParsingTests
{
    private static IEnumerable<string> Sources =>
    [
        "1",
        "12",
        "1+2",
        "1+2+3+4+5",
        "1-2*3/4%5^6",
        "sin(1)+2*(3-4)^2%5!+sqrt(6)/7",
        "2(3+4)(5)!",
        "(1+2)(3+4)",
        "1+(2*(3+4))",
        "sin(1)+cos(2)*tan(3)",
        "2)3+4",
        "-1+-2*-3",
        "5!",
        "1.5+2.5",
        "p+E",
        "1+",
        "1+(2*",
        "((1+2)",
        "1++2",
        ")2",
        "1+2)*3"
    ];

    private static IToken[] Snapshot(TokenSession session) =>
        [.. Enumerable.Range(0, session.Count).Select(index => session[index])];

    private static void AssertMatchesFullParse(TokenSession session, string context)
    {
        var tokens = Snapshot(session);

        // Check against full parse
        var expected = new ExpressionEngine().Parse(tokens, session.Info);
        var actual = session.Parse();

        AssertResult(expected, actual,
            $"{context} [{string.Join(" ", tokens.Select(token => token.Value))}]");
    }

    private static ExpressionNode ParsedNode(Result<ExpressionNode> result)
    {
        ExpressionNode? node = null;

        result.Switch(parsed => node = parsed, _ => { });

        Assert.That(node, Is.Not.Null, "Expected a node");
        return node!;
    }

    private static void AssertResult(
        Result<ExpressionNode> expected, Result<ExpressionNode> actual, string context)
    {
        ExpressionNode? expectedNode = null;
        Error? expectedError = null;
        expected.Switch(node => expectedNode = node, error => expectedError = error);

        ExpressionNode? actualNode = null;
        Error? actualError = null;
        actual.Switch(node => actualNode = node, error => actualError = error);

        Assert.That(actualNode is not null, Is.EqualTo(expectedNode is not null),
            $"{context}: success mismatch");

        if (expectedNode is not null)
        {
            Assert.That(actualNode, Is.EqualTo(expectedNode)
                .Using(ExpressionNodeComparer.Instance),
                $"{context} expected {Describe(expectedNode)} but was {Describe(actualNode)}");
            return;
        }

        Assert.That(actualError, Is.Not.Null, $"{context}: expected an error");
        Assert.That(actualError!.GetType(), Is.EqualTo(expectedError!.GetType()),
            $"{context}: error mismatch");
    }

    private static string Describe(ExpressionNode? node) => node switch
    {
        null => "null",
        NumberNode number => number.Value.ToString(),
        PrefixNode prefix => $"({prefix.Definition.Token.Value} {Describe(prefix.Operand)})",
        PostfixNode postfix => $"({Describe(postfix.Operand)} {postfix.Definition.Token.Value})",
        BinaryNode binary =>
            $"({Describe(binary.Left)} {binary.Definition.Token.Value} {Describe(binary.Right)})",
        _ => node.GetType().Name
    };

    [Test]
    public void ChangingThePrecisionReadsTheNumbersAgain()
    {
        var previousPrecision = Number.Precision;

        try
        {
            var session = new TokenSession();
            Number.Precision = 5;
            session.Type("1.2345+0");
            var exact = session.Value();

            Number.Precision = 2;
            var rounded = session.Value();

            Number.Precision = 5;

            using (Assert.EnterMultipleScope())
            {
                Assert.That(exact, Is.EqualTo(Number.Parse("1.2345", session.Info)));
                Assert.That(rounded, Is.EqualTo(Number.Parse("1.23", session.Info)));
                Assert.That(session.Value(), Is.EqualTo(exact));
            }
        }
        finally
        {
            Number.Precision = previousPrecision;
        }
    }

    [TestCaseSource(nameof(Sources))]
    public void TypingTokensMatchesFullParse(string source)
    {
        var template = new TokenSession();
        template.Type(source);

        var session = new TokenSession();

        foreach (var token in Snapshot(template))
        {
            session.Add(token);
            AssertMatchesFullParse(session, $"after adding '{token.Value}' of '{source}'");
        }
    }

    [TestCaseSource(nameof(Sources))]
    public void RemovingTokensMatchesFullParse(string source)
    {
        var session = new TokenSession();
        session.Type(source);
        AssertMatchesFullParse(session, $"after typing '{source}'");

        while (session.Count > 0)
        {
            session.Remove();
            AssertMatchesFullParse(session, $"after removing from '{source}'");
        }
    }

    [Test]
    public void CursorEditsMatchFullParse()
    {
        var session = new TokenSession();
        session.Type("1+2+3+4");
        AssertMatchesFullParse(session, "initial");

        session.MoveCursorTo(3);
        session.Add(new NumberToken("7", DecimalSeparator.Period));
        AssertMatchesFullParse(session, "after inserting 7");

        session.Add(PlusToken.Instance);
        AssertMatchesFullParse(session, "after inserting +");

        session.Add(new NumberToken("8", DecimalSeparator.Period));
        AssertMatchesFullParse(session, "after inserting 8");

        session.Remove();
        AssertMatchesFullParse(session, "after removing the inserted digit");

        session.MoveCursorTo(0);
        session.Add(NumberToken.One);
        AssertMatchesFullParse(session, "after inserting at the start");
    }

    [Test]
    public void FormatChangesFallBackToFullParse()
    {
        var session = new TokenSession();
        session.Type("1.5+2.5");
        AssertMatchesFullParse(session, "period format");

        session.DecimalSeparator = DecimalSeparator.Comma;
        AssertMatchesFullParse(session, "comma format");

        session.ThousandSeparator = ThousandSeparator.Comma;
        AssertMatchesFullParse(session, "changed group separator");

        session.DecimalSeparator = DecimalSeparator.Period;
        session.ThousandSeparator = ThousandSeparator.Space;
        AssertMatchesFullParse(session, "restored format");
    }

    [Test]
    public void ClearingEngineReparsesWithoutReusingNodes()
    {
        var session = new TokenSession();
        session.Type("1+2");
        var tokens = Snapshot(session);
        var engine = new ExpressionEngine();

        var first = ParsedNode(engine.Parse(tokens, session.Info));
        var cached = ParsedNode(engine.Parse(tokens, session.Info));

        engine.Clear();

        var recreated = ParsedNode(engine.Parse(tokens, session.Info));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(cached, Is.SameAs(first));
            Assert.That(recreated, Is.Not.SameAs(first));
            Assert.That(recreated, Is.EqualTo(first)
                .Using(ExpressionNodeComparer.Instance));
        }
    }

    [Test]
    public void TinyInternTableStillMatchesFullParse()
    {
        var session = new TokenSession();
        session.Type("1+2*3-4/5+6^2");
        var tokens = Snapshot(session);

        var expected = new ExpressionEngine().Parse(tokens, session.Info);
        var parser = new IncrementalExpressionParser(
            new ExpressionNodeMapper(capacity: 2));
        var actual = parser.Parse(tokens, session.Info);

        AssertResult(expected, actual, "tiny intern table");
    }

    [Test]
    public void RandomEditsMatchFullParse()
    {
        IToken[] pool =
        [
            NumberToken.One,
            NumberToken.Two,
            NumberToken.Three,
            new NumberToken("12", DecimalSeparator.Period),
            new NumberToken("1.5", DecimalSeparator.Period),
            PlusToken.Instance,
            MinusToken.Instance,
            TimesToken.Instance,
            DivToken.Instance,
            CaretToken.Instance,
            PercentToken.Instance,
            ExclamationMarkToken.Instance,
            OpenBracketToken.Instance,
            ClosedBracketToken.Instance,
            PiToken.Instance,
            EToken.Instance,
            SinToken.Instance,
            SqrtToken.Instance
        ];

        for (var seed = 0; seed < 30; seed++)
        {
            var random = new Random(seed);
            var session = new TokenSession();

            for (var operation = 0; operation < 250; operation++)
            {
                if (session.Count == 0 || random.Next(3) == 0)
                {
                    session.Add(pool[random.Next(pool.Length)]);
                }
                else if (random.Next(4) == 0)
                {
                    session.Remove();
                }
                else
                {
                    var position = random.Next(session.RenderedText().Length + 1);
                    session.MoveCursorTo(position);
                    session.Add(pool[random.Next(pool.Length)]);
                }

                session.MoveCursorTo(session.RenderedText().Length);
                AssertMatchesFullParse(session, $"seed {seed} operation {operation}");
            }
        }
    }
}
