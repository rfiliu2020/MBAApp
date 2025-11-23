namespace MBAApp.Models;
public class AuthenticationResult
{
    public bool IsSuccessful { get; set; }
    public string? ErrorMessage { get; set; }
    public string? Token { get; set; }
    public string? UserId { get; set; }
}