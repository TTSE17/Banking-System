using Microsoft.AspNetCore.Identity;

namespace App.Data;

public class User : IdentityUser<int>
{
    public string? Fcm { get; set; }
}