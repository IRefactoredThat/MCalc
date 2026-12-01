using Essentials.Calculator;
using Essentials.Numerics;
using Essentials.ResultType;

namespace Calculator.ExpressionModel;

/// <summary>
/// Represents the settings that affect the result of an evaluation.
/// </summary>
/// <param name="Mode">The angle mode used by trigonometric operators.</param>
/// <param name="Precision">The number precision active during the evaluation.</param>
public readonly record struct EvaluationContext(AngleMode Mode, int Precision);

/// <summary>
/// Represents a node of an expression tree.
/// </summary>
public abstract class ExpressionNode
{
    private (EvaluationContext Context, Result<Number> Result)? _cache;

    /// <summary>
    /// Computes the result of this node for the specified <paramref name="context"/>.
    /// </summary>
    protected abstract Result<Number> EvaluateCore(EvaluationContext context);

    /// <summary>
    /// Gets the result of this node, computing and memorizing it when needed.
    /// </summary>
    public Result<Number> Evaluate(EvaluationContext context)
    {
        if (_cache is { } cache && cache.Context == context)
        {
            return cache.Result;
        }

        var result = EvaluateCore(context);
        _cache = (context, result);
        return result;
    }
}
