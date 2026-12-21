using Android.Content;
using Android.Content.Res;
using Android.Graphics;
using Android.Graphics.Drawables;
using Android.Text;
using AndroidX.DynamicAnimation;
using CalculatorApp.Pages.Settings.Animations;
using CalculatorApp.PlatformShared.Visuals.TextButton;
using Google.Android.Material.Shape;
using Microsoft.Maui.Platform;
using Attribute = Android.Resource.Attribute;
using Color = Android.Graphics.Color;
using Paint = Android.Graphics.Paint;
using View = Android.Views.View;

namespace CalculatorApp.Platforms.Android.Handlers;

/// <summary>
/// A plain <see cref="View"/> displaying text with rounded interactive shape.
/// </summary>
public sealed class TextButtonView : View,
    DynamicAnimation.IOnAnimationUpdateListener
{
    // The spring and pressed corners (dp) of Material 3 Expressive buttons.
    private const float PressSpringDampingRatio = 1;
    private const float PressSpringStiffness = 1600;
    private const float MinProgressChange = 0.01f;
    private const float MaxSmallButtonHeight = 48;
    private const float MaxMediumButtonHeight = 76;
    private const float SmallPressedCorner = 8;
    private const float MediumPressedCorner = 12;
    private const float LargePressedCorner = 16;

    private readonly TextPaint _textPaint = new(PaintFlags.AntiAlias);
    private readonly Paint.FontMetricsInt _fontMetrics = new();
    private readonly MaterialShapeDrawable _fill = new();
    private readonly MaterialShapeDrawable _rippleMask = new();
    private float[] _cornerRadii = [0, 0, 0, 0];
    private float _pressedCornerRadius;
    private bool _isPressedShapeShown;
    private float _pressProgress;
    private Color _textColor = Color.Black;
    private float _textOpacity = 1;

    // Created on the first click of a button with a motion
    private IconMotionAnimation? _iconMotionAnimation;

    public TextButtonView(Context context) : base(context)
    {
        _textPaint.TextAlign = Paint.Align.Center;
        _rippleMask.FillColor = ColorStateList.ValueOf(Color.White);

        using var attributes = context.ObtainStyledAttributes(
            [Attribute.ColorControlHighlight]);
        var rippleColor = attributes.GetColorStateList(0) ??
            ColorStateList.ValueOf(Color.Transparent);

        Background = new RippleDrawable(rippleColor, _fill, _rippleMask);
    }

    public bool IsSizedByText { get; set; } = true;

    public IconMotion IconMotion
    {
        get;
        set
        {
            field = value;
            _iconMotionAnimation?.Reset();
            _iconMotionAnimation = null;
        }
    }

    public IconAnimation IconAnimation { get; set; }

    public void PlayIconMotion()
    {
        if (IconMotion is IconMotion.None || IconAnimation is IconAnimation.None)
        {
            return;
        }

        _iconMotionAnimation ??= new IconMotionAnimation(IconMotion, Invalidate);
        _iconMotionAnimation.Play(IconAnimation);
    }

    protected override void OnDetachedFromWindow()
    {
        _iconMotionAnimation?.Reset();
        base.OnDetachedFromWindow();
    }

    public string Text
    {
        get;
        set
        {
            if (field == value)
            {
                return;
            }

            field = value;
            RequestTextLayout();
        }
    } = string.Empty;

    private void RequestTextLayout()
    {
        if (IsSizedByText)
        {
            RequestLayout();
        }

        Invalidate();
    }

    public void SetTextColor(Color color)
    {
        _textColor = color;
        ApplyTextColor();
    }

    public void SetTextOpacity(float opacity)
    {
        _textOpacity = Math.Clamp(opacity, 0, 1);
        ApplyTextColor();
    }

    public void SetFont(Typeface? typeface, float textSize)
    {
        _textPaint.SetTypeface(typeface);
        _textPaint.TextSize = textSize;
        RequestTextLayout();
    }

    public void SetFillColor(Color color) =>
        _fill.FillColor = ColorStateList.ValueOf(color);

    public void SetStroke(int width, Color color) => _fill.SetStroke(width, color);

    public void SetCornerRadii(float topLeft, float topRight,
        float bottomRight, float bottomLeft)
    {
        _cornerRadii = [topLeft, topRight, bottomRight, bottomLeft];
        ApplyShape();
    }

    protected override void DrawableStateChanged()
    {
        base.DrawableStateChanged();

        if (Pressed == _isPressedShapeShown)
        {
            return;
        }

        if (Pressed)
        {
            _pressedCornerRadius = GetPressedCornerRadius();
        }

        _isPressedShapeShown = Pressed;
        PressAnimation.AnimateToFinalPosition(Pressed ? 1 : 0);
    }

    // Created on first press
    private SpringAnimation PressAnimation => field ??= CreatePressAnimation();

    private SpringAnimation CreatePressAnimation()
    {
        var spring = new SpringForce();
        spring.SetDampingRatio(PressSpringDampingRatio);
        spring.SetStiffness(PressSpringStiffness);

        var animation = new SpringAnimation(new FloatValueHolder(_pressProgress));
        animation.SetSpring(spring);
        animation.SetMinimumVisibleChange(MinProgressChange);
        animation.AddUpdateListener(this);
        return animation;
    }

    public void OnAnimationUpdate(DynamicAnimation? animation, float value,
        float velocity)
    {
        _pressProgress = value;
        ApplyShape();
    }

    private float GetPressedCornerRadius()
    {
        var corner = Context.FromPixels(Height) switch
        {
            <= MaxSmallButtonHeight => SmallPressedCorner,
            <= MaxMediumButtonHeight => MediumPressedCorner,
            _ => LargePressedCorner,
        };

        return Context.ToPixels(corner);
    }

    private void ApplyShape()
    {
        var shape = new ShapeAppearanceModel.Builder()
            .SetTopLeftCornerSize(GetCurrentCornerRadius(0))
            .SetTopRightCornerSize(GetCurrentCornerRadius(1))
            .SetBottomRightCornerSize(GetCurrentCornerRadius(2))
            .SetBottomLeftCornerSize(GetCurrentCornerRadius(3))
            .Build();

        _fill.ShapeAppearanceModel = shape;
        _rippleMask.ShapeAppearanceModel = shape;
    }

    private float GetCurrentCornerRadius(int corner) =>
        Math.Max(0, float.Lerp(
            _cornerRadii[corner], _pressedCornerRadius, _pressProgress));

    private void ApplyTextColor()
    {
        var alpha = (int)Math.Round(_textColor.A * _textOpacity);
        _textPaint.Color = new Color(_textColor.R, _textColor.G, _textColor.B, alpha);
        Invalidate();
    }

    protected override void OnMeasure(int widthMeasureSpec, int heightMeasureSpec)
    {
        var textWidth = (int)Math.Ceiling(_textPaint.MeasureText(Text));
        _textPaint.GetFontMetricsInt(_fontMetrics);
        var lineHeight = _fontMetrics.Bottom - _fontMetrics.Top;

        var desiredWidth = Math.Max(MinimumWidth, textWidth + PaddingLeft + PaddingRight);
        var desiredHeight = Math.Max(MinimumHeight, lineHeight + PaddingTop + PaddingBottom);

        SetMeasuredDimension(
            ResolveSize(desiredWidth, widthMeasureSpec),
            ResolveSize(desiredHeight, heightMeasureSpec));
    }

    protected override void OnDraw(Canvas canvas)
    {
        if (Text.Length == 0 || _textPaint.Alpha == 0)
        {
            return;
        }

        var contentWidth = Width - PaddingLeft - PaddingRight;
        var contentHeight = Height - PaddingTop - PaddingBottom;

        var centerX = PaddingLeft + contentWidth / 2f;
        var centerY = PaddingTop + contentHeight / 2f;
        var baseline = centerY - (_textPaint.Descent() + _textPaint.Ascent()) / 2f;

        var textWidth = _textPaint.MeasureText(Text);

        canvas.Save();
        _iconMotionAnimation?.ApplyTo(canvas, centerX, centerY);

        // A button with a fixed size can't grow, so text that is too wide is drawn smaller.
        if (!IsSizedByText && contentWidth > 0 && textWidth > contentWidth)
        {
            var scale = contentWidth / textWidth;
            canvas.Scale(scale, scale, centerX, centerY);
        }

        canvas.DrawText(Text, centerX, baseline, _textPaint);
        canvas.Restore();
    }
}
