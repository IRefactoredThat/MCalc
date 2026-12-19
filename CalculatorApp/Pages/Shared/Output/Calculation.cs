using Essentials.Calculator;
using Essentials.Numerics;
using Essentials.ResultType;

namespace CalculatorApp.Pages.Shared.Output;

public class Calculation
{
    public Result<Number>? Result { get; set; }
    public AngleMode AngleMode { get; set; } = AngleMode.RAD;
    public bool IsInverseMode { get; set; }
}
