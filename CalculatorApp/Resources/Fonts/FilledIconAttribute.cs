namespace CalculatorApp.Resources.Fonts;

/// <summary>
/// Marks a <see cref="MaterialSymbols"/> icon that needs a filled version: it is downloaded
/// in the filled style as well as the regular one.
/// </summary>
[AttributeUsage(AttributeTargets.Field)]
public sealed class FilledIconAttribute : Attribute;
