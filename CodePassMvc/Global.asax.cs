using System.Data.Entity;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using CodePassMvc.Models;

namespace CodePassMvc
{
    public class MvcApplication : HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            // Uygulama açılınca bekleyen migration'ları uygular ve başlangıç verisini (Seed) ekler.
            // Yeni bir bilgisayarda clone'layıp F5'e basmak veritabanını kurmaya yeter.
            Database.SetInitializer(
                new MigrateDatabaseToLatestVersion<CodePassContext, Migrations.Configuration>());
        }
    }
}
