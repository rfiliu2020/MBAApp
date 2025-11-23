namespace MBAApp.Services;

// Extension methods para uso más limpio
public static class NavigationServiceExtensions
{
    public static NavigationBuilder To(this INavigationService navigationService, string route)
    {
        return new NavigationBuilder(route);
    }

    // Navegación específica de tu app
    public static Task ToBlindReceiveDetailsAsync(this INavigationService navigationService, int orderId)
    {
        return navigationService.To("blindReceive/details")
            .WithParameter("orderId", orderId)
            .NavigateAsync(navigationService);
    }

    public static Task ToLocationScanAsync(this INavigationService navigationService, string location)
    {
        return navigationService.To("location/scan")
            .WithParameter("location", location)
            .NavigateAsync(navigationService);
    }
}