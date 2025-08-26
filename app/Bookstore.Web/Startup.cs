using Microsoft.AspNetCore.Owin;
using Microsoft.Owin;
using Owin;
using System;
using NLog;
using NLog.Config;
using NLog.Targets;
using Autofac;
using Microsoft.Owin.Security.OpenIdConnect;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using System.IO;

[assembly: OwinStartup(typeof(Bookstore.Web.Startup))]

namespace Bookstore.Web
{
    public static class LoggingSetup
    {
        public static void ConfigureLogging()
        {
            try
            {
                var config = new LoggingConfiguration();

                // Configure targets for logs
                var logConsole = new ConsoleTarget("logconsole");

                // File target for all logs
                var logFile = new FileTarget("logfile")
                {
                    FileName = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs", "bookstore-${shortdate}.log"),
                    Layout = "${longdate}|${level:uppercase=true}|${logger}|${message}|${exception:format=tostring}"
                };

                // Rules for mapping loggers to targets
                config.AddRule(LogLevel.Info, LogLevel.Fatal, logConsole);
                config.AddRule(LogLevel.Debug, LogLevel.Fatal, logFile);

                // Apply config
                LogManager.Configuration = config;

                LogManager.GetCurrentClassLogger().Info("Logging initialized");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error initializing logging: {ex}");
            }
        }
    }

    public static class ConfigurationSetup
    {
        public static void ConfigureConfiguration()
        {
            try
            {
                // Initialize and configure application settings
                // Using environment variables or other configuration sources
                Console.WriteLine("Configuration initialized");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error initializing configuration: {ex}");
            }
        }
    }

    public static class DependencyInjectionSetup
    {
        public static void ConfigureDependencyInjection(IAppBuilder app)
        {
            try
            {
                // Create and configure the Autofac container
                var builder = new ContainerBuilder();

                // Register your dependencies here
                // Example: builder.RegisterType<BookService>().As<IBookService>();

                // Build the container
                var container = builder.Build();

                // Register the container with OWIN
                app.UseAutofacMiddleware(container);

                Console.WriteLine("Dependency injection configured");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error configuring dependency injection: {ex}");
            }
        }
    }

    public static class AuthenticationConfig
    {
        public static void ConfigureAuthentication(IAppBuilder app)
        {
            try
            {
                // Configure OpenID Connect authentication
                app.UseOpenIdConnectAuthentication(new OpenIdConnectAuthenticationOptions
                {
                    ClientId = "bookstore-client",
                    Authority = "https://your-identity-provider/",
                    ResponseType = OpenIdConnectResponseType.CodeIdToken,
                    Scope = "openid profile email",
                    RedirectUri = "https://your-app-url/signin-oidc",
                    PostLogoutRedirectUri = "https://your-app-url/signout-callback-oidc",

                    // Handle events
                    Notifications = new OpenIdConnectAuthenticationNotifications
                    {
                        AuthenticationFailed = context =>
                        {
                            context.HandleResponse();
                            context.Response.Redirect("/Error?message=" + context.Exception.Message);
                            return System.Threading.Tasks.Task.CompletedTask;
                        }
                    }
                });

                Console.WriteLine("Authentication configured");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error configuring authentication: {ex}");
            }
        }
    }

    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            LoggingSetup.ConfigureLogging();

            ConfigurationSetup.ConfigureConfiguration();

            DependencyInjectionSetup.ConfigureDependencyInjection(app);

            AuthenticationConfig.ConfigureAuthentication(app);
        }
    }
}