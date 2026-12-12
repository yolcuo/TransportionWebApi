using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System.Globalization;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Responses;

namespace TransportionWebApi.API.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;
        private readonly IStringLocalizer<ApiMessages> _localizer;

        public ExceptionMiddleware(
            RequestDelegate next,
            ILogger<ExceptionMiddleware> logger,
            IStringLocalizer<ApiMessages> localizer)
        {
            _next = next;
            _logger = logger;
            _localizer = localizer;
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
        ? ApiMessageKeys.UnexpectedError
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

            var localizedMessage = exception switch
            {
                NotFoundException notFound
                    when notFound.EntityNameKey != null =>
                        Format(ApiMessageKeys.EntityNotFound,
                            Translate(notFound.EntityNameKey)),

                ConflictException conflict
                    when conflict.RelatedEntityKey != null =>
                        Format(message, Translate(conflict.RelatedEntityKey)),

                ValidationException validation
                    when validation.FieldNameKey != null =>
                        Format(message, Translate(validation.FieldNameKey)),

                _ => Translate(message)
            };

            var localizedErrors =
                exception is ValidationException structured &&
                structured.LocalizedErrors != null &&
                databaseConflictMessage == null
                    ? structured.LocalizedErrors
                        .Select(error => Format(error.Key, error.Arguments))
                        .ToList()
                    : errors.Select(error =>
                        exception is ValidationException validation &&
                        validation.FieldNameKey != null &&
                        error == exception.Message
                            ? localizedMessage
                            : Translate(error))
                        .ToList();

            var response = ApiResponse<object>.Fail(
     localizedMessage,
     localizedErrors);

            context.Response.Clear();

            context.Response.StatusCode = statusCode;

            context.Response.Headers["Content-Language"] =
                CultureInfo.CurrentUICulture.Name;

            await context.Response.WriteAsJsonAsync(
                response,
                cancellationToken: context.RequestAborted);
        }
        private string Format(string key, params object[] arguments)
        {
            var localized = _localizer[key];
            if (localized.ResourceNotFound)
            {
                _logger.LogWarning("Missing API localization key: {Key}", key);
                return Translate(ApiMessageKeys.UnexpectedError);
            }

            return string.Format(
                CultureInfo.CurrentUICulture, localized.Value, arguments);
        }

        private string Translate(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return string.Empty;

            var localized = _localizer[message];

            return localized.ResourceNotFound
                ? message
                : localized.Value;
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
                return ApiMessageKeys.ConcurrencyConflict;
            }

            var sqlException = GetSqlException(exception);

            if (sqlException == null)
                return null;

            return sqlException.Number switch
            {
                2601 or 2627 =>
                    ApiMessageKeys.DuplicateRecord,

                547 =>
                    ApiMessageKeys.DatabaseConstraintViolation,

                1205 =>
                    ApiMessageKeys.TransactionConflict,

                _ => null
            };
        }
    }
}