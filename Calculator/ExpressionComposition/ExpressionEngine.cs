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
    private readonly Lock _lock = new();
    private readonly ExpressionNodeMapper _mapper = new();
    private readonly IncrementalExpressionParser _parser;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExpressionEngine"/> class.
    /// </summary>
    public ExpressionEngine() => _parser = new IncrementalExpressionParser(_mapper);

    /// <summary>
    /// Parses <paramref name="tokens"/> into an expression node tree.
    /// </summary>
    public Result<ExpressionNode> Parse(IReadOnlyList<IToken> tokens, NumberFormatInfo info)
    {
        lock (_lock)
        {
            return _parser.Parse(tokens, info);
        }
    }

    /// <summary>
    /// Parses and evaluates <paramref name="tokens"/>.
    /// </summary>
    public Result<Number> ParseAndEvaluate(
        IReadOnlyList<IToken> tokens, NumberFormatInfo info, AngleMode mode)
    {
        lock (_lock)
        {
            var context = new EvaluationContext(mode, Number.Precision);
            return _parser.Parse(tokens, info).Map(node => node.Evaluate(context));
        }
    }
}
