using System.ComponentModel.DataAnnotations;

namespace DTOs;

public class RegisterRequest
{

    [Required]
    [EmailAddress]
    [MaxLength(35)]
    public string Email {get; set;} = string.Empty;

    [Required]
    [MinLength(8)]
    [MaxLength(20)]
    public string Password { get; set;} = string.Empty;

}