namespace Essentials.Calculator;

/// <summary>
/// Character values of the separator settings.
/// </summary>
public static class SeparatorExtensions
{
    extension(ThousandSeparator separator)
    {
        /// <summary>
        /// The character placed between digit groups, or <c>null</c> when digits are not grouped.
        /// </summary>
        public char? Character => separator is ThousandSeparator.None ? null : (char)separator;
    }
}
