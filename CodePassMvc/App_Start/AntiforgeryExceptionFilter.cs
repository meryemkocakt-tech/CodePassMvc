using System.Web.Helpers;
using System.Web.Mvc;
using System.Web.Routing;

namespace CodePassMvc
{
    public class AntiforgeryExceptionFilter : FilterAttribute, IExceptionFilter
    {
        public void OnException(ExceptionContext filterContext)
        {
            if (filterContext.Exception is HttpAntiForgeryException)
            {
                filterContext.ExceptionHandled = true;

                // Kullanıcıyı Auth'a geri gönder, mesaj göstereceğiz
                filterContext.Result = new RedirectToRouteResult(
                    new RouteValueDictionary(new
                    {
                        controller = "Account",
                        action = "Auth",
                        err = "csrf"
                    })
                );
            }
        }
    }
}
