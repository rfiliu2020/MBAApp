namespace MBAApp.Models;

public class ButtonItem
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Emoji { get; set; } = string.Empty;
    public ICommand? Command { get; set; }
}
