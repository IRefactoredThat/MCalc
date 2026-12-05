using CalculatorApp.Platforms.Android.Extensions;
using CalculatorApp.SettingsPage.Typography;

namespace CalculatorApp.CalculatorPage.Input;

public class AutoFontSizeBehavior(TextExtensions textExtensions) : Behavior<Entry>
{
    private Entry _entry = null!;
    private VisualElement? _container;

    protected override void OnAttachedTo(Entry bindable)
    {
        base.OnAttachedTo(bindable);

        _entry = bindable;

        if (_entry.IsLoaded)
        {
            AttachHandlers();
        }
        else
        {
            _entry.Loaded += OnLoaded;
        }
    }

    private void OnLoaded(object? sender, EventArgs e)
    {
        _entry.Loaded -= OnLoaded;
        AttachHandlers();
    }

    private void AttachHandlers()
    {
        _container = _entry.Parent as VisualElement;

        _entry.TextChanged += OnTextChanged;
        _entry.SizeChanged += OnSizeChanged;

        if (_container is not null)
        {
            _container.SizeChanged += OnSizeChanged;
        }

        UpdateFontSize();
    }

    protected override void OnDetachingFrom(Entry bindable)
    {
        bindable.Loaded -= OnLoaded;
        bindable.TextChanged -= OnTextChanged;
        bindable.SizeChanged -= OnSizeChanged;

        if (_container is not null)
        {
            _container.SizeChanged -= OnSizeChanged;
        }

        base.OnDetachingFrom(bindable);
    }

    private void OnTextChanged(object? sender, EventArgs e) => UpdateFontSize();

    private void OnSizeChanged(object? sender, EventArgs e) => UpdateFontSize();

    private void UpdateFontSize()
    {
        var availableWidth = (_container?.Width ?? 0) * TypographySettings.InputWidthFactor;

        if (availableWidth <= 0)
        {
            return;
        }

        _entry.FontSize = textExtensions
            .BestFontSize(_entry.Text, _entry.FontFamily, availableWidth);
    }
}
