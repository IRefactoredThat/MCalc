namespace CalculatorApp.App.Base;

public partial class AppShellItem
{
    public AppShellItem() => InitializeComponent();

    private void OnItemClicked(object? sender, EventArgs e)
    {
        if (BindingContext is not FlyoutItem item)
        {
            return;
        }

        Shell.Current.CurrentItem = item;
        Shell.Current.FlyoutIsPresented = false;
    }
}
