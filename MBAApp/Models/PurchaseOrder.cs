namespace MBAApp.Models;

// Purchase Order
public partial class PurchaseOrder : BaseModel
{
    [ObservableProperty]
    private string _orderNumber = string.Empty;

    [ObservableProperty]
    private int _providerId;

    [ObservableProperty]
    private Provider? _provider;

    [ObservableProperty]
    private DateTime _orderDate;

    [ObservableProperty]
    private decimal _totalAmount;

    [ObservableProperty]
    private string _status = string.Empty;
}
