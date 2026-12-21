using System.ComponentModel;

namespace CalculatorApp.Pages.Shared.Events;

public static class PropertyChangedExtensions
{
    extension(INotifyPropertyChanged source)
    {
        // The handler holds the target weakly, so a long-lived source (a settings singleton)
        // does not keep it alive; it removes itself once the target is gone. Pass a static
        // lambda, so the target is not captured.
        public void SubscribeWeakly<TTarget>(TTarget target,
            Action<TTarget, string?> onPropertyChanged) where TTarget : class
        {
            var weakTarget = new WeakReference<TTarget>(target);
            void handler(object? _, PropertyChangedEventArgs e)
            {
                if (weakTarget.TryGetTarget(out var liveTarget))
                {
                    onPropertyChanged(liveTarget, e.PropertyName);
                }
                else
                {
                    source.PropertyChanged -= handler;
                }
            }

            source.PropertyChanged += handler;
        }
    }
}
