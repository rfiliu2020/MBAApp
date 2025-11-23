namespace MBAApp.Behaviors;

// Behavior para animar un elemento cuando aparece
public class FadeInBehavior : Behavior<VisualElement>
{
    public uint Duration { get; set; } = 500;

    protected override void OnAttachedTo(VisualElement bindable)
    {
        base.OnAttachedTo(bindable);
        bindable.Opacity = 0;
        bindable.Loaded += OnLoaded;
    }

    protected override void OnDetachingFrom(VisualElement bindable)
    {
        bindable.Loaded -= OnLoaded;
        base.OnDetachingFrom(bindable);
    }

    private async void OnLoaded(object? sender, EventArgs e)
    {
        if (sender is VisualElement element)
        {
            await element.FadeTo(1, Duration, Easing.CubicOut);
        }
    }
}
