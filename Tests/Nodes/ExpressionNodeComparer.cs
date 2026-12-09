using Calculator.ExpressionModel;

namespace Tests.Nodes;

internal sealed class ExpressionNodeComparer : IEqualityComparer<ExpressionNode>
{
    public static readonly ExpressionNodeComparer Instance = new();

    public bool Equals(ExpressionNode? x, ExpressionNode? y) => (x, y) switch
    {
        _ when ReferenceEquals(x, y) => true,
        (NumberNode left, NumberNode right) => Equals(left.Value, right.Value),
        (PrefixNode left, PrefixNode right) =>
            ReferenceEquals(left.Definition, right.Definition) &&
            Equals(left.Operand, right.Operand),
        (PostfixNode left, PostfixNode right) =>
            ReferenceEquals(left.Definition, right.Definition) &&
            Equals(left.Operand, right.Operand),
        (BinaryNode left, BinaryNode right) =>
            ReferenceEquals(left.Definition, right.Definition) &&
            Equals(left.Left, right.Left) && Equals(left.Right, right.Right),
        _ => false
    };

    public int GetHashCode(ExpressionNode obj) => 0;
}
