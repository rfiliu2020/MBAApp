namespace MBAApp.Services;

public class NavigationService : INavigationService
{
    public async Task NavigateToAsync(string route, bool animate = true)
    {
        await Shell.Current.GoToAsync(route, animate);
    }

    public async Task NavigateToAsync(string route, IDictionary<string, object> parameters, bool animate = true)
    {
        await Shell.Current.GoToAsync(route, animate, parameters);
    }

    public async Task GoBackAsync(bool animate = true)
    {
        await Shell.Current.GoToAsync("..", animate);
    }

    public async Task GoToRootAsync(bool animate = true)
    {
        await Shell.Current.GoToAsync("//", animate);
    }
}