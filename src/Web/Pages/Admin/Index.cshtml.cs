using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NEXStore.ApplicationCore.Constants;
using NEXStore.Web.Extensions;
using NEXStore.Web.Services;
using NEXStore.Web.ViewModels;
using Microsoft.Extensions.Caching.Memory;

namespace NEXStore.Web.Pages.Admin;

[Authorize(Roles = BlazorShared.Authorization.Constants.Roles.ADMINISTRATORS)]
public class IndexModel : PageModel
{
    public IndexModel()
    {

    }
}
