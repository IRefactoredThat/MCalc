using System.ComponentModel;
using CalculatorApp.Pages.Settings.Layout;
using CalculatorApp.Pages.Settings.Formatting;
using Essentials.Calculator;
using Essentials.Numerics;

namespace CalculatorApp.Pages.Calculator.Buttons;

public interface IBaseButtonViewModel
{
    LayoutItemCategory Category { get; }
    string Text { get; }
    bool IsEnabled => true;
    void NumeralSystemChange(NumeralSystem newBase) { }
}

public interface ICalculatorButtonViewModel : IBaseButtonViewModel
{
    public IToken Token { get; }
}

public class AngleModeButtonViewModel : IBaseButtonViewModel
{
    public string Text => nameof(AngleMode.DEG);
    public LayoutItemCategory Category => LayoutItemCategory.Special;
}

public class ClearButtonViewModel : IBaseButtonViewModel
{
    public string Text => "AC";
    public LayoutItemCategory Category => LayoutItemCategory.Special;
}

public class InverseButtonViewModel : IBaseButtonViewModel
{
    public string Text => "1/2";
    public LayoutItemCategory Category => LayoutItemCategory.Special;
}

public class CycleBaseViewModel : IBaseButtonViewModel
{
    public string Text => "BIN";
    public LayoutItemCategory Category => LayoutItemCategory.Special;
}

public class EqualButtonViewModel : IBaseButtonViewModel
{
    public string Text => "=";
    public LayoutItemCategory Category => LayoutItemCategory.Special;
}

public class BackspaceButtonViewModel : IBaseButtonViewModel
{
    public string Text => "⌫";
    public LayoutItemCategory Category => LayoutItemCategory.Special;
}

public class NumberButtonViewModel(NumberToken token) : ICalculatorButtonViewModel, INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    public string Text => token.Value;
    public LayoutItemCategory Category => LayoutItemCategory.Numbers;
    public IToken Token => token;

    public bool IsEnabled
    {
        get;
        private set
        {
            if (field == value)
            {
                return;
            }

            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsEnabled)));
        }
    } = true;

    public void NumeralSystemChange(NumeralSystem newBase) => IsEnabled = newBase switch
    {
        NumeralSystem.Binary => Text[0] < '2',
        NumeralSystem.Octal => Text[0] < '8',
        NumeralSystem.Decimal => Text[0] <= '9',
        _ => true
    };
}

public class PrimaryButtonViewModel(OperatorToken token) : ICalculatorButtonViewModel
{
    public string Text => token.Value;
    public LayoutItemCategory Category => LayoutItemCategory.Primary;
    public IToken Token => token;
}

public class SecondaryButtonViewModel(OperatorToken token) : ICalculatorButtonViewModel
{
    public string Text => token.Value;
    public LayoutItemCategory Category => LayoutItemCategory.Secondary;
    public IToken Token => token;
}
public class AlternateButtonViewModel(OperatorToken token,
    OperatorToken alternateToken, LayoutItemCategory category)
    : ICalculatorButtonViewModel, INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    public string Text => Token.Value;
    public LayoutItemCategory Category => category;

    public IToken Token
    {
        get;
        private set
        {
            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Token)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Text)));
        }
    } = token;

    public void ToAlternate() => Token =
        ReferenceEquals(Token, alternateToken) ? token : alternateToken;
}

public class DecimalSeparatorButtonViewModel :
    ICalculatorButtonViewModel, INotifyPropertyChanged
{
    public DecimalSeparatorButtonViewModel(FormattingSettings formattingSettings)
    {
        Separator = formattingSettings.DecimalSeparator;

        var weakSelf = new WeakReference<DecimalSeparatorButtonViewModel>(this);
        PropertyChangedEventHandler? handler = null;
        handler = (sender, args) =>
        {
            if (!weakSelf.TryGetTarget(out var self))
            {
                ((FormattingSettings)sender!).PropertyChanged -= handler;
                return;
            }

            if (args.PropertyName == nameof(FormattingSettings.DecimalSeparator))
            {
                self.Separator = ((FormattingSettings)sender!).DecimalSeparator;
            }
        };
        formattingSettings.PropertyChanged += handler;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public DecimalSeparator Separator
    {
        get;
        set
        {
            field = value;
            Token = new NumberToken(((char)Separator).ToString(), value);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Text)));
        }
    }

    public string Text => Token.Value;
    public LayoutItemCategory Category => LayoutItemCategory.Numbers;

    public bool IsEnabled
    {
        get;
        private set
        {
            if (field == value)
            {
                return;
            }

            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsEnabled)));
        }
    } = true;

    public void NumeralSystemChange(NumeralSystem newBase) => IsEnabled = true;

    public IToken Token
    {
        get;
        private set
        {
            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Token)));
        }
    } = null!;
}
