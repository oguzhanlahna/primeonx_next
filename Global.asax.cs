using System;
using System.Web;
using System.Web.UI;
using System.Web.Routing;

namespace primeonx_next
{
    public class Global : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            ScriptManager.ScriptResourceMapping.AddDefinition("jquery",
                new ScriptResourceDefinition
                {
                    Path = "~/assets/js/jquery.min.js",
                    DebugPath = "~/assets/js/jquery.min.js",
                    CdnPath = "https://code.jquery.com/jquery-3.6.0.min.js",
                    CdnDebugPath = "https://code.jquery.com/jquery-3.6.0.min.js",
                    CdnSupportsSecureConnection = true,
                    LoadSuccessExpression = "window.jQuery"
                });

            RouteConfig.RegisterRoutes(RouteTable.Routes);
        }
    }
}