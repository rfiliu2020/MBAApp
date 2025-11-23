namespace MBAApp.Services.Interfaces;

public interface INavigationService
{
    Task NavigateToAsync(string route, bool animate = true);
    Task NavigateToAsync(string route, IDictionary<string, object> parameters, bool animate = true);
    Task GoBackAsync(bool animate = true);
    Task GoToRootAsync(bool animate = true);
}
