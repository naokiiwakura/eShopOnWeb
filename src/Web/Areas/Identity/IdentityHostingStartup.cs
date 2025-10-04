using Microsoft.AspNetCore.Hosting;

[assembly: HostingStartup(typeof(NEXStore.Web.Areas.Identity.IdentityHostingStartup))]
namespace NEXStore.Web.Areas.Identity;

public class IdentityHostingStartup : IHostingStartup
{
    public void Configure(IWebHostBuilder builder)
    {
        builder.ConfigureServices((context, services) =>
        {
        });
    }
}
