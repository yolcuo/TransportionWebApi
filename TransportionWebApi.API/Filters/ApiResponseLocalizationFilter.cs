using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Localization;
using TransportionWebApi.Core.Responses;

namespace TransportionWebApi.API.Filters
{
    public class ApiResponseLocalizationFilter : IResultFilter
    {
        private readonly IStringLocalizer<ApiMessages> _localizer;

        public ApiResponseLocalizationFilter(
            IStringLocalizer<ApiMessages> localizer)
        {
            _localizer = localizer;
        }

        public void OnResultExecuting(
            ResultExecutingContext context)
        {
            if (context.Result is ObjectResult objectResult &&
                objectResult.Value is ILocalizableApiResponse response)
            {
                response.LocalizeMessage(Translate);
            }
        }

        public void OnResultExecuted(
            ResultExecutedContext context)
        {
        }

        private string Translate(string message)
        {
            var localized = _localizer[message];

            return localized.ResourceNotFound
                ? message
                : localized.Value;
        }
    }
}