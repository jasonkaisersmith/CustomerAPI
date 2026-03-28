using CustomerAPI.Installers;
using CustomerAPI.PipelineBehaviours;
using Serilog;

namespace CustomerAPI
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            var installers = typeof(Startup).Assembly.ExportedTypes.Where(x =>
                typeof(IInstaller).IsAssignableFrom(x) && !x.IsAbstract && !x.IsInterface)
                .Select(Activator.CreateInstance).Cast<IInstaller>().ToList();

            installers.ForEach(i => i.InstallServices(services, this.Configuration));
        }


        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Customer API v1"));
            }

            app.UseHttpsRedirection();
            app.UseSerilogRequestLogging();
            app.UseRouting();

            app.UseMiddleware<CommonExceptionBehaviour>();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });

            // Log startup info after endpoints are registered
            var logger = app.ApplicationServices.GetRequiredService<ILogger<Startup>>();
            var addresses = app.ServerFeatures
                .Get<Microsoft.AspNetCore.Hosting.Server.Features.IServerAddressesFeature>()
                ?.Addresses ?? new List<string>();

            logger.LogInformation("==============================================");
            logger.LogInformation("  Customer API started");
            logger.LogInformation("==============================================");

            foreach (var address in addresses)
                logger.LogInformation("  Listening on : {address}", address);

            logger.LogInformation("----------------------------------------------");

            var endpointSources = app.ApplicationServices
                .GetRequiredService<IEnumerable<EndpointDataSource>>();

            foreach (var endpoint in endpointSources
                .SelectMany(s => s.Endpoints)
                .OfType<RouteEndpoint>())
            {
                var method = endpoint.Metadata
                    .GetMetadata<HttpMethodMetadata>()
                    ?.HttpMethods.FirstOrDefault() ?? "ANY";

                logger.LogInformation("  {method,-8} {route}",
                    method, endpoint.RoutePattern.RawText);
            }

            logger.LogInformation("==============================================");
        }

        public void oldConfigure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Customer API v1"));
            }

            app.UseHttpsRedirection();
            app.UseSerilogRequestLogging();
            app.UseRouting();

            app.UseMiddleware<CommonExceptionBehaviour>();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
