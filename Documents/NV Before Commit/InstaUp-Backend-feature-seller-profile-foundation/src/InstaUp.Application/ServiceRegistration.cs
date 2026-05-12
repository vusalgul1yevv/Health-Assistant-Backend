
using Microsoft.Extensions.DependencyInjection;

namespace InstaUp.Application
{
    public static class ServiceRegistration
    {
        public static void AddApplicationServices(this IServiceCollection services)
        {
            // Application layer services can be registered here
            // ICurrentSellerService is registered in Infrastructure layer
        }
    }
}
