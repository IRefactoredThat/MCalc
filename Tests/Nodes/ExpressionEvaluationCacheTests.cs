using Calculator.ExpressionModel;
using Essentials.Calculator;
using Essentials.Numerics;
using Essentials.ResultType;
using Tests.Tokens;

namespace Tests.Nodes;

[TestFixture]
public class ExpressionEvaluationCacheTests
{
    private const int DefaultPrecision = 20;

    [SetUp]
    public void Setup() => Number.Precision = DefaultPrecision;

    private static ExpressionNode Parsed(TokenSession session)
    {
        ExpressionNode? node = null;

        session.Parse().Switch(parsed => node = parsed, _ => { });

        Assert.That(node, Is.Not.Null, "Expected a node");
        return node!;
    }

    private static Number Evaluated(ExpressionNode node, EvaluationContext context)
    {
        Number? value = null;

        node.Evaluate(context).Switch(result => value = result, _ => { });

        Assert.That(value, Is.Not.Null, "Expected a value");
        return value!.Value;
    }

    [Test]
    public void ReusingTreeAcrossAngleModesRecomputes()
    {
        var session = new TokenSession();
        session.Type("sin(30)");

        var node = Parsed(session);
        var radians = Evaluated(node,
            new EvaluationContext(AngleMode.RAD, Number.Precision));
        var degrees = Evaluated(node,
            new EvaluationContext(AngleMode.DEG, Number.Precision));
        var radiansAgain = Evaluated(node,
            new EvaluationContext(AngleMode.RAD, Number.Precision));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(radians, Is.EqualTo(Number.Parse("-0.98803162409286178999")));
            Assert.That(degrees, Is.EqualTo(Number.Parse("0.5")));
            Assert.That(radiansAgain, Is.EqualTo(radians));
        }
    }

    [Test]
    public void ReusingTreeAfterPrecisionChangeRecomputes()
    {
        var previousPrecision = Number.Precision;

        try
        {
            Number.Precision = 3;

            var session = new TokenSession();
            session.Type("1/3");

            var node = Parsed(session);
            var lowPrecision = Evaluated(node,
                new EvaluationContext(AngleMode.RAD, Number.Precision));

            Assert.That(lowPrecision, Is.EqualTo(Number.Parse("0.333")));

            Number.Precision = 6;

            var highPrecision = Evaluated(node,
                new EvaluationContext(AngleMode.RAD, Number.Precision));

            Assert.That(highPrecision, Is.EqualTo(Number.Parse("0.333333")));
        }
        finally
        {
            Number.Precision = previousPrecision;
        }
    }
}
