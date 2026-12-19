using Android.Graphics;
using Android.Graphics.Drawables;
using AColor = Android.Graphics.Color;
using APaint = Android.Graphics.Paint;

namespace CalculatorApp.Platforms.Android.Shell;

internal sealed class GlyphDrawable : Drawable
{
    private readonly string _glyph;
    private readonly float _verticalOffset;
    private readonly APaint _paint = new(PaintFlags.AntiAlias);

    public GlyphDrawable(string glyph, Typeface? typeface, float size, AColor color,
        float verticalOffset)
    {
        _glyph = glyph;
        _verticalOffset = verticalOffset;
        _paint.SetTypeface(typeface);
        _paint.TextSize = size;
        _paint.TextAlign = APaint.Align.Center;
        _paint.Color = color;
    }

    public override int IntrinsicWidth => (int)Math.Round(_paint.TextSize);

    public override int IntrinsicHeight => IntrinsicWidth;

    public override void Draw(Canvas canvas)
    {
        var baseline = Bounds.ExactCenterY() - (_paint.Descent() + _paint.Ascent()) / 2f + _verticalOffset;
        canvas.DrawText(_glyph, Bounds.ExactCenterX(), baseline, _paint);
    }

    public override void SetAlpha(int alpha)
    {
        _paint.Alpha = alpha;
        InvalidateSelf();
    }

    public override void SetColorFilter(ColorFilter? colorFilter)
    {
        _paint.SetColorFilter(colorFilter);
        InvalidateSelf();
    }

    public override int Opacity => (int)Format.Translucent;
}
