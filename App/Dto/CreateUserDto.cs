using System.ComponentModel.DataAnnotations;

namespace App.Dto;

public class CreateUserDto
{
    [Required] [EmailAddress] public string Email { get; set; } = null!;
    [Required] [Phone] public string PhoneNumber { get; set; } = null!;
    public string Password { get; set; } = null!;
    
    [Required] public string UserName { get; set; } = null!;
}