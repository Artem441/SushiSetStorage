using Belchikov_453501.UI.Pages;
using Microsoft.Extensions.DependencyInjection;

namespace Belchikov_453501.UI;

public partial class App : Microsoft.Maui.Controls.Application
{
    [Obsolete("Obsolete")]
    public App()
    {
        InitializeComponent();
        MainPage = new AppShell();
        Routing.RegisterRoute(nameof(ItemDetailsContentPage),
            typeof(ItemDetailsContentPage));
        Routing.RegisterRoute(nameof(AddEditItemPage),
            typeof(AddEditItemPage));
        Routing.RegisterRoute(nameof(AddEditSetPage),
            typeof(AddEditSetPage));
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = base.CreateWindow(activationState);
        const double desiredWidth = 460;
        const double desiredHeight = 800;

        window.Width = desiredWidth;
        window.Height = desiredHeight;

        
        window.MinimumWidth = desiredWidth;
        window.MaximumWidth = desiredWidth;     
        window.MinimumHeight = desiredHeight;
        window.MaximumHeight = desiredHeight;   

        
        window.X = (DeviceDisplay.Current.MainDisplayInfo.Width / DeviceDisplay.Current.MainDisplayInfo.Density - desiredWidth) / 2;
        window.Y = (DeviceDisplay.Current.MainDisplayInfo.Height / DeviceDisplay.Current.MainDisplayInfo.Density - desiredHeight) / 2;

        return window;
        
    }
}