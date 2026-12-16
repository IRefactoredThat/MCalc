using _Microsoft.Android.Resource.Designer;
using Android.App;
using Android.Views;
using Android.Widget;
using CalculatorApp.Pages.Settings.Appearance;
using CalculatorApp.Pages.Settings.Typography;
using CalculatorApp.Platforms.Android.Common;
using CalculatorApp.PlatformShared.Services;
using Google.Android.Material.Dialog;
using Google.Android.Material.Shape;
using Microsoft.Maui.Platform;
using AlertDialog = AndroidX.AppCompat.App.AlertDialog;
using AndroidScrollView = Android.Widget.ScrollView;
using Color = Microsoft.Maui.Graphics.Color;
using DialogButtonType = Android.Content.DialogButtonType;
using ResourceStyle = Android.Resource.Style;
using TextAlignment = Android.Views.TextAlignment;

namespace CalculatorApp.Platforms.Android.Popups.ChangeLog;

public sealed class ChangeLogDialog(
    AppearanceSettings appearanceSettings,
    TypographySettings typographySettings,
    IFontManager fontManager) : IChangeLogDialog
{
    public async void ShowChangeLogs()
    {
        if (Platform.CurrentActivity is not { } activity)
        {
            return;
        }

        ReleaseNote[] releases;
        try
        {
            releases = await LoadReleaseNotesAsync(activity);
        }
        catch (IOException)
        {
            releases = [];
        }

        if (releases.Length == 0)
        {
            ShowUnavailable(activity, null);
            return;
        }

        ShowDialog(activity, builder =>
        {
            builder.SetTitle("Change log");
            builder.SetAdapter(
                new ReleaseNoteAdapter(activity,
                    [.. releases.Select(release => $"MCalc {release.Version}")],
                    typographySettings,
                    appearanceSettings,
                    fontManager),
                async (_, args) => await ShowReleaseAsync(activity, releases[args.Which]));
            builder.SetNegativeButton("Close", (_, _) => { });
        });
    }

    public async Task<bool> ShowReleaseForVersion(string version)
    {
        if (Platform.CurrentActivity is not { } activity)
        {
            return false;
        }

        string[] notes;
        try
        {
            notes = await activity.Assets!.ListAsync("ReleaseNotes") ?? [];
        }
        catch (IOException)
        {
            return false;
        }

        var release = notes.Select(path => ReleaseNote
                .Create(Path.GetFileNameWithoutExtension(path), path))
            .FirstOrDefault(release => string.Equals(
                release.Version,
                version,
                StringComparison.OrdinalIgnoreCase));

        if (release is null)
        {
            return false;
        }

        await ShowReleaseAsync(activity, release);
        return true;
    }

    private async Task ShowReleaseAsync(Activity activity, ReleaseNote release)
    {
        string markdown;
        try
        {
            await using var stream = await FileSystem.OpenAppPackageFileAsync(
                $"ReleaseNotes/{release.Path}");
            using var reader = new StreamReader(stream);
            markdown = await reader.ReadToEndAsync();
        }
        catch (IOException)
        {
            ShowUnavailable(activity, release.Version);
            return;
        }

        var onSurface = appearanceSettings.GetColorByName(nameof(MaterialScheme.OnSurface));
        var text = new TextView(activity)
        {
            TextFormatted = ReleaseNotesFormatter.Format(markdown, appearanceSettings),
            Gravity = GravityFlags.Start,
        };
        text.SetTextIsSelectable(true);
        text.SetTextColor(onSurface.ToPlatform());

        var padding = (int)activity.ToPixels(20);
        text.SetPadding(padding, padding, padding, padding);
        DialogFontApplier.Apply(text, fontManager, typographySettings);

        var scroll = new AndroidScrollView(activity)
        {
            FillViewport = true,
            VerticalScrollBarEnabled = true,
            OverScrollMode = OverScrollMode.IfContentScrolls
        };
        scroll.AddView(text,
            ViewGroup.LayoutParams.MatchParent,
            ViewGroup.LayoutParams.WrapContent);

        ShowDialog(activity, builder =>
        {
            builder.SetTitle($"MCalc {release.Version}");
            builder.SetView(scroll);
            builder.SetNegativeButton("All versions", (_, _) => ShowChangeLogs());
            builder.SetPositiveButton("Close", (_, _) => { });
        });
    }

    private void ShowUnavailable(Activity activity, string? version)
    {
        ShowDialog(activity, builder =>
        {
            builder.SetTitle(version is null ? "Change log" : $"MCalc {version}");
            builder.SetMessage(version is null
                ? "No release notes are available."
                : "This release note is unavailable.");
            builder.SetPositiveButton("Close", (_, _) => { });
        });
    }

    private static async Task<ReleaseNote[]> LoadReleaseNotesAsync(Activity activity)
    {
        var notes = await activity.Assets!.ListAsync("ReleaseNotes") ?? [];
        return
        [
            .. notes
                .Select(path => ReleaseNote.Create(
                    Path.GetFileNameWithoutExtension(path),
                    path))
                .OrderByDescending(release => release.SortKey)
        ];
    }

    private void ShowDialog(
        Activity activity,
        Action<MaterialAlertDialogBuilder> configure)
    {
        var builder = new MaterialAlertDialogBuilder(activity);
        configure(builder);
        var dialog = builder.Create();

        var surface = appearanceSettings.GetColorByName(nameof(MaterialScheme.SurfaceContainerHigh));
        var onSurface = appearanceSettings.GetColorByName(nameof(MaterialScheme.OnSurface));
        var primary = appearanceSettings.GetColorByName(nameof(MaterialScheme.Primary));

        if (dialog.Window is { } window)
        {
            window.SetWindowAnimations(ResourceStyle.AnimationDialog);
            var shape = new ShapeAppearanceModel.Builder()
                .SetAllCorners(CornerFamily.Rounded, activity.ToPixels(28))
                .Build();
            window.SetBackgroundDrawable(new MaterialShapeDrawable(shape)
            {
                FillColor = surface.ToDefaultColorStateList(),
            });
        }

        dialog.Show();
        if (dialog.FindViewById<TextView>(ResourceConstant.Id.alertTitle) is { } titleView)
        {
            titleView.SetPadding(0, titleView.PaddingTop, 0, titleView.PaddingBottom);
            titleView.LayoutParameters?.Width = ViewGroup.LayoutParams.MatchParent;
            titleView.TextAlignment = TextAlignment.Center;
            titleView.SetTextColor(onSurface.ToPlatform());
        }

        DialogFontApplier.Apply(dialog, fontManager, typographySettings);

        StyleButton(dialog, DialogButtonType.Positive, primary);
        StyleButton(dialog, DialogButtonType.Negative, onSurface);
    }

    private static void StyleButton(AlertDialog dialog, DialogButtonType type, Color color)
    {
        if (dialog.GetButton((int)type) is not { } button)
        {
            return;
        }

        button.SetTextColor(color.ToPlatform());
        button.SetAllCaps(false);
    }
}
