using Microsoft.Maui.Handlers;
using AndroidView = Android.Views.View;
using ILayout = Microsoft.Maui.ILayout;
using LayerType = Android.Views.LayerType;

namespace CalculatorApp.Platforms.Android.Handlers;

// A hardware layer fades the layout as one image.
public static class LayoutOpacityMapping
{
    public static void Append() =>
        LayoutHandler.Mapper.AppendToMapping(nameof(IView.Opacity), UpdateLayerType);

    private static void UpdateLayerType(ILayoutHandler handler, ILayout layout)
    {
        if ((handler.ContainerView ?? handler.PlatformView) is not AndroidView view)
        {
            return;
        }

        var layerType = layout.Opacity < 1 ? LayerType.Hardware : LayerType.None;
        if (view.LayerType != layerType)
        {
            view.SetLayerType(layerType, null);
        }
    }
}
