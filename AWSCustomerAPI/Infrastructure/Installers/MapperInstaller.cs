using CustomerAPI.Commands;
using CustomerAPI.Contracts.V1.Requests;
using CustomerAPI.Contracts.V1.Responses;
using CustomerAPI.Models;
using Mapster;
using MapsterMapper;
using System.Reflection;

namespace CustomerAPI.Installers
{
    public class MapperInstaller : IInstaller
    {
        public void InstallServices(IServiceCollection services, IConfiguration configuration)
        {
            var config = new TypeAdapterConfig()
            {
                AllowImplicitDestinationInheritance = true,
                AllowImplicitSourceInheritance = true,
            };


            services.AddSingleton(config);
            services.AddScoped<IMapper, ServiceMapper>();
        }
    }
}
