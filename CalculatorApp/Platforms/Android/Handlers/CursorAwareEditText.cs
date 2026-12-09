using _Microsoft.Android.Resource.Designer;
using Android.Content;
using Android.Widget;
using AndroidX.Core.Content;
using Java.Lang;
using Java.Lang.Reflect;
using Microsoft.Maui.Platform;

namespace CalculatorApp.Platforms.Android.Handlers;

internal sealed class CursorAwareEditText(Context context) : MauiAppCompatEditText(context)
{
    public Func<int, int>? NormalizeCursorPosition { get; set; }

    protected override void OnSelectionChanged(int selStart, int selEnd)
    {
        var textLength = Text?.Length ?? 0;
        var safeStart = int.Clamp(selStart, 0, textLength);
        var safeEnd = int.Clamp(selEnd, 0, textLength);

        if (safeStart != selStart || safeEnd != selEnd)
        {
            SetSelection(safeStart, safeEnd);
            return;
        }

        if (NormalizeCursorPosition != null && selStart == selEnd)
        {
            var newPos = int.Clamp(
                NormalizeCursorPosition.Invoke(selEnd), 0, textLength);

            if (newPos != selEnd)
            {
                SetSelection(newPos);
                return;
            }
        }

        base.OnSelectionChanged(selStart, selEnd);
    }

    private static readonly Field? EditorField = CreateEditorField();
    private static readonly Field? CursorDrawableField = CreateCursorDrawableField();

    private static Field? CreateEditorField()
    {
        if (OperatingSystem.IsAndroidVersionAtLeast(29))
        {
            return null;
        }
        try
        {
            var field = Class
                .FromType(typeof(TextView))
                .GetDeclaredField("mEditor");
            field.Accessible = true;
            return field;
        }
        catch
        {
            return null;
        }
    }

    private static Field? CreateCursorDrawableField()
    {
        if (OperatingSystem.IsAndroidVersionAtLeast(29))
        {
            return null;
        }
        try
        {
            var editorClass = Class.ForName("android.widget.Editor");
            var field = editorClass.GetDeclaredField("mCursorDrawable");
            field.Accessible = true;
            return field;
        }
        catch
        {
            return null;
        }
    }

    public void SetCursorColor(Color color)
    {
        var platformColor = color.ToPlatform();
        if (OperatingSystem.IsAndroidVersionAtLeast(29))
        {
            TextCursorDrawable?.SetTint(platformColor);
            return;
        }
        try
        {
            var drawable = ContextCompat.GetDrawable(Context, ResourceConstant.Drawable.abc_text_cursor_material);
            if (drawable is null)
            {
                return;
            }
            drawable.SetTint(platformColor);
            if (EditorField is null || CursorDrawableField is null)
                return;

            var editor = EditorField.Get(this);
            if (editor is null)
                return;

            CursorDrawableField.Set(editor, new[] { drawable, drawable });
        }
        catch
        {
            // Ignore and use default cursor.
        }
    }
}
