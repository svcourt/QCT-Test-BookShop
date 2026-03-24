using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Builder;

namespace Bookstore.Web.Areas.Admin
{
    public class AdminAreaRegistration
    {
        public static void RegisterArea(IApplicationBuilder app)
        {
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapAreaControllerRoute("Admin_default", "Admin_default", "{controller=Home}/{action=Index}/{id?}");
            });
        }
    }
}
