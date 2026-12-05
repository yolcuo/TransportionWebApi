using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using System.Threading.RateLimiting;
using TransportionWebApi.API.Authorization;
using TransportionWebApi.API.Controllers;
using TransportionWebApi.API.Extensions;
using TransportionWebApi.API.Helpers;
using TransportionWebApi.API.Middlewares;
using TransportionWebApi.API.Options;
using TransportionWebApi.API.Services;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.BL.Options;
using TransportionWebApi.BL.Seed;
using TransportionWebApi.BL.Services;
using TransportionWebApi.Core.Interfaces;
using TransportionWebApi.Core.Interfaces.Repositories;
using TransportionWebApi.Core.Responses;
using TransportionWebApi.DAL.Context;
using TransportionWebApi.DAL.Interceptors;
using TransportionWebApi.DAL.Repositories;
using TransportionWebApi.DAL.Seed;
using TransportionWebApi.DAL.UnitOfWork;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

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
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState.Values
            .SelectMany(x => x.Errors)
            .Select(x => string.IsNullOrWhiteSpace(x.ErrorMessage)
                ? "Invalid request value."
                : x.ErrorMessage)
            .ToList();

        var response = ApiResponse<object>.Fail(
            "Validation failed.",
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
        var response = ApiResponse<object>.Fail(
            "Too many requests. Please try again later.");

        await context.HttpContext.Response.WriteAsJsonAsync(
            response,
            cancellationToken: cancellationToken);
    };
});
builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<
    ICurrentUserService,
    CurrentUserService>();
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

// Exception Middleware

app.UseMiddleware<ExceptionMiddleware>();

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

        if ((!hasPermissionAttribute &&
     !hasDynamicPermissionAttribute) ||
    allowsAnonymous)
        {
            context.Response.StatusCode =
                StatusCodes.Status403Forbidden;

            var response = ApiResponse<object>.Fail(
                "Permission authorization is not " +
                "configured for this endpoint.");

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
