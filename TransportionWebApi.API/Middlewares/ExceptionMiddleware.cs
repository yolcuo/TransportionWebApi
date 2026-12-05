using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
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

                await HandleExceptionAsync(
                    context,
                    exception);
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

                UnauthorizedException =>
                    StatusCodes.Status401Unauthorized,
                ForbiddenException => StatusCodes.Status403Forbidden,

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

            var errors =
                exception is ValidationException validationException
                    ? validationException.Errors
                    : new List<string>();

            // Database exception handling

            var databaseConflictMessage =
                GetDatabaseConflictMessage(exception);

            if (databaseConflictMessage != null)
            {
                statusCode =
                    StatusCodes.Status409Conflict;

                message = databaseConflictMessage;

                errors = new List<string>
                {
                    databaseConflictMessage
                };
            }

            // Logging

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
                    "Request failed. StatusCode: {StatusCode}, " +
                    "ExceptionType: {ExceptionType}, TraceId: {TraceId}",
                    statusCode,
                    exception.GetType().Name,
                    context.TraceIdentifier);
            }

            // Response

            var response = ApiResponse<object>.Fail(
                message,
                errors);

            var setCookieHeaders =
    statusCode == StatusCodes.Status401Unauthorized
        ? context.Response.Headers["Set-Cookie"]
        : default;

            context.Response.Clear();

            if (setCookieHeaders.Count > 0)
            {
                context.Response.Headers["Set-Cookie"] =
                    setCookieHeaders;
            }

            context.Response.Headers["Cache-Control"] = "no-store";

            context.Response.StatusCode = statusCode;

            await context.Response.WriteAsJsonAsync(
                response,
                cancellationToken: context.RequestAborted);
        }

        private static SqlException? GetSqlException(
            Exception exception)
        {
            Exception? current = exception;

            while (current != null)
            {
                if (current is SqlException sqlException)
                {
                    return sqlException;
                }

                current = current.InnerException;
            }

            return null;
        }

        private static string? GetDatabaseConflictMessage(
            Exception exception)
        {
            if (exception is DbUpdateConcurrencyException)
            {
                return "The record was modified by another " +
                       "operation. Please try again.";
            }

            var sqlException = GetSqlException(exception);

            if (sqlException == null)
                return null;

            return sqlException.Number switch
            {
                2601 or 2627 =>
                    "A record with the same unique value already exists.",

                547 =>
                    "The operation violates a database constraint.",

                1205 =>
                    "The operation conflicts with another transaction. " +
                    "Please try again.",

                _ => null
            };
        }
    }
}