using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace ApiMLSA10.Core
{
    /*   public class PreflightRequestMiddleware
       {
           private readonly RequestDelegate Next;
           public PreflightRequestMiddleware(RequestDelegate next)
           {
               Next = next;
           }
           public Task Invoke(HttpContext context)
           {
               return BeginInvoke(context);
           }
           private Task BeginInvoke(HttpContext context)
           {
               context.Response.Headers.Add("Access-Control-Allow-Credentials", new[] { "true" });
               context.Response.Headers.Add("Access-Control-Allow-Headers", new[] { "Origin, X-Requested-With, Content-Type, Accept, Athorization, ActualUserOrImpersonatedUserSamAccount, IsImpersonatedUser" });
               context.Response.Headers.Add("Access-Control-Allow-Methods", new[] { "GET, POST, PUT, DELETE, OPTIONS" });
               if (context.Request.Method == HttpMethod.Options.Method)
               {
                   context.Response.StatusCode = (int)System.Net.HttpStatusCode.OK;
                   return context.Response.WriteAsync("OK");
               }
               return Next.Invoke(context);
           }
       }*/
   /* public class ApplicationCorsPolicy : Attribute, ICorsPolicyProvider
    {
        public async Task<CorsPolicy> GetPolicyAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var corsRequestContext = request.Content; // GetRequestContext();
            var originRequested = await corsRequestContext.ReadAsStringAsync;

            if (await IsOriginFromAPaidCustomer(originRequested))
            {
                // Grant CORS request
                var policy = new CorsPolicy
                {
                  //  AllowAnyHeader = true,
                   // AllowAnyMethod = true
                };
                policy.Origins.Add(originRequested);
                return policy;
            }
            // Reject CORS request
            return null;
        }

        private async Task<bool> IsOriginFromAPaidCustomer(string originRequested)
        {
            // Do database look up here to determine if origin should be allowed.
            // In my application I have a table that has a list of domains that are
            // allowed to make API requests to my service. This is validated here.
            return true;
        }
    }*/
}
