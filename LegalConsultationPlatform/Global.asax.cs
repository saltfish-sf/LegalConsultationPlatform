using System.Data.Entity;
using System.Web.Mvc;
using System.Web.Routing;
using LegalConsultationPlatform.DAL;

namespace LegalConsultationPlatform
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            // 初始化数据库
            Database.SetInitializer(new DbInitializer());
        }
    }
}