using System.ComponentModel.DataAnnotations;

namespace NeonoraResort.Models;

public class ContactViewModel
{
    [Required(ErrorMessage = "Please enter your full name.")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your email address.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter a subject.")]
    [StringLength(200)]
    public string Subject { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your message.")]
    [StringLength(2000)]
    public string Message { get; set; } = string.Empty;
}
