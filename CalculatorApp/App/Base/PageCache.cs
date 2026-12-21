using System.Diagnostics.CodeAnalysis;

namespace CalculatorApp.App.Base;

/// <summary>
/// Keeps pages after they are left.
/// </summary>
public class PageCache
{
    private readonly Dictionary<Type, Page> _drawerPages = [];
    private readonly Dictionary<Type, Page> _settingsPages = [];

    public TPage GetOrCreateDrawerPage<
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TPage>(
        IServiceProvider services) where TPage : Page =>
        GetOrCreate<TPage>(_drawerPages, services);

    public TPage GetOrCreateSettingsPage<
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TPage>(
        IServiceProvider services) where TPage : Page
    {
        if (_settingsPages.TryGetValue(typeof(TPage), out var cachedPage) &&
            cachedPage is { Handler: not null } or { Parent: not null })
        {
            _settingsPages.Remove(typeof(TPage));
        }

        return GetOrCreate<TPage>(_settingsPages, services);
    }

    public void OnNavigated(object? sender, ShellNavigatedEventArgs e)
    {
        if (e.Source is ShellNavigationSource.Push)
        {
            _drawerPages.Clear();
        }
    }

    private static TPage GetOrCreate<
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TPage>(
        Dictionary<Type, Page> pages, IServiceProvider services) where TPage : Page
    {
        if (pages.TryGetValue(typeof(TPage), out var cachedPage))
        {
            return (TPage)cachedPage;
        }

        var page = ActivatorUtilities.CreateInstance<TPage>(services);
        pages[typeof(TPage)] = page;
        return page;
    }
}
