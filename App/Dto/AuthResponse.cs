using App.Data;

namespace App.Dto;

public class AuthResponse
{
    public int UserId { get; set; }

    public User User { get; set; } = null!;

    public string Token { get; set; } = null!;
}