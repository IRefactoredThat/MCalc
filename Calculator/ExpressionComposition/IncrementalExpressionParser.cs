using System.Globalization;
using Calculator.ExpressionModel;
using Essentials.Calculator;
using Essentials.ErrorType;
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
    private ExpressionNode? _root;
    private Error? _error;
    private readonly List<TopLevelStep> _steps = [];

    /// <summary>
    /// Discards all cached parsing state.
    /// </summary>
    public void Clear()
    {
        _tokens.Clear();
        _decimalSeparator = string.Empty;
        _groupSeparator = string.Empty;
        _root = null;
        _error = null;
        _steps.Clear();
    }

    public Result<ExpressionNode> Parse(IReadOnlyList<IToken> tokens, NumberFormatInfo info)
    {
        var decimalSeparator = info.NumberDecimalSeparator;
        var groupSeparator = info.NumberGroupSeparator;
        var hasSameFormat = decimalSeparator == _decimalSeparator &&
            groupSeparator == _groupSeparator;

        if (hasSameFormat && HasSameTokens(tokens))
        {
            return _root?.ToResult() ?? _error!;
        }

        var firstDifference = FirstDifference(tokens);

        if (hasSameFormat && _steps.Count > 0 && tokens.Count > 1 &&
            TryResume(tokens, info, firstDifference, out var resumed))
        {
            Store(tokens, firstDifference, decimalSeparator, groupSeparator, resumed);
            return resumed;
        }

        // Reuse the same list for full parses.
        _steps.Clear();
        var parsed = ExpressionNodeParser.Parse(tokens, info, mapper, _steps);
        Store(tokens, firstDifference, decimalSeparator, groupSeparator, parsed);

        return parsed;
    }

    private bool TryResume(
        IReadOnlyList<IToken> tokens, NumberFormatInfo info, int firstDifference,
        out Result<ExpressionNode> result)
    {
        var stepIndex = _steps.Count - 1;
        while (stepIndex >= 0 && !IsReusable(_steps[stepIndex], firstDifference))
        {
            stepIndex--;
        }

        if (stepIndex < 0)
        {
            result = null!;
            return false;
        }

        var step = _steps[stepIndex];
        _steps.RemoveRange(stepIndex, _steps.Count - stepIndex);

        var resumed = ExpressionNodeParser.ResumeAfterStep(
            tokens, info, mapper, step, _steps);

        if (!IsSuccess(resumed) && step.IsImplicit)
        {
            result = null!;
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
        string groupSeparator, Result<ExpressionNode> result)
    {
        UpdateTokens(tokens, firstDifference);

        _decimalSeparator = decimalSeparator;
        _groupSeparator = groupSeparator;

        ExpressionNode? root = null;
        Error? error = null;

        result.Switch(node => root = node, failure => error = failure);

        _root = root;
        _error = error;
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

    private static bool IsSuccess(Result<ExpressionNode> result)
    {
        var succeeded = false;

        result.Switch(_ => succeeded = true, _ => { });

        return succeeded;
    }
}
