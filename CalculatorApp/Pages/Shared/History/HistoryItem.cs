using Essentials.Numerics;

namespace CalculatorApp.Pages.Shared.History;

/// <param name="Expression">The text of the expression tokens.</param>
/// <param name="Result">The text of the result.</param>
/// <param name="NumeralSystem">The numeral system both are written in.</param>
public sealed record HistoryItem(string Expression, string Result,
    NumeralSystem NumeralSystem = NumeralSystem.Decimal);
