using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Responses;

namespace TransportionWebApi.API.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(
            RequestDelegate next,
            ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (OperationCanceledException)
                when (context.RequestAborted.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                if (context.Response.HasStarted)
                    throw;

                await HandleExceptionAsync(context, exception);
            }
        }

        private async Task HandleExceptionAsync(
            HttpContext context,
            Exception exception)
        {
            var statusCode = exception switch
            {
                ValidationException =>
                    StatusCodes.Status400BadRequest,

                BusinessException =>
                    StatusCodes.Status400BadRequest,

                NotFoundException =>
                    StatusCodes.Status404NotFound,

                ConflictException =>
                    StatusCodes.Status409Conflict,

                _ =>
                    StatusCodes.Status500InternalServerError
            };

            var message = statusCode ==
                StatusCodes.Status500InternalServerError
                    ? "An unexpected error occurred."
                    : exception.Message;

            if (statusCode ==
                StatusCodes.Status500InternalServerError)
            {
                _logger.LogError(
                    exception,
                    "An unexpected error occurred. TraceId: {TraceId}",
                    context.TraceIdentifier);
            }
            else
            {
                _logger.LogWarning(
                    "Request failed. StatusCode: {StatusCode}, TraceId: {TraceId}",
                    statusCode,
                    context.TraceIdentifier);
            }

            var errors = exception is ValidationException validationException
                ? validationException.Errors
                : new List<string>();

            var response = ApiResponse<object>.Fail(
                message,
                errors);

            context.Response.Clear();
            context.Response.StatusCode = statusCode;

            await context.Response.WriteAsJsonAsync(response);
        }
    }
}