namespace MBAApp.Models;

// Provider
public partial class Provider : BaseModel
{
    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string _code = string.Empty;

    [ObservableProperty]
    private bool _isCheap;

    [ObservableProperty]
    private bool _isActive;
}
