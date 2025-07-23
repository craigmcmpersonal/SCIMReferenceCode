//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM.WebHostSample.Controllers
{
    using System;
    using System.IdentityModel.Tokens.Jwt;
    using System.Text;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Microsoft.IdentityModel.Tokens;
    using Microsoft.SCIM; // For OperationLogger
    using System.Diagnostics;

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
            Stopwatch __scimLoggerStopwatch = Stopwatch.StartNew();
            Exception __scimLoggerException = null;
            OperationLogger.Log($"TokenController.GenerateJSONWebToken – Generating a JWT token using configuration: IssuerSigningKey=***, TokenIssuer={this.configuration["Token:TokenIssuer"]}, TokenAudience={this.configuration["Token:TokenAudience"]}, TokenLifetimeInMins={this.configuration["Token:TokenLifetimeInMins"]}");
            try
            {
                SymmetricSecurityKey securityKey =
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(this.configuration["Token:IssuerSigningKey"]));
                SigningCredentials credentials =
                    new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

                DateTime startTime = DateTime.UtcNow;
                DateTime expiryTime;
                if (double.TryParse(this.configuration["Token:TokenLifetimeInMins"], out double tokenExpiration))
                    expiryTime = startTime.AddMinutes(tokenExpiration);
                else
                    expiryTime = startTime.AddMinutes(defaultTokenExpirationTimeInMins);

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
                __scimLoggerException = ex;
                throw;
            }
            finally
            {
                __scimLoggerStopwatch.Stop();
                OperationLogger.Log($"TokenController.GenerateJSONWebToken – Finished execution. Duration: {__scimLoggerStopwatch.Elapsed.TotalMilliseconds} ms. Exception occurred: {(__scimLoggerException != null ? "Yes" : "No")}. Exception details: {(__scimLoggerException != null ? __scimLoggerException.ToString() : "None")}");
            }
        }

        [HttpGet]
        public ActionResult Get()
        {
            Stopwatch __scimLoggerStopwatch = Stopwatch.StartNew();
            Exception __scimLoggerException = null;
            OperationLogger.Log("TokenController.Get – Handling GET request to generate and return a JWT token");
            try
            {
                string tokenString = this.GenerateJSONWebToken();
                return this.Ok(new { token = tokenString });
            }
            catch (Exception ex)
            {
                __scimLoggerException = ex;
                throw;
            }
            finally
            {
                __scimLoggerStopwatch.Stop();
                OperationLogger.Log($"TokenController.Get – Finished execution. Duration: {__scimLoggerStopwatch.Elapsed.TotalMilliseconds} ms. Exception occurred: {(__scimLoggerException != null ? "Yes" : "No")}. Exception details: {(__scimLoggerException != null ? __scimLoggerException.ToString() : "None")}");
            }
        }

    }
}
