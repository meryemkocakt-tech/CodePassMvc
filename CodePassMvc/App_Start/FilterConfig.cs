using System.Web.Mvc;

namespace CodePassMvc
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());

            // ✅ Anti-forgery exception handler
            filters.Add(new AntiforgeryExceptionFilter());
        }
    }
}
