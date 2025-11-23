using Microsoft.Maui.Controls.Shapes;

namespace MBAApp.Controls;

// Control personalizado para Card con Header y contenido
public class CardView : ContentView
{
    public static readonly BindableProperty TitleProperty =
        BindableProperty.Create(nameof(Title), typeof(string), typeof(CardView), string.Empty);

    public static readonly BindableProperty SubtitleProperty =
        BindableProperty.Create(nameof(Subtitle), typeof(string), typeof(CardView), string.Empty);

    public static readonly BindableProperty CardContentProperty =
        BindableProperty.Create(nameof(CardContent), typeof(View), typeof(CardView));

    public static readonly BindableProperty HasShadowProperty =
        BindableProperty.Create(nameof(HasShadow), typeof(bool), typeof(CardView), true);

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string Subtitle
    {
        get => (string)GetValue(SubtitleProperty);
        set => SetValue(SubtitleProperty, value);
    }

    public View CardContent
    {
        get => (View)GetValue(CardContentProperty);
        set => SetValue(CardContentProperty, value);
    }

    public bool HasShadow
    {
        get => (bool)GetValue(HasShadowProperty);
        set => SetValue(HasShadowProperty, value);
    }

    public CardView()
    {
        BuildUI();
    }

    private void BuildUI()
    {
        var border = new Border
        {
            StrokeShape = new RoundRectangle { CornerRadius = 16 },
            Stroke = Application.Current?.Resources["BorderLight"] as Color,
            StrokeThickness = 1,
            BackgroundColor = Application.Current?.Resources["BackgroundWhite"] as Color,
            Padding = new Thickness(16)
        };

        if (HasShadow)
        {
            border.Shadow = Application.Current.Resources["ShadowMD"] as Shadow;
        }

        var mainLayout = new VerticalStackLayout
        {
            Spacing = 12
        };

        // Header
        var headerLayout = new VerticalStackLayout
        {
            Spacing = 4
        };

        var titleLabel = new Label
        {
            FontSize = 20,
            FontFamily = "OpenSansSemibold"
        };
        titleLabel.SetBinding(Label.TextProperty, new Binding(nameof(Title), source: this));
        titleLabel.SetBinding(Label.IsVisibleProperty,
            new Binding(nameof(Title), source: this, converter: new StringIsNotNullOrEmptyConverter()));

        var subtitleLabel = new Label
        {
            FontSize = 14,
            TextColor = Application.Current?.Resources["TextSecondary"] as Color
        };
        subtitleLabel.SetBinding(Label.TextProperty, new Binding(nameof(Subtitle), source: this));
        subtitleLabel.SetBinding(Label.IsVisibleProperty,
            new Binding(nameof(Subtitle), source: this, converter: new StringIsNotNullOrEmptyConverter()));

        headerLayout.Children.Add(titleLabel);
        headerLayout.Children.Add(subtitleLabel);

        // Divider
        var divider = new BoxView
        {
            HeightRequest = 1,
            Color = Application.Current?.Resources["BorderLight"] as Color,
            Margin = new Thickness(0, 8)
        };

        // Content
        var contentView = new ContentView();
        contentView.SetBinding(ContentView.ContentProperty, new Binding(nameof(CardContent), source: this));

        mainLayout.Children.Add(headerLayout);

        mainLayout.Children.Add(divider);
        divider.SetBinding(BoxView.IsVisibleProperty,
            new Binding(nameof(Title), source: this, converter: new StringIsNotNullOrEmptyConverter()));

        mainLayout.Children.Add(contentView);

        border.Content = mainLayout;
        Content = border;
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
