namespace MBAApp.Models;

// Blind Receive Data
public class BlindReceiveData
{
    public int ProviderId { get; set; }
    public int PurchaseOrderId { get; set; }
    public string ScannedCode { get; set; } = string.Empty;
    public int ProductTypeId { get; set; }
    public bool IsStandardPack { get; set; }
    public DateTime ReceivedDate { get; set; } = DateTime.Now;
}
