using System.ComponentModel.DataAnnotations;

namespace App.Dto;

public class AddChildRequest
{
    [Required] public int ChildAccountId { get; set; }
}