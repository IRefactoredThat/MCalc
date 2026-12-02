using System.Globalization;
using Calculator.ExpressionModel;
using Essentials.Calculator;
using Essentials.Numerics;
using Essentials.ResultType;

namespace Calculator.ExpressionComposition;

/// <summary>
/// Parses tokens into expression nodes and evaluates them.
/// </summary>
public sealed class ExpressionEngine
{
    private readonly ExpressionNodeMapper _mapper = new();

    /// <summary>
    /// Parses <paramref name="tokens"/> into an expression node tree.
    /// </summary>
    public Result<ExpressionNode> Parse(IReadOnlyList<IToken> tokens, NumberFormatInfo info) =>
        ExpressionNodeParser.Parse(tokens, info, _mapper);

    /// <summary>
    /// Parses and evaluates <paramref name="tokens"/>.
    /// </summary>
    public Result<Number> ParseAndEvaluate(
        IReadOnlyList<IToken> tokens, NumberFormatInfo info, AngleMode mode)
    {
        var context = new EvaluationContext(mode, Number.Precision);
        return Parse(tokens, info).Map(node => node.Evaluate(context));
    }
}
