using Microsoft.Owin;
using Owin;

[assembly: OwinStartup(typeof(PRMS.Startup))]

namespace PRMS
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            // Example: Configure JWT or other OWIN middleware here
            // You can add your authentication configuration here later.
        }
    }
}
