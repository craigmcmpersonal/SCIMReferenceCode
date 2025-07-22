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
    using Microsoft.IdentityModel.Tokens;
    using Microsoft.SCIM; // For IMonitor and Notification factories

    // Controller for generating a bearer token for authorization during testing.
    // This is not meant to replace proper Oauth for authentication purposes.
    [Route("scim/token")]
    [ApiController]
    public class TokenController : ControllerBase
    {
        private readonly IConfiguration configuration;
        private readonly IMonitor monitor;
        private const int defaultTokenExpirationTimeInMins = 120;

        public TokenController(IConfiguration Configuration, IMonitor monitor)
        {
            // Assign dependencies early so we can use them for logging
            this.configuration = Configuration ?? throw new ArgumentNullException(nameof(Configuration));
            this.monitor = monitor ?? throw new ArgumentNullException(nameof(monitor));

            // Entry log
            var ctorEntryNotification = InformationNotificationFactory.Instance.CreateNotification(
                "Starting execution of TokenController constructor with IConfiguration and IMonitor dependencies.");
            this.monitor.Inform(ctorEntryNotification);

            Stopwatch stopwatch = Stopwatch.StartNew();
            bool exceptionOccurred = false;
            Exception caughtException = null;
            try
            {
                // No additional work required in constructor body. All assignments already done above.
            }
            catch (Exception ex)
            {
                exceptionOccurred = true;
                caughtException = ex;
                this.monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                var ctorExitMessage = exceptionOccurred ?
                    $"Finished execution of TokenController constructor after {stopwatch.Elapsed}. Exception: {caughtException!.Message}" :
                    $"Finished execution of TokenController constructor successfully after {stopwatch.Elapsed}.";

                var ctorExitNotification = InformationNotificationFactory.Instance.CreateNotification(ctorExitMessage);
                this.monitor.Inform(ctorExitNotification);
            }
        }

        private string GenerateJSONWebToken()
        {
            var entryNotification = InformationNotificationFactory.Instance.CreateNotification(
                "Starting execution of GenerateJSONWebToken().");
            this.monitor.Inform(entryNotification);

            Stopwatch stopwatch = Stopwatch.StartNew();
            bool exceptionOccurred = false;
            Exception caughtException = null;
            try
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
            catch (Exception ex)
            {
                exceptionOccurred = true;
                caughtException = ex;
                this.monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                var exitMessage = exceptionOccurred ?
                    $"Finished execution of GenerateJSONWebToken() after {stopwatch.Elapsed}. Exception: {caughtException!.Message}" :
                    $"Finished execution of GenerateJSONWebToken() successfully after {stopwatch.Elapsed}.";
                var exitNotification = InformationNotificationFactory.Instance.CreateNotification(exitMessage);
                this.monitor.Inform(exitNotification);
            }
        }

        [HttpGet]
        public ActionResult Get()
        {
            var entryNotification = InformationNotificationFactory.Instance.CreateNotification(
                "Starting execution of TokenController.Get() to issue a test bearer token.");
            this.monitor.Inform(entryNotification);

            Stopwatch stopwatch = Stopwatch.StartNew();
            bool exceptionOccurred = false;
            Exception caughtException = null;
            try
            {
                string tokenString = this.GenerateJSONWebToken();
                return this.Ok(new { token = tokenString });
            }
            catch (Exception ex)
            {
                exceptionOccurred = true;
                caughtException = ex;
                this.monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                var exitMessage = exceptionOccurred ?
                    $"Finished execution of TokenController.Get() after {stopwatch.Elapsed}. Exception: {caughtException!.Message}" :
                    $"Finished execution of TokenController.Get() successfully after {stopwatch.Elapsed}.";

                var exitNotification = InformationNotificationFactory.Instance.CreateNotification(exitMessage);
                this.monitor.Inform(exitNotification);
            }
        }

    }
}