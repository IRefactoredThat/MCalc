using Essentials.Calculator;
using Essentials.ErrorType;
using Essentials.Numerics;
using Essentials.ResultType;

namespace Calculator.Operators;

/// <summary>
/// Represents the metadata shared by every operator definition.
/// </summary>
public abstract class OperatorDefinition(OperatorToken token)
{
    /// <summary>
    /// The token that denotes the operator.
    /// </summary>
    public OperatorToken Token { get; } = token;
}

/// <summary>
/// Describes a binary operator: its precedence, associativity and behavior.
/// </summary>
public sealed class BinaryOperatorDefinition(
    OperatorToken token,
    int precedence,
    bool isRightAssociative,
    Func<Number, Number, Result<Number>> apply) : OperatorDefinition(token)
{
    /// <summary>
    /// The precedence of the operator.
    /// </summary>
    public int Precedence { get; } = precedence;

    /// <summary>
    /// Whether operands of equal precedence are grouped from the right.
    /// </summary>
    public bool IsRightAssociative { get; } = isRightAssociative;

    /// <summary>
    /// Applies the operator to its operands.
    /// </summary>
    public Func<Number, Number, Result<Number>> Apply { get; } = apply;
}

/// <summary>
/// Represents the metadata shared by prefix and postfix operators.
/// </summary>
public abstract class UnaryOperatorDefinition(
    OperatorToken token,
    int bindingPower,
    Func<Number, AngleMode, Result<Number>> apply) : OperatorDefinition(token)
{
    /// <summary>
    /// The binding power used when parsing the operand.
    /// </summary>
    public int BindingPower { get; } = bindingPower;

    /// <summary>
    /// Applies the operator to its operand.
    /// </summary>
    public Func<Number, AngleMode, Result<Number>> Apply { get; } = apply;
}

/// <summary>
/// Describes a prefix operator.
/// </summary>
public sealed class PrefixOperatorDefinition(
    OperatorToken token,
    int bindingPower,
    Func<Number, AngleMode, Result<Number>> apply)
    : UnaryOperatorDefinition(token, bindingPower, apply);

/// <summary>
/// Describes a postfix operator.
/// </summary>
public sealed class PostfixOperatorDefinition(
    OperatorToken token,
    int bindingPower,
    Func<Number, AngleMode, Result<Number>> apply)
    : UnaryOperatorDefinition(token, bindingPower, apply);

/// <summary>
/// Holds the error handling shared by every operator definition.
/// </summary>
internal static class OperatorApplication
{
    public static Result<Number> Apply(OperatorToken token, Func<Result<Number>> operation) =>
        Evaluate(token, static state => state(), operation);

    public static Result<Number> Apply(OperatorToken token, Func<Number> operation) =>
        Evaluate(token, static state => state(), operation);

    public static Result<Number> Apply<TArgument>(
        OperatorToken token, Func<TArgument, Result<Number>> operation, TArgument argument) =>
        Evaluate(token, static state => state.operation(state.argument), (operation, argument));

    public static Result<Number> Apply<TArgument>(
        OperatorToken token, Func<TArgument, Number> operation, TArgument argument) =>
        Evaluate(token, static state => state.operation(state.argument), (operation, argument));

    private static Result<Number> Evaluate<TState>(
        OperatorToken token, Func<TState, Result<Number>> operation, TState state)
    {
        try
        {
            return operation(state);
        }
        catch (DivideByZeroException)
        {
            return new UndefinedAtAngle(token);
        }
        catch (OverflowException)
        {
            return new NumberOverflow(token);
        }
        catch (ArgumentOutOfRangeException)
        {
            return new InvalidOperation(token);
        }
        catch (ArithmeticException)
        {
            return new InvalidOperation(token);
        }
    }
}
