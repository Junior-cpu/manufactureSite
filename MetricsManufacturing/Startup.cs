using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(MetricsManufacturing.Startup))]
namespace MetricsManufacturing
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
