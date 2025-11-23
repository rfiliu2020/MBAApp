namespace MBAApp.Models;

public class MenuItemModel
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Route { get; set; } = string.Empty;
    public string Emoji { get; set; } = string.Empty;
    public bool IsVisible { get; set; } = true;
}

