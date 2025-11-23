namespace MBAApp.Services;

// Clase helper para construir rutas con parámetros
public class NavigationBuilder
{
    private string _route;
    private readonly Dictionary<string, object> _parameters = new();

    public NavigationBuilder(string route)
    {
        _route = route;
    }

    public NavigationBuilder WithParameter(string key, object value)
    {
        _parameters[key] = value;
        return this;
    }

    public NavigationBuilder WithQueryParameter(string key, string value)
    {
        var separator = _route.Contains('?') ? "&" : "?";
        _route += $"{separator}{key}={Uri.EscapeDataString(value)}";
        return this;
    }

    public string Build() => _route;

    public IDictionary<string, object> GetParameters() => _parameters;

    public async Task NavigateAsync(INavigationService navigationService, bool animate = true)
    {
        if (_parameters.Count > 0)
        {
            await navigationService.NavigateToAsync(_route, _parameters, animate);
        }
        else
        {
            await navigationService.NavigateToAsync(_route, animate);
        }
    }
}