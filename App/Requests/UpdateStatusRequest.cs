using System.ComponentModel.DataAnnotations;
using App.Accounts;

namespace App.Requests;

public class UpdateStatusRequest
{
    [Required] public AccountStatus Status { get; set; }
}