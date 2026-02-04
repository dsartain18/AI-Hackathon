using Azure.Core.Extensions;
using Azure.Storage.Blobs;
using Azure.Storage.Queues;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Azure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Identity.Web;
using Microsoft.Identity.Web.UI;
using Microsoft.OpenApi.Models;
using Autofac;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Cors.Infrastructure;
using AutoMapper;

namespace AI.RulesEngine.DependencyResolution
{
    public class Startup
    {
        private ILogger _logger;

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            try
            {
                services.AddApplicationInsightsTelemetry();

                var serviceProvider = services.BuildServiceProvider();
                _logger = serviceProvider.GetService<ILogger<Startup>>();

                _logger.LogInformation("Entered API Startup");

                // Add CORS
                services.AddCors(options =>
                {
                    options.AddPolicy(name: "CorsPolicy", SetCorsPolicy);
                });

                // Add memory cache for caching blob storage results
                services.AddMemoryCache();

                services.AddControllers();
                services.AddEndpointsApiExplorer();

                // Configure Swagger
                services.AddSwaggerGen(c =>
                {
                    c.SwaggerDoc("v1", new OpenApiInfo { Title = "AI.RulesEngine API", Version = "v1" });
                });

                services.Configure<FormOptions>(options =>
                {
                    options.ValueLengthLimit = int.MaxValue;
                    options.MultipartBodyLengthLimit = int.MaxValue;
                    options.MemoryBufferThreshold = int.MaxValue;
                });

                // Uncomment for database configuration
                // services.AddDbContext<ApplicationDbContext>(options =>
                //     options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection")));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "API Startup failed");
                throw;
            }
        }

        private void SetCorsPolicy(CorsPolicyBuilder builder)
        {
            string[]? deployedWebUrls = Configuration.GetValue<string>("CorsAllowedUrls:DeployedWebURLs")?.ToString()?.Split(',');

            string localURL = Configuration.GetValue<string>("CorsAllowedUrls:LocalWebURL") ?? "https://localhost:3000";

            if (deployedWebUrls != null && deployedWebUrls.Length > 0 && !String.IsNullOrWhiteSpace(deployedWebUrls[0]))
            {                
                Array.ForEach(deployedWebUrls, url => _logger.LogInformation($"CorsAllowedUrls.DeployedWebURL: {url}"));
                // Deployed Environment URL set in release variable
                builder.WithOrigins(deployedWebUrls);
            }
            else
            {
                // Localhost URL
                builder.WithOrigins(localURL);
            }
            builder.AllowAnyHeader()
                .WithMethods("GET", "PUT", "POST", "DELETE", "PATCH", "OPTIONS", "FETCH")
                .AllowCredentials()
                .SetPreflightMaxAge(TimeSpan.FromMilliseconds(3600));

        }

        // ConfigureContainer is where you can register things directly
        // with Autofac. This runs after ConfigureServices so the things
        // here will override registrations made in ConfigureServices.
        public void ConfigureContainer(ContainerBuilder builder)
        {
            builder.RegisterModule(new DependencyRegistrar(Configuration));

            // Register AutoMapper
            builder.Register(context =>
            {
                var config = new MapperConfiguration(cfg =>
                {
                    cfg.AddProfile<Automapper.AutoMapperProfile>();
                });
                return config.CreateMapper();
            }).As<IMapper>().SingleInstance();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            // Redirect root to swagger for better discoverability
            app.Use(async (context, next) =>
            {
                if (context.Request.Path == "/")
                {
                    context.Response.Redirect("/swagger");
                    return;
                }
                await next();
            });

            app.UseSwagger();
            app.UseSwaggerUI(c => 
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "AI.RulesEngine API v1");
                c.RoutePrefix = "swagger";
            });

            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseCors("CorsPolicy");
            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }

    internal static class StartupExtensions
    {
        public static IAzureClientBuilder<BlobServiceClient, BlobClientOptions> AddBlobServiceClient(
            this AzureClientFactoryBuilder builder, string serviceUriOrConnectionString, bool preferMsi)
        {
            if (preferMsi && Uri.TryCreate(serviceUriOrConnectionString, UriKind.Absolute, out Uri serviceUri))
            {
                return builder.AddBlobServiceClient(serviceUri);
            }
            else
            {
                return builder.AddBlobServiceClient(serviceUriOrConnectionString);
            }
        }

        public static IAzureClientBuilder<QueueServiceClient, QueueClientOptions> AddQueueServiceClient(
            this AzureClientFactoryBuilder builder, string serviceUriOrConnectionString, bool preferMsi)
        {
            if (preferMsi && Uri.TryCreate(serviceUriOrConnectionString, UriKind.Absolute, out Uri serviceUri))
            {
                return builder.AddQueueServiceClient(serviceUri);
            }
            else
            {
                return builder.AddQueueServiceClient(serviceUriOrConnectionString);
            }
        }
    }
}
