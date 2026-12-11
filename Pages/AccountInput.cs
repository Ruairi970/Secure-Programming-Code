using System.ComponentModel.DataAnnotations;

namespace SercLoans.Pages;

public class AccountInput
{
    [Required, StringLength(40, MinimumLength = 3)]
    [RegularExpression("[a-zA-Z0-9._-]+", ErrorMessage = "Use letters, numbers, dots, underscores or hyphens.")]
    public string Username { get; set; } = "";

    [Required, StringLength(128), DataType(DataType.Password)]
    public string Password { get; set; } = "";
}
