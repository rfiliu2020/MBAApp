namespace MBAApp.Models;
// ============================================
// MODELS
// ============================================
// Modelo base con propiedades observables
public partial class BaseModel : ObservableObject
{
    [ObservableProperty]
    private int _id;

    [ObservableProperty]
    private DateTime _createdAt;

    [ObservableProperty]
    private DateTime _updatedAt;
}
