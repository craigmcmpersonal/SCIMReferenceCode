//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM.WebHostSample.Extensions
{
    using Microsoft.AspNetCore.Builder;
    using Microsoft.SCIM.WebHostSample.Middleware;

    public static class RequestContextApplicationBuilderExtensions
    {
        public static IApplicationBuilder UseRequestContext(this IApplicationBuilder app)
        {
            return app.UseMiddleware<RequestContextMiddleware>();
        }
    }
}
