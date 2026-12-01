using System.ComponentModel.DataAnnotations;

namespace DTOs;

public class UpdatePersonRequest
{
    [Required]
    [MaxLength(40)]
    public string Name {get; set;} = string.Empty;

    [MaxLength(1000)]
    public string Notes {get; set;} = string.Empty;
}