using TransportionWebApi.Core.Constants;
using Microsoft.Extensions.Localization;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.Extensions.Options;
using TransportionWebApi.API.Controllers;
using TransportionWebApi.API.Options;
using TransportionWebApi.Core.Responses;

namespace TransportionWebApi.API.Middlewares
{
    public class AuthRequestSecurityMiddleware
    {
        private readonly RequestDelegate _next;

        private readonly AuthRequestSecurityOptions _options;

        public AuthRequestSecurityMiddleware(
            RequestDelegate next,
            IOptions<AuthRequestSecurityOptions> options)
        {
            _next = next;

            _options = options.Value;
        }

        public async Task InvokeAsync(
            HttpContext context)
        {
            var action = context.GetEndpoint()?
                .Metadata
                .GetMetadata<ControllerActionDescriptor>();

            var isAuthPostRequest =
                action != null &&
                action.ControllerTypeInfo.AsType() ==
                    typeof(AuthController) &&
                HttpMethods.IsPost(context.Request.Method);

            if (!isAuthPostRequest)
            {
                await _next(context);

                return;
            }

            var hasRequiredHeader =
                context.Request.Headers.TryGetValue(
                    "X-Transportion-Request",
                    out var requestHeader) &&
                requestHeader.Count == 1 &&
                requestHeader.ToString() == "1";

            if (!hasRequiredHeader)
            {
                await RejectAsync(context);

                return;
            }

            if (context.Request.Headers.TryGetValue(
                "Origin",
                out var originHeader))
            {
                var origin = originHeader.ToString();

                var isAllowedOrigin =
                    originHeader.Count == 1 &&
                    _options.AllowedOrigins.Contains(
                        origin,
                        StringComparer.OrdinalIgnoreCase);

                if (!isAllowedOrigin)
                {
                    await RejectAsync(context);

                    return;
                }
            }

            await _next(context);
        }

        private static async Task RejectAsync(
            HttpContext context)
        {
            context.Response.StatusCode =
                StatusCodes.Status403Forbidden;

            var localizer = context.RequestServices
                .GetRequiredService<IStringLocalizer<ApiMessages>>();

            var response = ApiResponse<object>.Fail(
                localizer[ApiMessageKeys.InvalidAuthRequestSecurity].Value);

            await context.Response.WriteAsJsonAsync(
                response,
                cancellationToken:
                    context.RequestAborted);
        }
    }
}