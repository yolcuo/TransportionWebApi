using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TransportionWebApi.API.Middlewares;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.BL.Options;
using TransportionWebApi.BL.Services;
using TransportionWebApi.Core.Interfaces;
using TransportionWebApi.Core.Interfaces.Repositories;
using TransportionWebApi.Core.Responses;
using TransportionWebApi.DAL.Context;
using TransportionWebApi.DAL.Repositories;
using TransportionWebApi.DAL.UnitOfWork;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// Database Connection
builder.Services.AddDbContext<TransportionDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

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
/*
var osrmOptions = builder.Configuration
    .GetSection("Osrm")
    .Get<OsrmOptions>()
    ?? throw new InvalidOperationException(
        "OSRM configuration is missing.");

builder.Services.AddSingleton(osrmOptions);

builder.Services.AddHttpClient<
    IDistanceService,
    OsrmDistanceService>(client =>
    {
        client.BaseAddress = new Uri(osrmOptions.BaseUrl);

        client.Timeout = TimeSpan.FromSeconds(
            osrmOptions.TimeoutSeconds);

        client.DefaultRequestHeaders.UserAgent.ParseAdd(
            "TransportionCRM/1.0");
    });
*/
// Business Layer Dependency Injection
//builder.Services.AddScoped<ICustomerService, CustomerService>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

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

var app = builder.Build();
app.UseMiddleware<ExceptionMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "Transportion Web API v1"
        );
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
