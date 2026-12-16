using System.Windows.Input;
using CalculatorApp.PlatformShared.Services;

namespace CalculatorApp.Pages.Settings.Typography;

public class TypographyViewModel
{
    private readonly IFontFileLoader _fontFileLoader;
    private readonly IUserMessageDisplayer _userMessageDisplayer;

    public TypographySettings TypographySettings { get; }

    public ICommand ImportFontCommand { get; }

    public TypographyViewModel(TypographySettings typographySettings,
        IFontFileLoader fontFileLoader,
        IUserMessageDisplayer userMessageDisplayer)
    {
        TypographySettings = typographySettings;
        _fontFileLoader = fontFileLoader;
        _userMessageDisplayer = userMessageDisplayer;

        ImportFontCommand = new Command(ImportFont);
    }

    private async void ImportFont()
    {
        var file = await FilePicker.PickAsync();
        if (file is null)
        {
            return;
        }

        // A new name per import gives the font a new path, so MAUI, which caches
        // fonts by family, loads the new file instead of the previous one.
        var importedFont = Guid.NewGuid().ToString("N") + Path.GetExtension(file.FileName);
        var importedPath = TypographySettings.GetFontPath(importedFont);

        try
        {
            await CopyFontAsync(file, importedPath);
        }
        catch (IOException)
        {
            DeleteFont(importedFont);
            _userMessageDisplayer.ShowMessage("Font import failed", null);
            return;
        }

        if (!_fontFileLoader.IsFont(importedPath))
        {
            DeleteFont(importedFont);
            _userMessageDisplayer.ShowMessage("File is not a supported font", null);
            return;
        }

        var previousFont = TypographySettings.ImportedFont;
        TypographySettings.ImportedFont = importedFont;
        DeleteFont(previousFont);
        _userMessageDisplayer.ShowMessage("Font imported", null);
    }

    private static async Task CopyFontAsync(FileResult file, string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        await using var source = await file.OpenReadAsync();
        await using var target = File.Create(path);
        await source.CopyToAsync(target);
    }

    private static void DeleteFont(string font)
    {
        if (font.Length == 0)
        {
            return;
        }

        try
        {
            File.Delete(TypographySettings.GetFontPath(font));
        }
        catch (IOException)
        {
        }
    }
}
