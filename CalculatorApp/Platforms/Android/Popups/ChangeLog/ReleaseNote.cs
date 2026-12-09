namespace CalculatorApp.Platforms.Android.Popups.ChangeLog;

public sealed class ReleaseNote
{
    public string Version { get; }
    public string Path { get; }
    public long SortKey { get; }

    private ReleaseNote(string version, string path, long sortKey)
    {
        (Version, Path, SortKey) = (version, path, sortKey);
    }

    public static ReleaseNote Create(string version, string path)
    {
        var span = version.AsSpan();
        var separatorIndex = span.IndexOf('-');
        var core = separatorIndex < 0 ? span : span[..separatorIndex];
        var parts = core.Split('.');

        parts.MoveNext();
        var major = int.Parse(core[parts.Current]);
        parts.MoveNext();
        var minor = int.Parse(core[parts.Current]);
        parts.MoveNext();
        var patch = int.Parse(core[parts.Current]);

        var preRelease = separatorIndex < 0 ? 9999 : ParsePreRelease(span[(separatorIndex + 1)..]);
        return new ReleaseNote(version, path,
            major * 100_000_000L + minor * 1_000_000L + patch * 10_000L + preRelease);
    }

    private static int ParsePreRelease(ReadOnlySpan<char> preRelease)
    {
        var value = 0;
        var hasDigit = false;

        foreach (var character in preRelease)
        {
            if (character is < '0' or > '9')
            {
                continue;
            }

            hasDigit = true;
            value = value * 10 + (character - '0');
        }

        return hasDigit ? Math.Min(value, 9998) : 0;
    }
}
