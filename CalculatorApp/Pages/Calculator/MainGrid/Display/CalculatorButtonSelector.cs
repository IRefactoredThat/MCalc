using CalculatorApp.Pages.Calculator.Buttons;

namespace CalculatorApp.Pages.Calculator.MainGrid.Display;

public class CalculatorButtonSelector : DataTemplateSelector
{
    public DataTemplate AngleModeButtonTemplate { get; set; } = null!;
    public DataTemplate BackspaceButtonTemplate { get; set; } = null!;
    public DataTemplate EqualButtonTemplate { get; set; } = null!;
    public DataTemplate InverseButtonTemplate { get; set; } = null!;
    public DataTemplate CycleBaseButtonTemplate { get; set; } = null!;
    public DataTemplate ClearButtonTemplate { get; set; } = null!;
    public DataTemplate NumberButtonTemplate { get; set; } = null!;
    public DataTemplate PrimaryButtonTemplate { get; set; } = null!;
    public DataTemplate SecondaryButtonTemplate { get; set; } = null!;
    public DataTemplate TrigButtonTemplate { get; set; } = null!;

    protected override DataTemplate OnSelectTemplate(object item, BindableObject container) =>
        item switch
        {
            AngleModeButtonViewModel => AngleModeButtonTemplate,
            BackspaceButtonViewModel => BackspaceButtonTemplate,
            EqualButtonViewModel => EqualButtonTemplate,
            InverseButtonViewModel => InverseButtonTemplate,
            CycleBaseViewModel => CycleBaseButtonTemplate,
            NumberButtonViewModel => NumberButtonTemplate,
            PrimaryButtonViewModel => PrimaryButtonTemplate,
            SecondaryButtonViewModel => SecondaryButtonTemplate,
            AlternateButtonViewModel => TrigButtonTemplate,
            ClearButtonViewModel => ClearButtonTemplate,
            DecimalSeparatorButtonViewModel => NumberButtonTemplate,
            _ => throw new ArgumentOutOfRangeException(nameof(item), item, null)
        };
}
