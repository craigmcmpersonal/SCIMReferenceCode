//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM.WebHostSample
{
    using System.Diagnostics;
    using System.Text;
    using System.Threading.Tasks;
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
    using Newtonsoft.Json;

    public class Startup
    {
        private readonly IWebHostEnvironment environment;
        private readonly IConfiguration configuration;

        public IMonitor MonitoringBehavior { get; set; }
        public IProvider ProviderBehavior { get; set; }

        public Startup(IWebHostEnvironment env, IConfiguration configuration)
        {
            // Using a local monitor instance in case the instance property has not yet been initialized
            var __monitor = new ConsoleMonitor();
            var __stopwatch = Stopwatch.StartNew();
            __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification("Begin execution of Startup constructor."));
            Exception __exception = null;
            try
            {
                this.environment = env;
                this.configuration = configuration;

                this.MonitoringBehavior = new ConsoleMonitor();
                this.ProviderBehavior = new InMemoryProvider();
            }
            catch (System.Exception ex)
            {
                __exception = ex;
                __monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                __stopwatch.Stop();
                string __message = $"Finished execution of Startup constructor in {__stopwatch.Elapsed.TotalMilliseconds} ms. ExceptionOccurred={(__exception != null)}";
                if (__exception != null)
                {
                    __message += $", Exception: {__exception.Message}";
                }
                __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification(__message));
            }
        }

        // This method gets called by the runtime. Use this method to add services to the container.
        // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=398940
        public void ConfigureServices(IServiceCollection services)
        {
            var __stopwatch = Stopwatch.StartNew();
            System.Exception __exception = null;
            this.MonitoringBehavior.Inform(InformationNotificationFactory.Instance.CreateNotification($"Begin execution of {nameof(ConfigureServices)} with parameter services."));
            try
            {
                // Local functions
                void ConfigureMvcNewtonsoftJsonOptions(MvcNewtonsoftJsonOptions options) => options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;

                void ConfigureAuthenticationOptions(AuthenticationOptions options)
                {
                    var __sw = Stopwatch.StartNew();
                    System.Exception __ex = null;
                    this.MonitoringBehavior.Inform(InformationNotificationFactory.Instance.CreateNotification("Begin ConfigureAuthenticationOptions."));
                    try
                    {
                        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                    }
                    catch (System.Exception ex)
                    {
                        __ex = ex;
                        this.MonitoringBehavior.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                        throw;
                    }
                    finally
                    {
                        __sw.Stop();
                        string __msg = $"Finished ConfigureAuthenticationOptions in {__sw.Elapsed.TotalMilliseconds} ms. ExceptionOccurred={(__ex != null)}";
                        if (__ex != null)
                        {
                            __msg += $", Exception: {__ex.Message}";
                        }
                        this.MonitoringBehavior.Inform(InformationNotificationFactory.Instance.CreateNotification(__msg));
                    }
                }

                void ConfigureJwtBearerOptons(JwtBearerOptions options)
                {
                    var __sw = Stopwatch.StartNew();
                    System.Exception __ex = null;
                    this.MonitoringBehavior.Inform(InformationNotificationFactory.Instance.CreateNotification("Begin ConfigureJwtBearerOptons."));
                    try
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
                    catch (System.Exception ex)
                    {
                        __ex = ex;
                        this.MonitoringBehavior.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                        throw;
                    }
                    finally
                    {
                        __sw.Stop();
                        string __msg = $"Finished ConfigureJwtBearerOptons in {__sw.Elapsed.TotalMilliseconds} ms. ExceptionOccurred={(__ex != null)}";
                        if (__ex != null)
                        {
                            __msg += $", Exception: {__ex.Message}";
                        }
                        this.MonitoringBehavior.Inform(InformationNotificationFactory.Instance.CreateNotification(__msg));
                    }
                }

                services.AddAuthentication(ConfigureAuthenticationOptions).AddJwtBearer(ConfigureJwtBearerOptons);
                services.AddControllers().AddNewtonsoftJson(ConfigureMvcNewtonsoftJsonOptions);

                services.AddSingleton(typeof(IProvider), this.ProviderBehavior);
                services.AddSingleton(typeof(IMonitor), this.MonitoringBehavior);
            }
            catch (System.Exception ex)
            {
                __exception = ex;
                this.MonitoringBehavior.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                __stopwatch.Stop();
                string __message = $"Finished execution of {nameof(ConfigureServices)} in {__stopwatch.Elapsed.TotalMilliseconds} ms. ExceptionOccurred={(__exception != null)}";
                if (__exception != null)
                {
                    __message += $", Exception: {__exception.Message}";
                }
                this.MonitoringBehavior.Inform(InformationNotificationFactory.Instance.CreateNotification(__message));
            }
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app)
        {
            var __stopwatch = Stopwatch.StartNew();
            System.Exception __exception = null;
            this.MonitoringBehavior.Inform(InformationNotificationFactory.Instance.CreateNotification($"Begin execution of {nameof(Configure)} with parameter app."));
            try
            {
                if (this.environment.IsDevelopment())
                {
                    app.UseDeveloperExceptionPage();
                }

                app.UseHsts();
                app.UseRouting();
                app.UseHttpsRedirection();
                app.UseAuthentication();
                app.UseAuthorization();

                app.UseEndpoints(
                    (IEndpointRouteBuilder endpoints) =>
                    {
                        endpoints.MapDefaultControllerRoute();
                    });
            }
            catch (System.Exception ex)
            {
                __exception = ex;
                this.MonitoringBehavior.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                __stopwatch.Stop();
                string __message = $"Finished execution of {nameof(Configure)} in {__stopwatch.Elapsed.TotalMilliseconds} ms. ExceptionOccurred={(__exception != null)}";
                if (__exception != null)
                {
                    __message += $", Exception: {__exception.Message}";
                }
                this.MonitoringBehavior.Inform(InformationNotificationFactory.Instance.CreateNotification(__message));
            }
        }

        private Task AuthenticationFailed(AuthenticationFailedContext arg)
        {
            var __stopwatch = Stopwatch.StartNew();
            System.Exception __exception = null;
            this.MonitoringBehavior.Inform(InformationNotificationFactory.Instance.CreateNotification("Begin execution of AuthenticationFailed."));
            try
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
            catch (System.Exception ex)
            {
                __exception = ex;
                this.MonitoringBehavior.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                __stopwatch.Stop();
                string __message = $"Finished execution of AuthenticationFailed in {__stopwatch.Elapsed.TotalMilliseconds} ms. ExceptionOccurred={(__exception != null)}";
                if (__exception != null)
                {
                    __message += $", Exception: {__exception.Message}";
                }
                this.MonitoringBehavior.Inform(InformationNotificationFactory.Instance.CreateNotification(__message));
            }
        }
    }
}
