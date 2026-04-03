using Belchikov_453501.UI.Pages;
using Belchikov_453501.UI.ViewModels;

namespace Belchikov_453501.UI;

public static class DependencyInjection
{
    public static IServiceCollection RegisterPages(
        this IServiceCollection services)
    {
        services.AddTransient<SushiSets>()
            .AddTransient<ItemDetails>();
        return services;
    }

    public static IServiceCollection RegisterViewModel(
        this IServiceCollection services)
    {
        services.AddTransient<SushiSetsViewModel>()
            .AddTransient<ItemDetailsViewModel>();

        return services;
    }
}