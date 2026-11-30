
using System;
using System.Globalization;
using System.Threading;
using System.Web;
using System.Web.Optimization;
using System.Web.Routing;

namespace SmartAgri1
{
    public class Global : HttpApplication
    {
        void Application_Start(object sender, EventArgs e)
        {
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }

        protected void Application_AcquireRequestState(
            object sender, EventArgs e)
        {
            if (Context.Session == null)
                return;

            string language =
                Context.Session["Language"] as string ?? "en";

            string cultureName;

            switch (language)
            {
                case "si":
                    cultureName = "si-LK";
                    break;

                case "ta":
                    cultureName = "ta-LK";
                    break;

                case "en":
                default:
                    cultureName = "en-US";
                    break;
            }

            try
            {
                CultureInfo culture =
                    CultureInfo.GetCultureInfo(cultureName);

                Thread.CurrentThread.CurrentCulture = culture;
                Thread.CurrentThread.CurrentUICulture = culture;
            }
            catch (CultureNotFoundException)
            {
                CultureInfo culture =
                    CultureInfo.GetCultureInfo("en-US");

                Thread.CurrentThread.CurrentCulture = culture;
                Thread.CurrentThread.CurrentUICulture = culture;
            }
        }
    }
}
