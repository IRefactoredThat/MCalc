using Android.Graphics;
using Android.Graphics.Drawables;
using AColor = Android.Graphics.Color;
using APaint = Android.Graphics.Paint;

namespace CalculatorApp.Platforms.Android.Shell;

internal sealed class SplitBarDrawable : Drawable
{
    private readonly APaint _displayPaint = new();
    private readonly APaint _pagePaint = new();
    private int _displayLeft = int.MinValue;
    private int _displayRight = int.MaxValue;

    public void SetColors(AColor displayColor, AColor pageColor)
    {
        _displayPaint.Color = displayColor;
        _pagePaint.Color = pageColor;
        InvalidateSelf();
    }

    public void SetDisplayEdges(int displayLeft, int displayRight)
    {
        if (_displayLeft == displayLeft && _displayRight == displayRight)
        {
            return;
        }

        _displayLeft = displayLeft;
        _displayRight = displayRight;
        InvalidateSelf();
    }

    public void ClearDisplayEdges() => SetDisplayEdges(int.MinValue, int.MaxValue);

    public override void Draw(Canvas canvas)
    {
        var bounds = Bounds;
        canvas.DrawRect(bounds, _pagePaint);

        var left = Math.Max(bounds.Left, _displayLeft);
        var right = Math.Min(bounds.Right, _displayRight);
        if (left < right)
        {
            canvas.DrawRect(left, bounds.Top, right, bounds.Bottom, _displayPaint);
        }
    }

    public override void SetAlpha(int alpha)
    {
        _displayPaint.Alpha = alpha;
        _pagePaint.Alpha = alpha;
        InvalidateSelf();
    }

    public override void SetColorFilter(ColorFilter? colorFilter)
    {
        _displayPaint.SetColorFilter(colorFilter);
        _pagePaint.SetColorFilter(colorFilter);
        InvalidateSelf();
    }

    public override int Opacity => (int)Format.Translucent;
}
