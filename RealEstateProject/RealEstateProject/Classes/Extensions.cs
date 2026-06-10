using System.Windows;

namespace RealEstateProject.Classes;

public static class UIElementExtensions
{
    public static void SetToVisibleOrHidden(this UIElement element, bool show)
    {
        element.Visibility = show ? Visibility.Visible : Visibility.Hidden;
    }

    public static void SetToVisibleOrCollapsed(this UIElement element, bool show)
    {
        element.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
    }
}
