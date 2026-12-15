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
    private readonly ExpressionNodeMapper _mapper;
    private readonly IncrementalExpressionParser _parser;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExpressionEngine"/> class.
    /// </summary>
    public ExpressionEngine() : this(ExpressionNodeMapper.DefaultCapacity) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="ExpressionEngine"/> class
    /// with the specified reuse-table capacity.
    /// </summary>
    private ExpressionEngine(int internCapacity)
    {
        _mapper = new ExpressionNodeMapper(internCapacity);
        _parser = new IncrementalExpressionParser(_mapper);
    }

    /// <summary>
    /// Discards all cached parsing and evaluation state.
    /// </summary>
    public void Clear()
    {
        lock (_lock)
        {
            _parser.Clear();
            _mapper.Clear();
        }
    }

    /// <summary>
    /// Parses <paramref name="tokens"/> into an expression node tree.
    /// </summary>
    public Result<ExpressionNode> Parse(IReadOnlyList<IToken> tokens, NumberFormatInfo info,
        NumeralSystem numeralSystem = NumeralSystem.Decimal)
    {
        lock (_lock)
        {
            return _parser.Parse(tokens, info, numeralSystem);
        }
    }

    /// <summary>
    /// Parses and evaluates <paramref name="tokens"/>.
    /// </summary>
    public Result<Number> ParseAndEvaluate(
        IReadOnlyList<IToken> tokens, NumberFormatInfo info, AngleMode mode,
        NumeralSystem numeralSystem = NumeralSystem.Decimal)
    {
        lock (_lock)
        {
            var context = new EvaluationContext(mode, Number.Precision);
            return _parser.Parse(tokens, info, numeralSystem).Map(node => node.Evaluate(context));
        }
    }
}
