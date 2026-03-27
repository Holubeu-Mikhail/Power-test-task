using System.Text;
using System.Web.Mvc;
using System.Web.Routing;

namespace PowerTestTask
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
        }

        protected void Application_BeginRequest()
        {
            Response.Charset = "utf-8";
            Response.ContentEncoding = new UTF8Encoding(false);
            Response.HeaderEncoding = new UTF8Encoding(false);
        }
    }
}
