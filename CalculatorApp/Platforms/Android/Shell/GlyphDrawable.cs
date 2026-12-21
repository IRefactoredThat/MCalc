using Android.Graphics;
using Android.Graphics.Drawables;
using AndroidX.DynamicAnimation;
using CalculatorApp.Pages.Settings.Animations;
using CalculatorApp.Platforms.Android.Common;
using AColor = Android.Graphics.Color;
using APaint = Android.Graphics.Paint;
using MaterialSymbols = CalculatorApp.Resources.Fonts.MaterialSymbols;

namespace CalculatorApp.Platforms.Android.Shell;

internal sealed class GlyphDrawable : Drawable
{
    private const float LineThickness = 80f / 960f;
    private const float MenuLineEnd = 320f / 960f;
    private const float MenuLineSpacing = 200f / 960f;
    private const float ArrowTip = -263.5f / 960f;
    private const float ArrowShaftEnd = 280f / 960f;
    private const float ArrowHeadHeight = 263.5f / 960f;

    private const float MorphTurn = 180f;

    private const float OutOfViewDistance = 1.5f;
    private const float SlideDistance = 0.8f;
    private const float AnimationStiffness = 200f;

    private const float BouncyDampingRatio = 0.7f;
    private const float SmoothDampingRatio = 1;
    private const float BouncySlideInDampingRatio = 0.6f;

    private readonly Typeface? _typeface;
    private readonly float _size;
    private readonly AColor _color;
    private readonly APaint _paint = new(PaintFlags.AntiAlias);
    private readonly float _baselineOffset;
    private readonly SpringValue _morph;
    private readonly SpringValue _slide;
    private float _slideInDampingRatio;
    private bool _isSlidingOut;
    private int _alpha;
    private bool _isMorphing;

    public GlyphDrawable(string glyph, Typeface? typeface, float size, AColor color)
    {
        Glyph = glyph;
        _typeface = typeface;
        _size = size;
        _color = color;
        _morph = new SpringValue(DynamicAnimation.MinVisibleChangeScale, InvalidateSelf);
        _slide = new SpringValue(DynamicAnimation.MinVisibleChangeScale, OnSlideUpdate);
        _paint.SetTypeface(typeface);
        _paint.TextSize = size;
        _paint.TextAlign = APaint.Align.Center;
        _paint.StrokeWidth = LineThickness * size;
        _paint.StrokeCap = APaint.Cap.Round;
        _paint.Color = color;
        _alpha = color.A;
        _baselineOffset = -(_paint.Descent() + _paint.Ascent()) / 2f;
    }

    public string Glyph { get; }

    public bool LooksLike(string glyph, Typeface? typeface, float size, AColor color) =>
        Glyph == glyph &&
        _size == size &&
        _color == color &&
        Equals(_typeface, typeface);

    public void MorphTo(string glyph, IconAnimation iconAnimation)
    {
        if (iconAnimation is IconAnimation.None)
        {
            return;
        }

        if (!_isMorphing)
        {
            _morph.Set(GetMenuShare(Glyph));
            _isMorphing = true;
        }

        _morph.AnimateTo(GetMenuShare(glyph), AnimationStiffness, GetDampingRatio(iconAnimation));
    }

    public void TakeOverLines(GlyphDrawable previousIcon)
    {
        if (previousIcon._isMorphing)
        {
            _morph.Set(previousIcon._morph.Value, previousIcon._morph.Velocity);
        }
        else
        {
            _morph.Set(GetMenuShare(previousIcon.Glyph));
        }

        _isMorphing = true;
    }

    private static float GetMenuShare(string glyph) => glyph is MaterialSymbols.Menu ? 1 : 0;

    public void SlideThrough(IconAnimation iconAnimation)
    {
        if (iconAnimation is IconAnimation.None)
        {
            return;
        }

        _slideInDampingRatio = iconAnimation is IconAnimation.Smooth
            ? SmoothDampingRatio
            : BouncySlideInDampingRatio;
        _isSlidingOut = true;
        _slide.AnimateTo(-OutOfViewDistance - SlideDistance, AnimationStiffness,
            SmoothDampingRatio);
    }

    private void OnSlideUpdate()
    {
        if (_isSlidingOut && _slide.Value <= -OutOfViewDistance)
        {
            _isSlidingOut = false;
            _slide.Set(SlideDistance);
            _slide.AnimateTo(0, AnimationStiffness, _slideInDampingRatio);
        }

        InvalidateSelf();
    }

    private static float GetDampingRatio(IconAnimation iconAnimation) =>
        iconAnimation is IconAnimation.Smooth ? SmoothDampingRatio : BouncyDampingRatio;

    public override int IntrinsicWidth => (int)Math.Round(_size);

    public override int IntrinsicHeight => IntrinsicWidth;

    public override void Draw(Canvas canvas)
    {
        var menuShare = _isMorphing
            ? Math.Clamp(_morph.Value, 0, 1)
            : GetMenuShare(Glyph);
        var centerX = Bounds.ExactCenterX();
        var centerY = Bounds.ExactCenterY();

        _paint.Alpha = (int)(_alpha * Math.Clamp(1 - _slide.Value / SlideDistance, 0, 1));

        canvas.Save();
        canvas.Translate(_slide.Value * _size, 0);

        if (_isMorphing)
        {
            canvas.Rotate(_morph.Value * MorphTurn, centerX, centerY);
            canvas.Translate(centerX, centerY);
            DrawLines(canvas, menuShare);
        }
        else
        {
            canvas.DrawText(Glyph, centerX, centerY + _baselineOffset, _paint);
        }

        canvas.Restore();
    }

    private void DrawLines(Canvas canvas, float menuShare)
    {
        var tip = _size * float.Lerp(ArrowTip, -MenuLineEnd, menuShare);
        var shaftEnd = _size * float.Lerp(ArrowShaftEnd, MenuLineEnd, menuShare);
        var headEnd = _size * float.Lerp(0, MenuLineEnd, menuShare);
        var headTipY = _size * float.Lerp(0, MenuLineSpacing, menuShare);
        var headEndY = _size * float.Lerp(ArrowHeadHeight, MenuLineSpacing, menuShare);

        canvas.DrawLine(tip, 0, shaftEnd, 0, _paint);
        canvas.DrawLine(tip, -headTipY, headEnd, -headEndY, _paint);
        canvas.DrawLine(tip, headTipY, headEnd, headEndY, _paint);
    }

    public override void SetAlpha(int alpha)
    {
        _alpha = alpha;
        InvalidateSelf();
    }

    public override void SetColorFilter(ColorFilter? colorFilter)
    {
        _paint.SetColorFilter(colorFilter);
        InvalidateSelf();
    }

    public override int Opacity => (int)Format.Translucent;
}
