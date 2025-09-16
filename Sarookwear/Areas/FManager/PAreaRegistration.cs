using System.Web.Mvc;

public class FManagerAreaRegistration : AreaRegistration
{
    public override string AreaName
    {
        get
        {
            return "FManager";
        }
    }

    public override void RegisterArea(AreaRegistrationContext context)
    {
        context.MapRoute(
           "FManager",
           "FManager",
           new { controller = "FileManager", action = "Index" }
       );
        context.MapRoute(
            "FManager_default",
            "FManager/{controller}/{action}/{id}",
            new { action = "Index", id = UrlParameter.Optional }
        );
       
    }
}