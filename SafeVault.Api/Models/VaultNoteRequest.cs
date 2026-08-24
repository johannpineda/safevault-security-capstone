using System.ComponentModel.DataAnnotations;

namespace SafeVault.Api.Models;

public class VaultNoteRequest
{
    [Required]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(4000)]
    public string Content { get; set; } = string.Empty;
}
