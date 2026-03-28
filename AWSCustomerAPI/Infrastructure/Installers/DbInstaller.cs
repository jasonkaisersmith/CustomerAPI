using CustomerAPI.Models;
using CustomerAPI.Models.Repositories;

namespace CustomerAPI.Installers
{
    public class DbInstaller : IInstaller
    {
        public void InstallServices(IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<ICustomerRepository, CustomerRepository>();

            services.AddLogging(loggingBuilder =>
            {
                loggingBuilder.AddConsole();
                loggingBuilder.AddDebug();
            });

            // Seed 5 dummy customers into the in-memory store on startup
            var provider = services.BuildServiceProvider();
            var repo = provider.GetRequiredService<ICustomerRepository>();

            var seedData = new List<Customer>
            {
                new() { Id = "6e805d07-f434-4bb9-8dfc-3c365221c89d", Firstname = "Jason",   Surname = "Smith",    LastUpdate = DateTime.UtcNow },
                new() { Id = "0babd47e-e947-428f-9f61-e10e52e3a04a", Firstname = "Bob",     Surname = "Jones",    LastUpdate = DateTime.UtcNow },
                new() { Id = "8d9ec70b-6a70-47ee-b931-e1e8bf2a5b61", Firstname = "Charlie", Surname = "Brown",    LastUpdate = DateTime.UtcNow },
                new() { Id = "f1549b4e-f481-4778-b9cf-477481a90d7c", Firstname = "Diana",   Surname = "Prince",   LastUpdate = DateTime.UtcNow },
                new() { Id = "0ff103d0-e6a1-40aa-8d29-777eee02a627", Firstname = "Edward",  Surname = "Ellington", LastUpdate = DateTime.UtcNow }
            };

            foreach (var customer in seedData)
                repo.Create(customer).Wait();
        }
    }
}
