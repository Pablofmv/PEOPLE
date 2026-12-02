using System.ComponentModel.DataAnnotations;

namespace DTOs;

public class LoginRequest
{
    [Required]
    [EmailAddress]
    [MaxLength(35)]
    public string Email {get; set;} = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Password {get; set;} = string.Empty;
}