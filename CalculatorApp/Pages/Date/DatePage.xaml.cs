namespace CalculatorApp.Pages.Date;

public partial class DatePage
{
    private const double PortraitDisplayHeight = 0.4;

    public DatePage(DatePageViewModel pageViewModel)
    {
        InitializeComponent();
        BindingContext = pageViewModel;
        InitializeLayout(RootGrid, Display, Keypad, PortraitDisplayHeight);
    }
}
