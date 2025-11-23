using System.ComponentModel;

namespace MBAApp.Behaviors;

public class MenuItemAnimationBehavior : Behavior<Border>
{
    private Border? _border;
    private bool _isAnimating = false;
    private BaseShellItem? _currentShellItem;

    protected override void OnAttachedTo(Border bindable)
    {
        base.OnAttachedTo(bindable);
        _border = bindable;

        // Escuchar cambios en el BindingContext
        bindable.BindingContextChanged += OnBindingContextChanged;

        // Si ya hay un BindingContext, registrarlo
        if (bindable.BindingContext is BaseShellItem shellItem)
        {
            RegisterShellItem(shellItem);
        }
    }

    protected override void OnDetachingFrom(Border bindable)
    {
        base.OnDetachingFrom(bindable);

        // Limpiar eventos
        bindable.BindingContextChanged -= OnBindingContextChanged;

        if (_currentShellItem != null)
        {
            _currentShellItem.PropertyChanged -= OnShellItemPropertyChanged;
            _currentShellItem = null;
        }

        _border = null;
    }

    private void OnBindingContextChanged(object? sender, EventArgs e)
    {
        if (sender is Border border && border.BindingContext is BaseShellItem shellItem)
        {
            // Desregistrar el anterior si existe
            if (_currentShellItem != null)
            {
                _currentShellItem.PropertyChanged -= OnShellItemPropertyChanged;
            }

            RegisterShellItem(shellItem);
        }
    }

    private void RegisterShellItem(BaseShellItem shellItem)
    {
        _currentShellItem = shellItem;
        _currentShellItem.PropertyChanged += OnShellItemPropertyChanged;
    }

    private async void OnShellItemPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        // Solo animar cuando cambia IsChecked
        if (e.PropertyName == nameof(BaseShellItem.IsChecked) &&
            _border != null &&
            !_isAnimating)
        {
            _isAnimating = true;

            try
            {
                if (sender is BaseShellItem shellItem && shellItem.IsChecked)
                {
                    // Animación cuando se selecciona
                    await AnimateSelection(_border);
                }
            }
            catch (Exception ex)
            {
                // Log error si es necesario
                System.Diagnostics.Debug.WriteLine($"Error en animación: {ex.Message}");
            }
            finally
            {
                _isAnimating = false;
            }
        }
    }

    private async Task AnimateSelection(Border border)
    {
        // Verificar que el border sigue válido
        if (border == null || border.Parent == null)
            return;

        try
        {
            // Animación de "pulso" elegante
            await Task.WhenAll(
                border.ScaleTo(1.05, 80, Easing.CubicOut),
                border.FadeTo(0.9, 80, Easing.CubicOut)
            );

            await Task.WhenAll(
                border.ScaleTo(1.02, 120, Easing.CubicIn),
                border.FadeTo(1.0, 120, Easing.CubicIn)
            );

            // Esperar un poco y luego ocultar el ActivityIndicator
            await Task.Delay(800); // Ajusta este tiempo según necesites

            // Buscar y ocultar el ActivityIndicator
            if (border.Content is Grid grid)
            {
                var activityIndicator = grid.Children
                    .OfType<ActivityIndicator>()
                    .FirstOrDefault();

                if (activityIndicator != null)
                {
                    await activityIndicator.FadeTo(0, 200);
                    activityIndicator.IsRunning = false;
                    activityIndicator.IsVisible = false;
                }
            }
        }
        catch
        {
            // Si hay error, resetear valores
            border.Scale = 1.02;
            border.Opacity = 1.0;
        }
    }
}