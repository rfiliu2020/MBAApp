using Microsoft.Maui.Controls.Shapes;

namespace MBAApp.Controls;

// Control de Input con Label y validación
public class FormEntry : ContentView
{
    public static readonly BindableProperty LabelTextProperty =
        BindableProperty.Create(nameof(LabelText), typeof(string), typeof(FormEntry), string.Empty);

    public static readonly BindableProperty PlaceholderProperty =
        BindableProperty.Create(nameof(Placeholder), typeof(string), typeof(FormEntry), string.Empty);

    public static readonly BindableProperty TextProperty =
        BindableProperty.Create(nameof(Text), typeof(string), typeof(FormEntry), string.Empty,
            BindingMode.TwoWay);

    public static readonly BindableProperty IsPasswordProperty =
        BindableProperty.Create(nameof(IsPassword), typeof(bool), typeof(FormEntry), false);

    public static readonly BindableProperty KeyboardProperty =
        BindableProperty.Create(nameof(Keyboard), typeof(Keyboard), typeof(FormEntry), Keyboard.Default);

    public static readonly BindableProperty ErrorTextProperty =
        BindableProperty.Create(nameof(ErrorText), typeof(string), typeof(FormEntry), string.Empty);

    public string LabelText
    {
        get => (string)GetValue(LabelTextProperty);
        set => SetValue(LabelTextProperty, value);
    }

    public string Placeholder
    {
        get => (string)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }

    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public bool IsPassword
    {
        get => (bool)GetValue(IsPasswordProperty);
        set => SetValue(IsPasswordProperty, value);
    }

    public Keyboard Keyboard
    {
        get => (Keyboard)GetValue(KeyboardProperty);
        set => SetValue(KeyboardProperty, value);
    }

    public string ErrorText
    {
        get => (string)GetValue(ErrorTextProperty);
        set => SetValue(ErrorTextProperty, value);
    }

    public FormEntry()
    {
        BuildUI();
    }

    private void BuildUI()
    {
        var mainLayout = new VerticalStackLayout
        {
            Spacing = 8
        };

        var label = new Label
        {
            FontSize = 14,
            FontFamily = "OpenSansSemibold",
            TextColor = Application.Current?.Resources["TextPrimary"] as Color
        };
        label.SetBinding(Label.TextProperty, new Binding(nameof(LabelText), source: this));

        var border = new Border
        {
            StrokeShape = new RoundRectangle { CornerRadius = 8 },
            Stroke = Application.Current?.Resources["BorderLight"] as Color,
            StrokeThickness = 1,
            BackgroundColor = Application.Current?.Resources["BackgroundWhite"] as Color,
            Padding = new Thickness(12, 8)
        };

        var entry = new Entry
        {
            FontSize = 14,
            BackgroundColor = Colors.Transparent
        };
        entry.SetBinding(Entry.TextProperty, new Binding(nameof(Text), source: this, mode: BindingMode.TwoWay));
        entry.SetBinding(Entry.PlaceholderProperty, new Binding(nameof(Placeholder), source: this));
        entry.SetBinding(Entry.IsPasswordProperty, new Binding(nameof(IsPassword), source: this));
        entry.SetBinding(Entry.KeyboardProperty, new Binding(nameof(Keyboard), source: this));

        border.Content = entry;

        var errorLabel = new Label
        {
            FontSize = 12,
            TextColor = Application.Current?.Resources["ErrorRed"] as Color,
            Margin = new Thickness(0, 4, 0, 0)
        };
        errorLabel.SetBinding(Label.TextProperty, new Binding(nameof(ErrorText), source: this));
        errorLabel.SetBinding(Label.IsVisibleProperty,
            new Binding(nameof(ErrorText), source: this, converter: new StringIsNotNullOrEmptyConverter()));

        mainLayout.Children.Add(label);
        mainLayout.Children.Add(border);
        mainLayout.Children.Add(errorLabel);

        Content = mainLayout;
    }

    private class StringIsNotNullOrEmptyConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
        {
            return !string.IsNullOrWhiteSpace(value as string);
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}