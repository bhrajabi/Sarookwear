using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(Sarookwear.Startup))]
namespace Sarookwear
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
