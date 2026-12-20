using Essentials.Calculator;

namespace Essentials.ErrorType;

public static class ErrorExtensions
{
    extension(Error error)
    {
        /// <summary>
        /// Builds the text that explains the error to the user.
        /// </summary>
        /// <returns>A short sentence that names the failed operation.</returns>
        public string GetMessage() => error switch
        {
            NumberFormatError => "This number format isn't valid.",
            EmptyExpression => "There's no expression to calculate.",
            InvalidExpressionEnd => "The expression is incomplete.",
            InvalidBinaryOperatorUse invalidUse =>
                $"{invalidUse.Operator.Value} needs a number on both sides.",
            InvalidRightSideUnaryOperatorUse invalidUse =>
                $"{invalidUse.Operator} needs a number before it.",
            InvalidGroupingEndOperatorUse => "')' has no matching '('.",
            ExpressionContainsEmptyGrouping => "Parentheses need a value inside.",
            ExpressionNotEvaluated => "This expression couldn't be calculated.",

            NumberOverflow overflow => $"The result of {overflow.Operator} is too large.",
            InvalidOperation invalidOperation =>
                $"{invalidOperation.Operator} doesn't accept that value.",
            ZeroDivision => "Division by zero isn't defined.",

            NegativeSquareRoot => "Sqrt needs a non-negative number.",
            LogarithmDomainError => "Log needs a positive number.",
            ZeroToNegativePower => "Pow can't raise zero to a negative number.",
            NegativeBaseWithFractionalPower =>
                "Pow can't raise a negative number to a fractional number.",
            FactorialDomainError => "Factorial needs a non-negative whole number.",

            AsinDomainError => "Asin needs a value from -1 to 1.",
            AcosDomainError => "Acos needs a value from -1 to 1.",
            AsecDomainError => "Asec needs a value up to -1 or from 1.",
            AcscDomainError => "Acsc needs a value up to -1 or from 1.",

            CothDomainError => "Coth isn't defined at zero.",
            CschDomainError => "Csch isn't defined at zero.",
            AcoshDomainError => "Acosh needs a value of 1 or more.",
            AtanhDomainError => "Atanh needs a value between -1 and 1.",
            AcothDomainError => "Acoth needs a value below -1 or above 1.",
            AsechDomainError => "Asech needs a value above 0 and up to 1.",
            AcschDomainError => "Acsch isn't defined at zero.",

            UndefinedAtAngle { Operator: TanToken or SecToken } undefined =>
                $"{undefined.Operator} isn't defined at odd multiples of 90° (π/2).",
            UndefinedAtAngle { Operator: CotToken or CscToken } undefined =>
                $"{undefined.Operator} isn't defined at multiples of 180° (π).",
            UndefinedAtAngle undefined => $"{undefined.Operator} isn't defined at that angle.",

            BitwiseDomainError bitwise => $"{bitwise.Operator} needs a whole number.",
            ShiftDomainError shift =>
                $"{shift.Operator} needs a non-negative whole number shift amount.",
            DateOutOfRange => "Date is out of range.",
        };
    }
}
