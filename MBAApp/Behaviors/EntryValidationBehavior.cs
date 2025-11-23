namespace MBAApp.Behaviors;

// Behavior para validación de Entry en tiempo real
public class EntryValidationBehavior : Behavior<Entry>
{
    public static readonly BindableProperty IsValidProperty =
        BindableProperty.Create(nameof(IsValid), typeof(bool), typeof(EntryValidationBehavior), true,
            BindingMode.TwoWay);

    public bool IsValid
    {
        get => (bool)GetValue(IsValidProperty);
        set => SetValue(IsValidProperty, value);
    }

    public Func<string, bool>? ValidationFunc { get; set; }

    protected override void OnAttachedTo(Entry entry)
    {
        base.OnAttachedTo(entry);
        entry.TextChanged += OnTextChanged;
    }

    protected override void OnDetachingFrom(Entry entry)
    {
        entry.TextChanged -= OnTextChanged;
        base.OnDetachingFrom(entry);
    }

    private void OnTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (ValidationFunc != null && sender is Entry entry)
        {
            IsValid = ValidationFunc(e.NewTextValue ?? string.Empty);

            // Cambiar el color del borde según la validación
            entry.TextColor = IsValid
                ? Application.Current?.Resources["TextPrimary"] as Color ?? Colors.Black
                : Application.Current?.Resources["ErrorRed"] as Color ?? Colors.Red;
        }
    }
}
