using System;
using System.Web.Mvc;
using System.Web.Routing;

namespace CodePassMvc.Filters
{
    /// <summary>
    /// Admin sayfalarını sadece "Admin" rolündeki kullanıcılara açar.
    /// Giriş yapmamış kullanıcı giriş sayfasına, admin olmayan kullanıcı ana sayfaya yönlendirilir.
    /// </summary>
    public class AdminOnlyAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var session = filterContext.HttpContext.Session;
            var user = session?["User"];
            var role = session?["Role"] as string;

            if (user == null)
            {
                filterContext.Result = new RedirectToRouteResult(
                    new RouteValueDictionary(new { controller = "Account", action = "Auth" }));
                return;
            }

            if (!string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                filterContext.Result = new RedirectToRouteResult(
                    new RouteValueDictionary(new { controller = "Home", action = "Index" }));
                return;
            }

            base.OnActionExecuting(filterContext);
        }
    }
}
