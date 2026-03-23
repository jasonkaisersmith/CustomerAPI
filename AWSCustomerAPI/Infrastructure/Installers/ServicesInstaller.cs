namespace AWSCustomerAPI.Installers
{
    public class ServicesInstaller : IInstaller
    {
        public void InstallServices(IServiceCollection services, IConfiguration configuration)
        {
            // No additional services required for in-memory store.
        }
    }
}
