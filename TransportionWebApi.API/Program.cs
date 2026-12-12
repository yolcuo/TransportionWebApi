using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.OpenApi;
using PdfSharp.Fonts;
using System.Threading.RateLimiting;
using TransportionWebApi.API;
using TransportionWebApi.API.Authorization;
using TransportionWebApi.API.Controllers;
using TransportionWebApi.API.Extensions;
using TransportionWebApi.API.Filters;
using TransportionWebApi.API.Helpers;
using TransportionWebApi.API.Middlewares;
using TransportionWebApi.API.Options;
using TransportionWebApi.API.Services;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.BL.Options;
using TransportionWebApi.BL.Seed;
using TransportionWebApi.BL.Services;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Interfaces;
using TransportionWebApi.Core.Interfaces.Repositories;
using TransportionWebApi.Core.Responses;
using TransportionWebApi.DAL.Context;
using TransportionWebApi.DAL.Interceptors;
using TransportionWebApi.DAL.Repositories;
using TransportionWebApi.DAL.Seed;
using TransportionWebApi.DAL.UnitOfWork;

var builder = WebApplication.CreateBuilder(args);
if (OperatingSystem.IsWindows())
{
    GlobalFontSettings.UseWindowsFontsUnderWindows = true;
}

// Add services to the container.

builder.Services.AddControllers(options =>
{
    options.Filters.Add<ApiResponseLocalizationFilter>();
})
.AddDataAnnotationsLocalization(options =>
{
    options.DataAnnotationLocalizerProvider =
        (type, factory) =>
            factory.Create(typeof(ApiMessages));
});

// Database Connection
builder.Services.AddScoped<AuditInterceptor>();

builder.Services.AddDbContext<TransportionDbContext>(
    (serviceProvider, options) =>
    {
        options.UseSqlServer(
            builder.Configuration.GetConnectionString(
                "DefaultConnection"));

        options.AddInterceptors(
            serviceProvider.GetRequiredService<AuditInterceptor>());
    });

// Repository Dependency Injection
builder.Services.AddScoped(
    typeof(IGenericRepository<>),
    typeof(GenericRepository<>)
);

// Unit of Work Dependency Injection
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IPersonnelService, PersonnelService>();
builder.Services.AddScoped<ICountryService, CountryService>();
builder.Services.AddScoped<ICityService, CityService>();
builder.Services.AddScoped<IPostalCodeService, PostalCodeService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
// Customer & Company
builder.Services.AddScoped<ICustomerAddressService, CustomerAddressService>();
builder.Services.AddScoped<ICompanyService, CompanyService>();
builder.Services.AddScoped<ICompanyAddressService, CompanyAddressService>();

// Catalog
builder.Services.AddScoped<IItemCategoryService, ItemCategoryService>();
builder.Services.AddScoped<IItemService, ItemService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IServiceService, ServiceService>();

// Pricing Parameters
builder.Services.AddScoped<IPricingParameterService, PricingParameterService>();
builder.Services.AddScoped<IAddressPricingParameterService, AddressPricingParameterService>();

// Transport
builder.Services.AddScoped<ITransportService, TransportService>();
builder.Services.AddScoped<ITransportAddressService, TransportAddressService>();
builder.Services.AddScoped<ITransportItemService, TransportItemService>();
builder.Services.AddScoped<ITransportAssignmentService, TransportAssignmentService>();
builder.Services.AddScoped<ITransportCartItemService, TransportCartItemService>();

// Price Calculation & Offer
builder.Services.AddScoped<IPriceCalculationService, PriceCalculationService>();
builder.Services.AddScoped<ITransportOfferHistoryService, TransportOfferHistoryService>();

builder.Services.AddScoped<IPdfService, PdfService>();

builder.Services.AddScoped<
    IPasswordService,
    PasswordService>();
builder.Services.AddScoped<
    IPermissionService,
    PermissionService>();
builder.Services.Configure<JwtOptions>(
    builder.Configuration.GetSection(
        JwtOptions.SectionName));

builder.Services.AddScoped<ITokenService, TokenService>();

builder.Services.Configure<AuthOptions>(
    builder.Configuration.GetSection(
        AuthOptions.SectionName));

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services
    .AddOptions<AuthCookieOptions>()
    .Bind(builder.Configuration.GetSection(
        AuthCookieOptions.SectionName))
    .Validate(
        options =>
            !string.IsNullOrWhiteSpace(options.Name) &&
            options.Name.StartsWith(
                "__Secure-",
                StringComparison.Ordinal) &&
            options.Path == "/api/Auth",
        "Authentication cookie configuration is invalid.")
    .ValidateOnStart();

builder.Services.AddScoped<AuthCookieHelper>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Components ??= new OpenApiComponents();

        document.Components.SecuritySchemes ??=
            new Dictionary<string, IOpenApiSecurityScheme>();

        document.Components.SecuritySchemes["Bearer"] =
            new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "Enter your JWT access token."
            };

        return Task.CompletedTask;
    });

    options.AddOperationTransformer((operation, context, cancellationToken) =>
    {
        var metadata =
            context.Description.ActionDescriptor.EndpointMetadata;

        if (metadata.OfType<IAllowAnonymous>().Any())
            return Task.CompletedTask;

        operation.Security ??=
            new List<OpenApiSecurityRequirement>();

        operation.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer")] =
                new List<string>()
        });

        return Task.CompletedTask;
    });
});

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    // Let our localized status-code fallback handle empty client errors.
    options.SuppressMapClientErrors = true;
    options.InvalidModelStateResponseFactory = context =>
    {
        var localizer = context.HttpContext.RequestServices
            .GetRequiredService<IStringLocalizer<ApiMessages>>();

        var knownTranslations = localizer.GetAllStrings(
            includeParentCultures: true)
            .ToList();

        var translatedValues = knownTranslations
            .Select(x => x.Value)
            .ToHashSet(StringComparer.Ordinal);

        var fields = knownTranslations
            .Where(x => x.Name.StartsWith("Field.", StringComparison.Ordinal))
            .GroupBy(x => x.Name["Field.".Length..],
                StringComparer.OrdinalIgnoreCase)
            .ToDictionary(x => x.Key, x => x.First().Value,
                StringComparer.OrdinalIgnoreCase);

        var errors = context.ModelState
            .SelectMany(entry => entry.Value!.Errors.Select(error =>
            {
                if (error.Exception == null &&
                    !string.IsNullOrWhiteSpace(error.ErrorMessage))
                {
                    var localized = localizer[error.ErrorMessage];
                    if (!localized.ResourceNotFound)
                        return localized.Value;

                    // MVC already localizes explicit DataAnnotations messages.
                    if (translatedValues.Contains(error.ErrorMessage))
                        return error.ErrorMessage;
                }

                // Invalid JSON, model binding and implicit required messages.
                // Never echo user input or formatter exception details.
                var field = entry.Key.Split('.').LastOrDefault() ?? "";
                var index = field.IndexOf('[');
                if (index >= 0)
                    field = field[..index];

                return fields.TryGetValue(field, out var label)
                    ? localizer[ApiMessageKeys.InvalidFieldValue, label].Value
                    : localizer[ApiMessageKeys.InvalidRequestValue].Value;
            }))
            .ToList();

        var response = ApiResponse<object>.Fail(
            localizer[ApiMessageKeys.ValidationFailed].Value,
            errors);

        return new BadRequestObjectResult(response);
    };
});

builder.Services.Configure<AdminSeedOptions>(
    builder.Configuration.GetSection(
        AdminSeedOptions.SectionName));

builder.Services.AddScoped<AdminSeeder>();
builder.Services.AddJwtAuthentication(
    builder.Configuration);

builder.Services.AddScoped<
    IPermissionAuthorizationService,
    PermissionAuthorizationService>();

builder.Services.AddSingleton<
    IAuthorizationPolicyProvider,
    PermissionPolicyProvider>();

builder.Services.AddScoped<
    IAuthorizationHandler,
    PermissionAuthorizationHandler>();

builder.Services.Configure<AuthRequestSecurityOptions>(
    builder.Configuration.GetSection(
        AuthRequestSecurityOptions.SectionName));
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode =
        StatusCodes.Status429TooManyRequests;

    options.AddPolicy("AuthSensitive", context =>
    {
        var ipAddress = context.Connection
            .RemoteIpAddress?
            .ToString() ?? "unknown";

        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: ipAddress,
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 20,

                Window = TimeSpan.FromMinutes(1),

                QueueLimit = 0,

                AutoReplenishment = true
            });
    });

    options.OnRejected = async (context, cancellationToken) =>
    {
        var localizer = context.HttpContext.RequestServices
            .GetRequiredService<IStringLocalizer<ApiMessages>>();

        var response = ApiResponse<object>.Fail(
            localizer[ApiMessageKeys.TooManyRequests].Value);

        await context.HttpContext.Response.WriteAsJsonAsync(
            response,
            cancellationToken: cancellationToken);
    };
});
builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<
    ICurrentUserService,
    CurrentUserService>();
builder.Services.AddScoped<
    IDashboardService,
    DashboardService>();
builder.Services.AddScoped<
    IPersonnelPreferenceService,
    PersonnelPreferenceService>();
builder.Services.AddApplicationLocalization();

// SMTP Configuration

builder.Services
    .AddOptions<SmtpOptions>()
    .Bind(builder.Configuration.GetSection(
        SmtpOptions.SectionName))
    .Validate(
        options =>
        (builder.Environment.IsDevelopment() &&
    builder.Configuration.GetValue<bool>("EmailSimulation:Enabled")) ||
            !options.Enabled ||
            (
                !string.IsNullOrWhiteSpace(options.Host) &&
                !string.IsNullOrWhiteSpace(options.Username) &&
                !string.IsNullOrWhiteSpace(options.Password) &&
                !string.IsNullOrWhiteSpace(options.SenderEmail) &&
                !string.IsNullOrWhiteSpace(options.SenderName) &&
                new System.ComponentModel.DataAnnotations
                    .EmailAddressAttribute()
                    .IsValid(options.SenderEmail) &&
                options.Port > 0 &&
                options.Port <= 65535 &&
                options.TimeoutSeconds >= 5 &&
                options.TimeoutSeconds <= 120
            ),
        "SMTP configuration is invalid.")
    .ValidateOnStart();

// Email Service

var emailSimulationEnabled = builder.Configuration
    .GetValue<bool>("EmailSimulation:Enabled");

if (emailSimulationEnabled &&
    !builder.Environment.IsDevelopment())
{
    throw new InvalidOperationException(
        "Email simulation can only be enabled in Development.");
}

if (emailSimulationEnabled)
{
    builder.Services.AddScoped<
        IEmailService,
        DevelopmentEmailService>();

    builder.Services.PostConfigure<SmtpOptions>(options =>
    {
        options.Enabled = true;
    });
}
else
{
    builder.Services.AddScoped<
        IEmailService,
        EmailService>();
}
builder.Services.AddScoped<
    ITransportOfferEmailResolutionService,
    TransportOfferEmailResolutionService>();
// Offer PDF Configuration

builder.Services
    .AddOptions<OfferPdfOptions>()
    .Bind(builder.Configuration.GetSection(
        OfferPdfOptions.SectionName))
    .Validate(
        options =>
            !string.IsNullOrWhiteSpace(options.IssuerName) &&
            !string.IsNullOrWhiteSpace(options.IssuerAddress) &&
            string.Equals(
                options.LanguageCode,
                "de-DE",
                StringComparison.OrdinalIgnoreCase),
        "Offer PDF configuration is invalid.")
    .ValidateOnStart();

// Offer Document Service

builder.Services.AddScoped<
    ITransportOfferDocumentService,
    TransportOfferDocumentService>();
builder.Services.AddScoped<
    ITransportOfferEmailService,
    TransportOfferEmailService>();
var app = builder.Build();

// Database Seeder

if (app.Configuration.GetValue<bool>(
    "DatabaseSeed:Enabled"))
{
    await using var scope =
        app.Services.CreateAsyncScope();

    var context = scope.ServiceProvider
        .GetRequiredService<TransportionDbContext>();

    await DatabaseSeeder.SeedAsync(context);
}

// Admin Seeder

if (app.Configuration.GetValue<bool>(
    "AdminSeed:Enabled"))
{
    await using var scope =
        app.Services.CreateAsyncScope();

    var adminSeeder = scope.ServiceProvider
        .GetRequiredService<AdminSeeder>();

    await adminSeeder.SeedAsync();
}
app.UseRequestLocalization();

app.Use(async (context, next) =>
{
    context.Response.OnStarting(() =>
    {
        if (!context.Request.Path.StartsWithSegments("/api"))
            return Task.CompletedTask;

        var vary = context.Response.Headers["Vary"].ToString();
        if (!vary.Split(',', StringSplitOptions.TrimEntries)
            .Any(x => x == "*" ||
                x.Equals("Accept-Language", StringComparison.OrdinalIgnoreCase)))
        {
            context.Response.Headers.Append("Vary", "Accept-Language");
        }

        return Task.CompletedTask;
    });

    await next(context);
});

app.UseMiddleware<ExceptionMiddleware>();

// Empty framework error responses (e.g. unknown route / wrong method).
app.UseStatusCodePages(async statusContext =>
{
    var context = statusContext.HttpContext;
    if (!context.Request.Path.StartsWithSegments("/api"))
        return;

    var key = context.Response.StatusCode switch
    {
        StatusCodes.Status400BadRequest => ApiMessageKeys.InvalidRequestValue,
        StatusCodes.Status401Unauthorized => ApiMessageKeys.Unauthorized,
        StatusCodes.Status403Forbidden => ApiMessageKeys.Forbidden,
        StatusCodes.Status404NotFound => ApiMessageKeys.NotFound,
        StatusCodes.Status405MethodNotAllowed => ApiMessageKeys.MethodNotAllowed,
        StatusCodes.Status409Conflict => ApiMessageKeys.Conflict,
        StatusCodes.Status415UnsupportedMediaType => ApiMessageKeys.UnsupportedMediaType,
        StatusCodes.Status429TooManyRequests => ApiMessageKeys.TooManyRequests,
        StatusCodes.Status500InternalServerError => ApiMessageKeys.UnexpectedError,
        _ => null
    };

    if (key == null)
        return;

    var localizer = context.RequestServices
        .GetRequiredService<IStringLocalizer<ApiMessages>>();

    await context.Response.WriteAsJsonAsync(
        ApiResponse<object>.Fail(localizer[key].Value),
        cancellationToken: context.RequestAborted);
});

app.UseHttpsRedirection();

// Swagger

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "Transportion Web API v1");

        options.EnablePersistAuthorization();
    });
}

// Routing

app.UseRouting();

// Rate Limiting

app.UseRateLimiter();

// Authentication Request Security

app.UseMiddleware<AuthRequestSecurityMiddleware>();

// Authentication

app.UseAuthentication();

// Mandatory Password Change

app.UseMiddleware<PasswordChangeMiddleware>();

// Authorization

app.UseAuthorization();

// Temporary Permission Security Control

app.Use(async (context, next) =>
{
    var endpoint = context.GetEndpoint();

    var action = endpoint?
        .Metadata
        .GetMetadata<ControllerActionDescriptor>();

    if (action != null &&
        action.ControllerTypeInfo.AsType() !=
            typeof(AuthController))
    {
        var hasPermissionAttribute =
            endpoint!.Metadata
                .GetOrderedMetadata<HasPermissionAttribute>()
                .Count > 0;
        var hasDynamicPermissionAttribute =
    endpoint.Metadata
        .GetMetadata<DynamicPermissionAttribute>() != null;
        var allowsAnonymous =
            endpoint.Metadata
                .GetMetadata<IAllowAnonymous>() != null;

        var isSelfProfileAction =
            action.ControllerTypeInfo.AsType() == typeof(ProfileController) &&
            (action.ActionName == nameof(ProfileController.GetLanguage) ||
             action.ActionName == nameof(ProfileController.UpdateLanguage)) &&
            context.User.Identity?.IsAuthenticated == true &&
            !allowsAnonymous;

        if ((!hasPermissionAttribute &&
             !hasDynamicPermissionAttribute &&
             !isSelfProfileAction) ||
            allowsAnonymous)
        {
            context.Response.StatusCode =
                StatusCodes.Status403Forbidden;

            var localizer = context.RequestServices
                .GetRequiredService<IStringLocalizer<ApiMessages>>();

            var response = ApiResponse<object>.Fail(
                localizer[ApiMessageKeys.PermissionNotConfigured].Value);

            await context.Response.WriteAsJsonAsync(
                response,
                cancellationToken:
                    context.RequestAborted);

            return;
        }
    }

    await next(context);
});

// Controllers

app.MapControllers();

app.Run();
