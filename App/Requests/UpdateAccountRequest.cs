namespace App.Requests;

public class UpdateAccountRequest
{
    public string? Owner { get; set; }

    public string? GroupName { get; set; } = null;
}