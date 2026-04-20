using Ocelot.Configuration;
using ResponseWrapperLib.Exceptions;
using ResponseWrapperLib.Wrappers;
using System.Net;
using System.Text.Json;
using System.Threading;

namespace ABCGateway.Middlewares
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        public ErrorHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);

                if (httpContext.Response.StatusCode == StatusCodes.Status502BadGateway)
                {
                    // Service Unavailable
                    var downstreamDomain = GetDownstreamDomain(httpContext);
                    throw new ServiceUnAvailableException($"{downstreamDomain} - Service is temporarily unavailable");
                }
            }
            catch (Exception ex)
            {
                var response = httpContext.Response;
                response.ContentType = "application/json";

                var responseWrapper = await ResponseWrapper.FailAsync();

                switch (ex)
                {
                    case ServiceUnAvailableException suaex:
                        response.StatusCode = (int)suaex.StatusCode;
                        responseWrapper.Messages = [suaex.FriendlyErrorMessage];
                        break;
                    default:
                        response.StatusCode = (int)HttpStatusCode.InternalServerError;
                        responseWrapper.Messages = [ex.Message];
                        break;
                }

                var result = JsonSerializer.Serialize(responseWrapper);
                await response.WriteAsync(result);
            }
        }

        private static string GetDownstreamDomain(HttpContext httpContext)
        {
            if (httpContext.Items.TryGetValue("DownstreamRoute", out var downstreamRouteObj)
                && downstreamRouteObj is DownstreamRoute downstreamRoute)
            {
                var scheme = downstreamRoute.DownstreamScheme;

                var hostAndPort = downstreamRoute.DownstreamAddresses[0];

                if (hostAndPort is not null)
                {
                    return $"{scheme}://{hostAndPort.Host}:{hostAndPort.Port}";
                }
            }
            return "UnknownService";
        }
    }
}
