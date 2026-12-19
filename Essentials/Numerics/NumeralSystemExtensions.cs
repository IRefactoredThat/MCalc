namespace Essentials.Numerics;

public static class NumeralSystemExtensions
{
    extension(NumeralSystem numeralSystem)
    {
        public string Abbreviation => numeralSystem switch
        {
            NumeralSystem.Binary => "BIN",
            NumeralSystem.Octal => "OCT",
            NumeralSystem.Decimal => "DEC",
            NumeralSystem.Hexadecimal => "HEX",
            _ => string.Empty
        };
    }
}
