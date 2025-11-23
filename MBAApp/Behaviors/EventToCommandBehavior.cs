namespace MBAApp.Behaviors;

// Behavior para convertir eventos en comandos
public class EventToCommandBehavior : Behavior<VisualElement>
{
    public static readonly BindableProperty EventNameProperty =
        BindableProperty.Create(nameof(EventName), typeof(string), typeof(EventToCommandBehavior));

    public static readonly BindableProperty CommandProperty =
        BindableProperty.Create(nameof(Command), typeof(ICommand), typeof(EventToCommandBehavior));

    public static readonly BindableProperty CommandParameterProperty =
        BindableProperty.Create(nameof(CommandParameter), typeof(object), typeof(EventToCommandBehavior));

    public string EventName
    {
        get => (string)GetValue(EventNameProperty);
        set => SetValue(EventNameProperty, value);
    }

    public ICommand Command
    {
        get => (ICommand)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    public object CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    private Delegate? _eventHandler;

    protected override void OnAttachedTo(VisualElement bindable)
    {
        base.OnAttachedTo(bindable);
        RegisterEvent(bindable, EventName);
    }

    protected override void OnDetachingFrom(VisualElement bindable)
    {
        DeregisterEvent(bindable, EventName);
        base.OnDetachingFrom(bindable);
    }

    private void RegisterEvent(object obj, string eventName)
    {
        var eventInfo = obj.GetType().GetEvent(eventName);
        if (eventInfo != null)
        {
            var methodInfo = typeof(EventToCommandBehavior).GetMethod(nameof(OnEventRaised),
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            _eventHandler = Delegate.CreateDelegate(eventInfo.EventHandlerType!, this, methodInfo!);
            eventInfo.AddEventHandler(obj, _eventHandler);
        }
    }

    private void DeregisterEvent(object obj, string eventName)
    {
        if (_eventHandler == null)
            return;

        var eventInfo = obj.GetType().GetEvent(eventName);
        eventInfo?.RemoveEventHandler(obj, _eventHandler);
        _eventHandler = null;
    }

    private void OnEventRaised(object? sender, EventArgs e)
    {
        if (Command?.CanExecute(CommandParameter) == true)
        {
            Command.Execute(CommandParameter);
        }
    }
}
