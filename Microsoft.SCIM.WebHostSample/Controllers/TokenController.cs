//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM.WebHostSample.Controllers
{
    using System;
    using System.Diagnostics;
    using System.IdentityModel.Tokens.Jwt;
    using System.Text;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.IdentityModel.Tokens;
    using Microsoft.SCIM;

    // Controller for generating a bearer token for authorization during testing.
    // This is not meant to replace proper Oauth for authentication purposes.
    [Route("scim/token")]
    [ApiController]
    public class TokenController : ControllerBase
    {
        private readonly IConfiguration configuration;        
        private const int defaultTokenExpirationTimeInMins = 120;

        public TokenController(IConfiguration Configuration)
        {
            this.configuration = Configuration;
        }

        private string GenerateJSONWebToken()
        {
            SymmetricSecurityKey securityKey =
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(this.configuration["Token:IssuerSigningKey"]));
            SigningCredentials credentials =
                new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            DateTime startTime = DateTime.UtcNow;
            DateTime expiryTime;
            if (double.TryParse(this.configuration["Token:TokenLifetimeInMins"], out double tokenExpiration))
            {
                expiryTime = startTime.AddMinutes(tokenExpiration);
            }
            else
            {
                expiryTime = startTime.AddMinutes(defaultTokenExpirationTimeInMins);
            }

            JwtSecurityToken token =
                new JwtSecurityToken(
                    this.configuration["Token:TokenIssuer"],
                    this.configuration["Token:TokenAudience"],
                    null,
                    notBefore: startTime,
                    expires: expiryTime,
                    signingCredentials: credentials);

            string result = new JwtSecurityTokenHandler().WriteToken(token);
            return result;
        }

        [HttpGet]
        public ActionResult Get()
        {
            // Lazily resolve the monitor so that constructor injection signature stays unchanged.
            IMonitor monitor = this.HttpContext.RequestServices.GetRequiredService<IMonitor>();
            string correlationId = Guid.NewGuid().ToString();
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caught = null;

            // Entry log
            monitor.Inform(
                InformationNotificationFactory.Instance.FormatNotification(
                    "TokenController.Get started – generating bearer token",
                    correlationId,
                    ServiceNotificationIdentifiers.TokenControllerGetStarted));
            try
            {
                string tokenString = this.GenerateJSONWebToken();
                return this.Ok(new { token = tokenString });
            }
            catch (Exception ex)
            {
                caught = ex;
                // Error log
                monitor.Report(
                    ExceptionNotificationFactory.Instance.CreateNotification(
                        ex,
                        correlationId,
                        ServiceNotificationIdentifiers.TokenControllerGetException));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                // Exit log
                monitor.Inform(
                    InformationNotificationFactory.Instance.FormatNotification(
                        "TokenController.Get finished – duration=" + stopwatch.Elapsed.ToString() + (caught == null ? "; no exception" : "; exception=" + caught.GetType().Name + ": " + caught.Message),
                        correlationId,
                        ServiceNotificationIdentifiers.TokenControllerGetFinished));
            }
        }

    }
}