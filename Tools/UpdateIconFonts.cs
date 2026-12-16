// Downloads the Material Symbols icon fonts from Google Fonts with only the icons whose
// code points are escaped in MaterialSymbols.cs; the filled font gets only the constants
// marked [FilledIcon]. Run it from the repository root after
// adding or changing an icon constant, then commit the two fonts:
//
//     dotnet run Tools/UpdateIconFonts.cs

using System.Text.RegularExpressions;

const string FontDirectory = "CalculatorApp/Resources/Fonts";
const string CodePointsUrl =
    "https://raw.githubusercontent.com/google/material-design-icons/master/variablefont/" +
    "MaterialSymbolsRounded%5BFILL%2CGRAD%2Copsz%2Cwght%5D.codepoints";
const string FontCssUrl =
    "https://fonts.googleapis.com/css2?family=Material+Symbols+Rounded:opsz,wght,FILL,GRAD@24,400,{0},0" +
    "&icon_names={1}";

// Every icon constant, and whether it is marked [FilledIcon].
var constants = File.ReadAllText(Path.Combine(FontDirectory, "MaterialSymbols.cs"));
var icons = Regex
    .Matches(constants, @"(?<filled>\[FilledIcon\]\s*)?public const string \w+ = ""\\u(?<hex>[0-9a-fA-F]{4})""")
    .Select(match => (CodePoint: match.Groups["hex"].Value.ToLowerInvariant(), IsFilled: match.Groups["filled"].Success))
    .ToList();
var codePoints = icons.Select(icon => icon.CodePoint).ToHashSet();

(string FileName, int Fill, HashSet<string> CodePoints)[] fonts =
[
    ("MaterialSymbols.ttf", 0, codePoints),
    ("MaterialSymbolsFilled.ttf", 1, icons.Where(icon => icon.IsFilled).Select(icon => icon.CodePoint).ToHashSet()),
];

using var http = new HttpClient();
// The CSS API picks the font format from the user agent; this one gets TrueType.
http.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0");

// Each line is "<icon name> <code point>". Several names may share a code point; all of
// them are requested, because the filled style only maps a code point through some of them.
var iconNames = (await http.GetStringAsync(CodePointsUrl))
    .Split('\n', StringSplitOptions.RemoveEmptyEntries)
    .Select(line => line.Split(' '))
    .Where(parts => codePoints.Contains(parts[1]))
    .GroupBy(parts => parts[1], parts => parts[0])
    .ToDictionary(group => group.Key, group => group.ToList());

var missingCodePoints = codePoints.Except(iconNames.Keys).ToList();
if (missingCodePoints.Count > 0)
{
    Console.Error.WriteLine("error: no Material Symbols icon has the code point " +
        string.Join(", ", missingCodePoints.Select(codePoint => $"U+{codePoint.ToUpperInvariant()}")));
    return 1;
}

foreach (var (fileName, fill, fontCodePoints) in fonts)
{
    // The API needs the names in alphabetical order.
    var iconNameList = string.Join(',', fontCodePoints
        .SelectMany(codePoint => iconNames[codePoint])
        .Distinct()
        .Order(StringComparer.Ordinal));

    var css = await http.GetStringAsync(string.Format(FontCssUrl, fill, iconNameList));
    var fontUrl = Regex.Match(css, @"url\((?<url>[^)]+)\)").Groups["url"].Value;
    var font = await http.GetByteArrayAsync(fontUrl);

    await File.WriteAllBytesAsync(Path.Combine(FontDirectory, fileName), font);
    Console.WriteLine($"{fileName}: {fontCodePoints.Count} icons, {font.Length / 1024} KB");
}

return 0;
