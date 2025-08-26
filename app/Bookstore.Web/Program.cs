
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
using System.Data.Entity;
using Newtonsoft.Json;

    namespace Bookstore
    {
        public class Program
        {
            public static void Main(string[] args)
            {
                var builder = WebApplication.CreateBuilder(args);

                // Add configuration sources
                builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
                builder.Configuration.AddEnvironmentVariables();

                // Store configuration in static ConfigurationManager
                ConfigurationManager.Configuration = builder.Configuration;

                // Add connection string from Web.config
                var connectionString = builder.Configuration.GetConnectionString("BookstoreDatabaseConnection") ??
                    "Server=(localdb)\\MSSQLLocalDB;Initial Catalog=BookStoreClassic;MultipleActiveResultSets=true;Integrated Security=SSPI;";

                // Add services to the container (formerly ConfigureServices)
                builder.Services.AddControllersWithViews();

                // Register areas
                builder.Services.AddMvc()
                    .AddMvcOptions(options => {
                        // Add global filters here if needed
                    });

                // Add MVC client validation settings
                builder.Services.AddMvc()
                    .AddViewOptions(options => {
                        options.HtmlHelperOptions.ClientValidationEnabled =
                            bool.TryParse(builder.Configuration["ClientValidationEnabled"], out bool clientValidationEnabled)
                            ? clientValidationEnabled
                            : true;
                    });

                // Add EntityFramework 6 support
                // Note: EF6 connection string is configured in DbContext directly or through app settings

                // Configure logging
                builder.Logging.ClearProviders();
                builder.Logging.AddConsole();
                builder.Logging.AddDebug();

                // Add service configurations based on environment
                var environment = builder.Configuration["Environment"] ?? "Development";
                var authService = builder.Configuration["Services/Authentication"] ?? "local";
                var databaseService = builder.Configuration["Services/Database"] ?? "local";
                var fileService = builder.Configuration["Services/FileService"] ?? "local";
                var imageValidationService = builder.Configuration["Services/ImageValidationService"] ?? "local";
                var loggingService = builder.Configuration["Services/LoggingService"] ?? "local";

                var app = builder.Build();

                // Configure the HTTP request pipeline (formerly Configure method)
                if (app.Environment.IsDevelopment() ||
                    string.Equals(builder.Configuration["Environment"], "Development", StringComparison.OrdinalIgnoreCase))
                {
                    app.UseDeveloperExceptionPage();
                }
                else
                {
                    app.UseExceptionHandler("/Home/Error");
                    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                    app.UseHsts();
                }

                // Configure error handling
                app.UseExceptionHandler(errorApp => {
                    errorApp.Run(async context => {
                        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
                        var exceptionHandlerPathFeature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerPathFeature>();
                        var exception = exceptionHandlerPathFeature?.Error;

                        logger.LogError(exception, "An unhandled exception occurred.");

                        context.Response.StatusCode = 500;
                        context.Response.ContentType = "text/html";
                        await context.Response.WriteAsync("<h1>Error</h1><p>An error occurred while processing your request.</p>");
                    });
                });

                app.UseHttpsRedirection();
                app.UseStaticFiles();

                app.UseRouting();

                app.UseAuthorization();

                // Register routes (equivalent to RouteConfig.RegisterRoutes)
                app.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");

                // Area registration
                app.MapControllerRoute(
                    name: "areas",
                    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

                app.Run();
            }
        }

        public class ConfigurationManager
        {
            public static IConfiguration Configuration { get; set; }
        }
    }