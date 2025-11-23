namespace MBAApp.Services;

public class PreferencesService : IPreferencesService
{
    public T Get<T>(string key, T defaultValue)
    {
        if (typeof(T) == typeof(string))
        {
            return (T)(object)Preferences.Get(key, defaultValue?.ToString() ?? string.Empty);
        }
        else if (typeof(T) == typeof(int))
        {
            return (T)(object)Preferences.Get(key, Convert.ToInt32(defaultValue));
        }
        else if (typeof(T) == typeof(bool))
        {
            return (T)(object)Preferences.Get(key, Convert.ToBoolean(defaultValue));
        }
        else if (typeof(T) == typeof(DateTime))
        {
            return (T)(object)Preferences.Get(key, Convert.ToDateTime(defaultValue));
        }

        return defaultValue;
    }

    public void Set<T>(string key, T value)
    {
        if (value is string stringValue)
        {
            Preferences.Set(key, stringValue);
        }
        else if (value is int intValue)
        {
            Preferences.Set(key, intValue);
        }
        else if (value is bool boolValue)
        {
            Preferences.Set(key, boolValue);
        }
        else if (value is DateTime dateValue)
        {
            Preferences.Set(key, dateValue);
        }
    }

    public void Remove(string key)
    {
        Preferences.Remove(key);
    }

    public void Clear()
    {
        Preferences.Clear();
    }
}