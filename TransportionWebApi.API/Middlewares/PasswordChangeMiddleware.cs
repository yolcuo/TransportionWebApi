using Microsoft.Extensions.Localization;
using Microsoft.AspNetCore.Mvc.Controllers;
using TransportionWebApi.API.Controllers;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Responses;

namespace TransportionWebApi.API.Middlewares
{
    public class PasswordChangeMiddleware
    {
        private readonly RequestDelegate _next;

        private static readonly HashSet<string>
            AllowedAuthActions = new(StringComparer.Ordinal)
            {
                nameof(AuthController.Login),
                nameof(AuthController.Refresh),
                nameof(AuthController.Me),
                nameof(AuthController.Logout),
                nameof(AuthController.ChangePassword)
            };

        public PasswordChangeMiddleware(
            RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(
            HttpContext context)
        {
            if (context.User.Identity?.IsAuthenticated != true)
            {
                await _next(context);

                return;
            }

            var mustChangePassword =
                context.Items.TryGetValue(
                    CustomClaimTypes.MustChangePassword,
                    out var value) &&
                value is true;

            if (!mustChangePassword)
            {
                await _next(context);

                return;
            }

            var action = context.GetEndpoint()?
                .Metadata
                .GetMetadata<ControllerActionDescriptor>();

            var isAllowedAction =
                action != null &&
                action.ControllerTypeInfo.AsType() ==
                    typeof(AuthController) &&
                AllowedAuthActions.Contains(
                    action.ActionName);

            if (isAllowedAction)
            {
                await _next(context);

                return;
            }

            context.Response.StatusCode =
                StatusCodes.Status403Forbidden;

            var localizer = context.RequestServices
                .GetRequiredService<IStringLocalizer<ApiMessages>>();

            var response = ApiResponse<object>.Fail(
                localizer[ApiMessageKeys.PasswordChangeRequired].Value,
                new List<string>
                {
                    "PASSWORD_CHANGE_REQUIRED"
                });

            await context.Response.WriteAsJsonAsync(
                response,
                cancellationToken:
                    context.RequestAborted);
        }
    }
}