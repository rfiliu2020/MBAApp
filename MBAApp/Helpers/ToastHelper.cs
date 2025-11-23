using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;

namespace MBAApp.Helpers;

/// <summary>
/// Helper para mostrar Toasts en toda la aplicación
/// </summary>
public static class ToastHelper
{
    /// <summary>
    /// Muestra un Toast corto (2 segundos)
    /// </summary>
    public static async Task ShowShortAsync(string message)
    {
        var toast = Toast.Make(message, ToastDuration.Short, 14);
        await toast.Show();
    }

    /// <summary>
    /// Muestra un Toast largo (3.5 segundos)
    /// </summary>
    public static async Task ShowLongAsync(string message)
    {
        var toast = Toast.Make(message, ToastDuration.Long, 14);
        await toast.Show();
    }

    /// <summary>
    /// Muestra un Toast de éxito (con duración personalizable)
    /// </summary>
    public static async Task ShowSuccessAsync(string message, ToastDuration duration = ToastDuration.Short)
    {
        var toast = Toast.Make($"✅ {message}", duration, 14);
        await toast.Show();
    }

    /// <summary>
    /// Muestra un Toast de error
    /// </summary>
    public static async Task ShowErrorAsync(string message, ToastDuration duration = ToastDuration.Short)
    {
        var toast = Toast.Make($"❌ {message}", duration, 14);
        await toast.Show();
    }

    /// <summary>
    /// Muestra un Toast de advertencia
    /// </summary>
    public static async Task ShowWarningAsync(string message, ToastDuration duration = ToastDuration.Short)
    {
        var toast = Toast.Make($"⚠️ {message}", duration, 14);
        await toast.Show();
    }

    /// <summary>
    /// Muestra un Toast de información
    /// </summary>
    public static async Task ShowInfoAsync(string message, ToastDuration duration = ToastDuration.Short)
    {
        var toast = Toast.Make($"ℹ️ {message}", duration, 14);
        await toast.Show();
    }

    /// <summary>
    /// Muestra un Toast personalizado
    /// </summary>
    public static async Task ShowCustomAsync(
        string message,
        ToastDuration duration = ToastDuration.Short,
        double fontSize = 14)
    {
        var toast = Toast.Make(message, duration, fontSize);
        await toast.Show();
    }
}