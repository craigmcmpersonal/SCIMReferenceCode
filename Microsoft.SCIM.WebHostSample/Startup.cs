//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM.WebHostSample
{
    using System;
    using System.Diagnostics; // For Stopwatch
    using System.Text;
    using System.Threading.Tasks;
    using Microsoft.SCIM; // For IMonitor and notification factories
    using Microsoft.AspNetCore.Authentication;
    using Microsoft.AspNetCore.Authentication.JwtBearer;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Routing;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Microsoft.IdentityModel.Tokens;
    using Microsoft.SCIM.WebHostSample.Provider;
    using Microsoft.SCIM.WebHostSample.Middleware; // Added for UseLoggingContext extension
    using Newtonsoft.Json;

    public class Startup
    {
        private readonly IWebHostEnvironment environment;
        private readonly IConfiguration configuration;

        public IMonitor MonitoringBehavior { get; set; }
        public IProvider ProviderBehavior { get; set; }

        public Startup(IWebHostEnvironment env, IConfiguration configuration)
        {
            this.environment = env;
            this.configuration = configuration;

            this.MonitoringBehavior = new ConsoleMonitor();
            this.ProviderBehavior = new InMemoryProvider();
        }

        // This method gets called by the runtime. Use this method to add services to the container.
        // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=398940
        public void ConfigureServices(IServiceCollection services)
        {
            // -----------------------------------------------------------------
            // Detailed logging injected at entry/exit of ConfigureServices
            // -----------------------------------------------------------------
            string correlationId = Guid.NewGuid().ToString();
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;

            // Log entry
            this.MonitoringBehavior.Inform(
                InformationNotificationFactory.Instance.FormatNotification(
                    "Startup.ConfigureServices started – preparing dependency injection container",
                    correlationId,
                    null));

            try
            {
                void ConfigureMvcNewtonsoftJsonOptions(MvcNewtonsoftJsonOptions options) => options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;

                void ConfigureAuthenticationOptions(AuthenticationOptions options)
                {
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                }

                void ConfigureJwtBearerOptons(JwtBearerOptions options)
                {
                    if (this.environment.IsDevelopment())
                    {
                        options.TokenValidationParameters =
                           new TokenValidationParameters
                           {
                               ValidateIssuer = false,
                               ValidateAudience = false,
                               ValidateLifetime = false,
                               ValidateIssuerSigningKey = false,
                               ValidIssuer = this.configuration["Token:TokenIssuer"],
                               ValidAudience = this.configuration["Token:TokenAudience"],
                               IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(this.configuration["Token:IssuerSigningKey"]))
                           };
                    }
                    else
                    {
                        options.Authority = this.configuration["Token:TokenIssuer"];
                        options.Audience = this.configuration["Token:TokenAudience"];
                        options.Events = new JwtBearerEvents
                        {
                            OnTokenValidated = context =>
                            {
                                return Task.CompletedTask;
                            },
                            OnAuthenticationFailed = AuthenticationFailed
                        };
                    }

                }

                services.AddAuthentication(ConfigureAuthenticationOptions).AddJwtBearer(ConfigureJwtBearerOptons);
                services.AddControllers().AddNewtonsoftJson(ConfigureMvcNewtonsoftJsonOptions);

                services.AddSingleton(typeof(IProvider), this.ProviderBehavior);
                services.AddSingleton(typeof(IMonitor), this.MonitoringBehavior);

                // Allows other services (including our LoggingContextMiddleware) to access HttpContext
                services.AddHttpContextAccessor();
            }
            catch (Exception ex)
            {
                caughtException = ex;
                // Log exception
                this.MonitoringBehavior.Report(
                    ExceptionNotificationFactory.Instance.CreateNotification(
                        ex,
                        correlationId,
                        null));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                // Log completion
                this.MonitoringBehavior.Inform(
                    InformationNotificationFactory.Instance.FormatNotification(
                        "Startup.ConfigureServices finished – duration {0} ms, exception: {1}",
                        correlationId,
                        null,
                        stopwatch.Elapsed.TotalMilliseconds,
                        caughtException != null ? caughtException.Message : "none"));
            }
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app)
        {
            // -----------------------------------------------------------------
            // Detailed logging injected at entry/exit of Configure
            // -----------------------------------------------------------------
            string correlationId = Guid.NewGuid().ToString();
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;

            // Log entry
            this.MonitoringBehavior.Inform(
                InformationNotificationFactory.Instance.FormatNotification(
                    "Startup.Configure started – configuring HTTP request pipeline",
                    correlationId,
                    null));

            try
            {
                if (this.environment.IsDevelopment())
                {
                    app.UseDeveloperExceptionPage();
                }

                app.UseHsts();
                app.UseRouting();

                // Register the LoggingContext middleware immediately after routing and before authentication
                app.UseLoggingContext();

                app.UseHttpsRedirection();
                app.UseAuthentication();
                app.UseAuthorization();

                app.UseEndpoints(
                    (IEndpointRouteBuilder endpoints) =>
                    {
                        endpoints.MapDefaultControllerRoute();
                    });
            }
            catch (Exception ex)
            {
                caughtException = ex;
                // Log exception
                this.MonitoringBehavior.Report(
                    ExceptionNotificationFactory.Instance.CreateNotification(
                        ex,
                        correlationId,
                        null));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                // Log completion
                this.MonitoringBehavior.Inform(
                    InformationNotificationFactory.Instance.FormatNotification(
                        "Startup.Configure finished – duration {0} ms, exception: {1}",
                        correlationId,
                        null,
                        stopwatch.Elapsed.TotalMilliseconds,
                        caughtException != null ? caughtException.Message : "none"));
            }
        }

        private Task AuthenticationFailed(AuthenticationFailedContext arg)
        {
            // For debugging purposes only!
            string authenticationExceptionMessage = $"{{AuthenticationFailed: '{arg.Exception.Message}'}}";

            arg.Response.ContentLength = authenticationExceptionMessage.Length;
            arg.Response.Body.WriteAsync(
                Encoding.UTF8.GetBytes(authenticationExceptionMessage),
                0,
                authenticationExceptionMessage.Length);

            return Task.FromException(arg.Exception);
        }
    }
}