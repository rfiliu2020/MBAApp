namespace MBAApp.ViewModels.Processes.Receipt;

public partial class BlindReceiveViewModel : BaseViewModel
{
    private readonly IProviderService _providerService;
    private readonly IPurchaseOrderService _purchaseOrderService;
    private readonly IProductService _productService;

    [ObservableProperty]
    private ObservableCollection<Provider> _providers = new();

    [ObservableProperty]
    private Provider? _selectedProvider;

    [ObservableProperty]
    private ObservableCollection<PurchaseOrder> _purchaseOrders = new();

    [ObservableProperty]
    private PurchaseOrder? _selectedPurchaseOrder;

    [ObservableProperty]
    private string _scannedCode = string.Empty;

    [ObservableProperty]
    private ObservableCollection<ProductType> _productTypes = new();

    [ObservableProperty]
    private ProductType? _selectedProductType;

    [ObservableProperty]
    private bool _isCheapProvider;

    [ObservableProperty]
    private bool _isStandardPackSelected;

    public BlindReceiveViewModel(
        INavigationService navigationService,
        IProviderService providerService,
        IPurchaseOrderService purchaseOrderService,
        IProductService productService) : base(navigationService)
    {
        _providerService = providerService;
        _purchaseOrderService = purchaseOrderService;
        _productService = productService;

        Title = "Blind Receive";
    }

    public override async Task OnAppearingAsync()
    {
        await base.OnAppearingAsync();
        await LoadDataAsync();
    }

    [RelayCommand]
    private async Task LoadDataAsync()
    {
        await ExecuteAsync(async () =>
        {
            var providers = await _providerService.GetAllAsync();
            Providers = new ObservableCollection<Provider>(providers);

            var productTypes = await _productService.GetProductTypesAsync();
            ProductTypes = new ObservableCollection<ProductType>(productTypes);
        });
    }

    [RelayCommand]
    private async Task AddCreetsAsync()
    {
        await ShowAlertAsync("Creets", "Funcionalidad de Creets");
    }

    partial void OnSelectedProviderChanged(Provider? value)
    {
        if (value != null)
        {
            IsCheapProvider = value.IsCheap;
            _ = LoadPurchaseOrdersAsync();
        }
    }

    private async Task LoadPurchaseOrdersAsync()
    {
        if (SelectedProvider == null)
            return;

        await ExecuteAsync(async () =>
        {
            var orders = await _purchaseOrderService.GetByProviderAsync(SelectedProvider.Id);
            PurchaseOrders = new ObservableCollection<PurchaseOrder>(orders);
        }, showLoading: false);
    }

    [RelayCommand]
    private void SelectProduct(ProductType productType)
    {
        // Deseleccionar todos
        foreach (var type in ProductTypes)
        {
            type.IsSelected = false;
        }

        // Seleccionar el actual
        productType.IsSelected = true;
        SelectedProductType = productType;
    }

    [RelayCommand]
    private void SelectNoPack()
    {
        IsStandardPackSelected = false;
    }

    [RelayCommand]
    private void SelectStandardPack()
    {
        IsStandardPackSelected = true;
    }

    [RelayCommand]
    private async Task SaveProcessAsync()
    {
        if (!ValidateForm())
            return;

        var confirmed = await ConfirmAsync(
            "Confirmar",
            "¿Desea guardar este proceso de recepción?");

        if (!confirmed)
            return;

        await ExecuteAsync(async () =>
        {
            var receiveData = new BlindReceiveData
            {
                ProviderId = SelectedProvider!.Id,
                PurchaseOrderId = SelectedPurchaseOrder!.Id,
                ScannedCode = ScannedCode,
                ProductTypeId = SelectedProductType!.Id,
                IsStandardPack = IsStandardPackSelected
            };

            // Aquí llamarías a tu servicio para guardar
            // await _receiveService.SaveAsync(receiveData);

            await ShowAlertAsync("Éxito", "Proceso guardado correctamente");

            // Limpiar el formulario
            ClearForm();
        });
    }

    private bool ValidateForm()
    {
        if (SelectedProvider == null)
        {
            _ = ShowAlertAsync("Validación", "Debe seleccionar un proveedor");
            return false;
        }

        if (SelectedPurchaseOrder == null)
        {
            _ = ShowAlertAsync("Validación", "Debe seleccionar una orden de compra");
            return false;
        }

        if (string.IsNullOrWhiteSpace(ScannedCode))
        {
            _ = ShowAlertAsync("Validación", "Debe escanear un código");
            return false;
        }

        if (SelectedProductType == null)
        {
            _ = ShowAlertAsync("Validación", "Debe seleccionar un tipo de producto");
            return false;
        }

        return true;
    }

    private void ClearForm()
    {
        SelectedProvider = null;
        SelectedPurchaseOrder = null;
        ScannedCode = string.Empty;
        SelectedProductType = null;
        IsStandardPackSelected = false;

        foreach (var type in ProductTypes)
        {
            type.IsSelected = false;
        }
    }

    [RelayCommand]
    private async Task BlindReceiveAsync()
    {
        await NavigationService.NavigateToAsync("blindReceive");
    }

    [RelayCommand]
    private async Task RejectionsAsync()
    {
        await NavigationService.NavigateToAsync("rejections");
    }

    [RelayCommand]
    private async Task LocationAsync()
    {
        await NavigationService.NavigateToAsync("location");
    }

    [RelayCommand]
    private async Task RelocationAsync()
    {
        await NavigationService.NavigateToAsync("relocation");
    }
}