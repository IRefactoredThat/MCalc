using System.Globalization;
using Calculator.ExpressionModel;
using Essentials.Calculator;
using Essentials.Numerics;
using Essentials.ResultType;

namespace Calculator.ExpressionComposition;

/// <summary>
/// Parses expressions while reusing the top-level parse up to the last unchanged
/// operator boundary.
/// </summary>
internal sealed class IncrementalExpressionParser(ExpressionNodeMapper mapper)
{
    private readonly List<IToken> _tokens = [];
    private string _decimalSeparator = string.Empty;
    private string _groupSeparator = string.Empty;
    private NumeralSystem _numeralSystem = NumeralSystem.Decimal;
    private int _precision;
    private Result<ExpressionNode> _root;
    private readonly List<TopLevelStep> _steps = [];

    /// <summary>
    /// Discards all cached parsing state.
    /// </summary>
    public void Clear()
    {
        _tokens.Clear();
        _decimalSeparator = string.Empty;
        _groupSeparator = string.Empty;
        _numeralSystem = NumeralSystem.Decimal;
        _root = default;
        _steps.Clear();
    }

    public Result<ExpressionNode> Parse(IReadOnlyList<IToken> tokens, NumberFormatInfo info,
        NumeralSystem numeralSystem = NumeralSystem.Decimal)
    {
        var decimalSeparator = info.NumberDecimalSeparator;
        var groupSeparator = info.NumberGroupSeparator;

        // Parsed numbers are rounded to the precision they were read with.
        if (_precision != Number.Precision)
        {
            Clear();
            mapper.Clear();
            _precision = Number.Precision;
        }

        var hasSameFormat = decimalSeparator == _decimalSeparator &&
            groupSeparator == _groupSeparator &&
            numeralSystem == _numeralSystem;

        if (hasSameFormat && HasSameTokens(tokens))
        {
            return _root;
        }

        var firstDifference = FirstDifference(tokens);

        if (hasSameFormat && _steps.Count > 0 && tokens.Count > 1 &&
            TryResume(tokens, info, numeralSystem, firstDifference, out var resumed))
        {
            Store(tokens, firstDifference, decimalSeparator, groupSeparator, numeralSystem, resumed);
            return resumed;
        }

        // Reuse the same list for full parses.
        _steps.Clear();
        var parsed = ExpressionNodeParser.Parse(tokens, info, mapper, _steps, numeralSystem);
        Store(tokens, firstDifference, decimalSeparator, groupSeparator, numeralSystem, parsed);

        return parsed;
    }

    private bool TryResume(
        IReadOnlyList<IToken> tokens, NumberFormatInfo info, NumeralSystem numeralSystem,
        int firstDifference, out Result<ExpressionNode> result)
    {
        var stepIndex = _steps.Count - 1;
        while (stepIndex >= 0 && !IsReusable(_steps[stepIndex], firstDifference))
        {
            stepIndex--;
        }

        if (stepIndex < 0)
        {
            result = default;
            return false;
        }

        var step = _steps[stepIndex];
        _steps.RemoveRange(stepIndex, _steps.Count - stepIndex);

        var resumed = ExpressionNodeParser.ResumeAfterStep(
            tokens, info, mapper, step, _steps, numeralSystem);

        if (resumed is ExpressionNode && step.IsImplicit)
        {
            result = default;
            return false;
        }

        result = resumed;
        return true;
    }

    private static bool IsReusable(TopLevelStep step, int firstDifference) =>
        step.RightStart < firstDifference ||
        (step.RightStart == firstDifference && !step.IsImplicit);

    private bool HasSameTokens(IReadOnlyList<IToken> tokens)
    {
        if (_tokens.Count != tokens.Count)
        {
            return false;
        }

        for (var index = 0; index < tokens.Count; index++)
        {
            if (!SameToken(_tokens[index], tokens[index]))
            {
                return false;
            }
        }

        return true;
    }

    private int FirstDifference(IReadOnlyList<IToken> tokens)
    {
        var limit = Math.Min(_tokens.Count, tokens.Count);

        for (var index = 0; index < limit; index++)
        {
            if (!SameToken(_tokens[index], tokens[index]))
            {
                return index;
            }
        }

        return limit;
    }

    private static bool SameToken(IToken left, IToken right) =>
        ReferenceEquals(left, right) || Equals(left, right);

    private void Store(
        IReadOnlyList<IToken> tokens, int firstDifference, string decimalSeparator,
        string groupSeparator, NumeralSystem numeralSystem, Result<ExpressionNode> result)
    {
        UpdateTokens(tokens, firstDifference);

        _decimalSeparator = decimalSeparator;
        _groupSeparator = groupSeparator;
        _numeralSystem = numeralSystem;
        _root = result;
    }

    private void UpdateTokens(IReadOnlyList<IToken> tokens, int firstDifference)
    {
        if (_tokens.Count > tokens.Count)
        {
            _tokens.RemoveRange(tokens.Count, _tokens.Count - tokens.Count);
        }
        else if (_tokens.Count < tokens.Count)
        {
            for (var index = _tokens.Count; index < tokens.Count; index++)
            {
                _tokens.Add(tokens[index]);
            }
        }

        for (var index = firstDifference; index < tokens.Count; index++)
        {
            _tokens[index] = tokens[index];
        }
    }
}
