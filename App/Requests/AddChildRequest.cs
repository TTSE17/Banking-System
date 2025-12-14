using System.ComponentModel.DataAnnotations;

namespace App.Requests;

public class AddChildRequest
{
    [Required] public int ChildAccountId { get; set; }
}