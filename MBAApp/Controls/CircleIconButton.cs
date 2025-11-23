using Microsoft.Maui.Controls.Shapes;

namespace MBAApp.Controls;

// Control de botón circular con icono
public class CircleIconButton : ContentView
{
    public static readonly BindableProperty IconSourceProperty =
        BindableProperty.Create(nameof(IconSource), typeof(ImageSource), typeof(CircleIconButton));

    public static readonly BindableProperty IconTextProperty =
        BindableProperty.Create(nameof(IconText), typeof(string), typeof(CircleIconButton), string.Empty);

    public static readonly BindableProperty ButtonTextProperty =
        BindableProperty.Create(nameof(ButtonText), typeof(string), typeof(CircleIconButton), string.Empty);

    public static readonly BindableProperty ButtonSizeProperty =
        BindableProperty.Create(nameof(ButtonSize), typeof(double), typeof(CircleIconButton), 64.0);

    public static readonly BindableProperty CommandProperty =
        BindableProperty.Create(nameof(Command), typeof(ICommand), typeof(CircleIconButton));

    public static readonly BindableProperty CommandParameterProperty =
        BindableProperty.Create(nameof(CommandParameter), typeof(object), typeof(CircleIconButton));

    public ImageSource IconSource
    {
        get => (ImageSource)GetValue(IconSourceProperty);
        set => SetValue(IconSourceProperty, value);
    }

    public string IconText
    {
        get => (string)GetValue(IconTextProperty);
        set => SetValue(IconTextProperty, value);
    }

    public string ButtonText
    {
        get => (string)GetValue(ButtonTextProperty);
        set => SetValue(ButtonTextProperty, value);
    }

    public double ButtonSize
    {
        get => (double)GetValue(ButtonSizeProperty);
        set => SetValue(ButtonSizeProperty, value);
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

    public static readonly BindableProperty IsErrorProperty =
    BindableProperty.Create(nameof(IsError), typeof(bool), typeof(CircleIconButton), false, propertyChanged: OnVisualStateChanged);

    public static readonly BindableProperty IsEnabledProperty =
        BindableProperty.Create(nameof(IsEnabled), typeof(bool), typeof(CircleIconButton), true, propertyChanged: OnVisualStateChanged);

    public bool IsError
    {
        get => (bool)GetValue(IsErrorProperty);
        set => SetValue(IsErrorProperty, value);
    }

    public new bool IsEnabled
    {
        get => (bool)GetValue(IsEnabledProperty);
        set => SetValue(IsEnabledProperty, value);
    }

    public CircleIconButton()
    {
        BuildUI();
    }

    private Border? _border;

    private void BuildUI()
    {
        var mainLayout = new VerticalStackLayout
        {
            Spacing = 8,
            HorizontalOptions = LayoutOptions.Center
        };

        var grid = new Grid();

        var image = new Image { WidthRequest = 32, HeightRequest = 32, HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.Center };
        image.SetBinding(Image.SourceProperty, new Binding(nameof(IconSource), source: this));
        image.SetBinding(Image.IsVisibleProperty, new Binding(nameof(IconSource), source: this, converter: new NullToBoolConverter()));

        var iconLabel = new Label { FontSize = 32, HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.Center, TextColor = Colors.White };
        iconLabel.SetBinding(Label.TextProperty, new Binding(nameof(IconText), source: this));
        iconLabel.SetBinding(Label.IsVisibleProperty, new Binding(nameof(IconText), source: this, converter: new StringIsNotNullOrEmptyConverter()));

        grid.Children.Add(image);
        grid.Children.Add(iconLabel);

        _border = new Border
        {
            Stroke = Colors.Transparent,
            BackgroundColor = Application.Current?.Resources["SecondaryTeal"] as Color,
            StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(999) },
            Padding = 0,
            Shadow = new Shadow { Brush = Brush.Black, Offset = new Point(2, 2), Radius = 6, Opacity = 0.4f },
            Content = grid
        };
        _border.SetBinding(WidthRequestProperty, new Binding(nameof(ButtonSize), source: this));
        _border.SetBinding(HeightRequestProperty, new Binding(nameof(ButtonSize), source: this));

        var tapGesture = new TapGestureRecognizer();
        tapGesture.Tapped += async (s, e) =>
        {
            if (IsEnabled)
            {
                await _border.ScaleTo(0.95, 50);
                await _border.ScaleTo(1.0, 50);
                Command?.Execute(CommandParameter);
            }
        };
        _border.GestureRecognizers.Add(tapGesture);

        var textLabel = new Label
        {
            FontSize = 12,
            FontFamily = "OpenSansSemibold",
            HorizontalTextAlignment = TextAlignment.Center,
            TextColor = Application.Current?.Resources["TextPrimary"] as Color
        };
        textLabel.SetBinding(Label.TextProperty, new Binding(nameof(ButtonText), source: this));

        mainLayout.Children.Add(_border);
        mainLayout.Children.Add(textLabel);

        Content = mainLayout;

        UpdateVisualState();
    }

    private static void OnVisualStateChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is CircleIconButton button)
            button.UpdateVisualState();
    }

    private void UpdateVisualState()
    {
        if (_border == null) return;

        if (!IsEnabled)
        {
            _border.BackgroundColor = Colors.Gray;
            _border.Shadow = null;
        }
        else if (IsError)
        {
            _border.BackgroundColor = Colors.Red;
            _border.Shadow = new Shadow { Brush = Brush.Red, Offset = new Point(0, 0), Radius = 10, Opacity = 0.6f };
        }
        else
        {
            _border.BackgroundColor = Application.Current?.Resources["SecondaryTeal"] as Color;
            _border.Shadow = new Shadow { Brush = Brush.Black, Offset = new Point(2, 2), Radius = 6, Opacity = 0.4f };
        }
    }




    private class NullToBoolConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
        {
            return value != null;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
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
