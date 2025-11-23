namespace MBAApp.Behaviors;

// Behavior para efecto de "sacudida" en validación
public class ShakeAnimationBehavior : Behavior<VisualElement>
{
    public static readonly BindableProperty TriggerProperty =
        BindableProperty.Create(nameof(Trigger), typeof(bool), typeof(ShakeAnimationBehavior), false,
            propertyChanged: OnTriggerChanged);

    public bool Trigger
    {
        get => (bool)GetValue(TriggerProperty);
        set => SetValue(TriggerProperty, value);
    }

    private VisualElement? _associatedObject;

    protected override void OnAttachedTo(VisualElement bindable)
    {
        base.OnAttachedTo(bindable);
        _associatedObject = bindable;
    }

    protected override void OnDetachingFrom(VisualElement bindable)
    {
        base.OnDetachingFrom(bindable);
        _associatedObject = null;
    }

    private static async void OnTriggerChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is ShakeAnimationBehavior behavior &&
            behavior._associatedObject != null &&
            newValue is bool trigger && trigger)
        {
            await behavior.AnimateShake();
        }
    }

    private async Task AnimateShake()
    {
        if (_associatedObject == null)
            return;

        await _associatedObject.TranslateTo(-10, 0, 50);
        await _associatedObject.TranslateTo(10, 0, 50);
        await _associatedObject.TranslateTo(-10, 0, 50);
        await _associatedObject.TranslateTo(10, 0, 50);
        await _associatedObject.TranslateTo(0, 0, 50);
    }
}
