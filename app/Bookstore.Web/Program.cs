
    using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Http;
using System.Data.Entity.SqlServer;
using System.Data.Entity;

namespace Bookstore.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add connection string from Web.config
            builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
            builder.Configuration.AddEnvironmentVariables();

            // Store configuration in static ConfigurationManager
            ConfigurationManager.Configuration = builder.Configuration;

            // Add services to the container (formerly ConfigureServices)
            builder.Services.AddControllersWithViews();

            // Register areas
            builder.Services.AddMvc()
                .AddMvcOptions(options => {
                    // Register global filters if needed
                });

            // Configure client-side validation
            builder.Services.AddControllersWithViews()
                .AddViewOptions(options => {
                    options.HtmlHelperOptions.ClientValidationEnabled = true;
                });

            // Configure EntityFramework
            // Using EF6, not EF Core as per requirements
            var connectionString = builder.Configuration.GetConnectionString("BookstoreDatabaseConnection");
            if (connectionString != null)
            {
                // EntityFramework 6 configuration will be done in application startup
                // EF6 doesn't use the dependency injection container in the same way as EF Core
            }

            // Add application settings
            builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));

            // Configure logging
            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();
            builder.Logging.AddDebug();

            // Add NLog if needed
            // builder.Logging.AddNLog();

            var app = builder.Build();

            // Configure the HTTP request pipeline (formerly Configure method)
            if (app.Environment.IsDevelopment() ||
                app.Configuration["AppSettings:Environment"] == "Development")
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            // Configure routes (RouteConfig equivalent)
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            // Configure areas if needed
            app.MapControllerRoute(
                name: "areas",
                pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

            // Global error handling
            app.UseExceptionHandler(errorApp => {
                errorApp.Run(async context => {
                    var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
                    var exceptionHandlerPathFeature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerPathFeature>();
                    var exception = exceptionHandlerPathFeature?.Error;

                    logger.LogError(exception, "An unhandled exception occurred.");

                    context.Response.StatusCode = 500;
                    context.Response.ContentType = "text/html";
                    await context.Response.WriteAsync("<h1>Error processing your request.</h1>");
                });
            });

            app.Run();
        }
    }

    public class ConfigurationManager
    {
        public static IConfiguration Configuration { get; set; }
    }

    public class AppSettings
    {
        public string Environment { get; set; }
        public string ServicesAuthentication { get; set; }
        public string ServicesDatabase { get; set; }
        public string ServicesFileService { get; set; }
        public string ServicesImageValidationService { get; set; }
        public string ServicesLoggingService { get; set; }
        public AuthenticationSettings Authentication { get; set; }
        public FilesSettings Files { get; set; }
    }

    public class AuthenticationSettings
    {
        public CognitoSettings Cognito { get; set; }
    }

    public class CognitoSettings
    {
        public string LocalClientId { get; set; }
        public string AppRunnerClientId { get; set; }
        public string MetadataAddress { get; set; }
        public string CognitoDomain { get; set; }
    }

    public class FilesSettings
    {
        public string BucketName { get; set; }
        public string CloudFrontDomain { get; set; }
    }
}