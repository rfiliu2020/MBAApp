namespace MBAApp.Controls;

public partial class HorizontalButtonGroup : ContentView
{
    public static readonly BindableProperty ItemsProperty =
            BindableProperty.Create(nameof(Items), typeof(ObservableCollection<ButtonItem>), typeof(HorizontalButtonGroup), new ObservableCollection<ButtonItem>(), propertyChanged: OnItemsChanged);

    public ObservableCollection<ButtonItem> Items
    {
        get => (ObservableCollection<ButtonItem>)GetValue(ItemsProperty);
        set => SetValue(ItemsProperty, value);
    }

    public HorizontalButtonGroup()
	{
		InitializeComponent();
	}

    static void OnItemsChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var control = (HorizontalButtonGroup)bindable;
        control.RenderButtons();
    }

    void RenderButtons()
    {
        ButtonsPanel.Children.Clear();
        foreach (var item in Items)
        {
            var btn = new Button
            {
                Text = $"{item.Emoji} {item.Title}",
                CornerRadius = 10,
                HeightRequest = 40,
                FontFamily = (string)Application.Current!.Resources["FontFamilyMedium"],
                BackgroundColor = (Color)Application.Current.Resources["Background"],
                TextColor = (Color)Application.Current.Resources["TextPrimary"],
                BorderColor = (Color)Application.Current.Resources["Divider"],
                BorderWidth = 1,
                Padding = new Thickness(12, 6)
            };
            if (item.Command != null) btn.Command = item.Command;
            ButtonsPanel.Children.Add(btn);
        }
    }
}

