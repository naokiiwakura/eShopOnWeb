using System.ComponentModel.DataAnnotations;

namespace NEXStore.Web.ViewModels.Manage;

public class RemoveLoginViewModel
{
    [Required]
    public string LoginProvider { get; set; } = string.Empty;
    [Required]
    public string ProviderKey { get; set; } = string.Empty;
}
