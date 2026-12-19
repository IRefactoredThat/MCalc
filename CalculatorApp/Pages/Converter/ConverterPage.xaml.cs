namespace CalculatorApp.Pages.Converter;

public partial class ConverterPage
{
    public ConverterPage(ConverterPageViewModel pageViewModel)
    {
        InitializeComponent();
        BindingContext = pageViewModel;
        InitializeLayout(RootGrid, Display, Keypad);
    }
}
