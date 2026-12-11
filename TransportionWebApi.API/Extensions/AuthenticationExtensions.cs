using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Localization;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.BL.Options;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Responses;

namespace TransportionWebApi.API.Extensions
{
    public static class AuthenticationExtensions
    {
        public static IServiceCollection AddJwtAuthentication(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var jwtOptions = configuration
                .GetSection(JwtOptions.SectionName)
                .Get<JwtOptions>()
                ?? throw new InvalidOperationException(
                    "JWT configuration is missing.");

            var keyBytes = Convert.FromBase64String(
                jwtOptions.SecretKey);

            if (keyBytes.Length < 32)
            {
                throw new InvalidOperationException(
                    "JWT SecretKey must contain at least 32 bytes.");
            }

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme =
                    JwtBearerDefaults.AuthenticationScheme;

                options.DefaultChallengeScheme =
                    JwtBearerDefaults.AuthenticationScheme;

                options.DefaultForbidScheme =
                    JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;

                options.RequireHttpsMetadata = true;

                options.SaveToken = false;

                options.IncludeErrorDetails = false;

                options.TokenValidationParameters =
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true,

                        ValidIssuer = jwtOptions.Issuer,

                        ValidateAudience = true,

                        ValidAudience = jwtOptions.Audience,

                        ValidateLifetime = true,

                        ValidateIssuerSigningKey = true,

                        IssuerSigningKey =
                            new SymmetricSecurityKey(keyBytes),

                        RequireSignedTokens = true,

                        RequireExpirationTime = true,

                        ValidAlgorithms = new[]
                        {
                            SecurityAlgorithms.HmacSha256
                        },

                        ClockSkew = TimeSpan.FromSeconds(30),

                        NameClaimType =
                            JwtRegisteredClaimNames.Sub
                    };

                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = async context =>
                    {
                        var principal = context.Principal;

                        var personnelIdClaim = principal?
                            .FindFirst(
                                JwtRegisteredClaimNames.Sub)?
                            .Value;

                        var sessionIdClaim = principal?
                            .FindFirst(
                                CustomClaimTypes.SessionId)?
                            .Value;

                        if (!Guid.TryParse(
                                personnelIdClaim,
                                out var personnelId) ||
                            personnelId == Guid.Empty ||
                            !Guid.TryParse(
                                sessionIdClaim,
                                out var sessionId) ||
                            sessionId == Guid.Empty)
                        {
                            context.Fail(
                                "Invalid token identity.");

                            return;
                        }

                        var authService = context.HttpContext
                            .RequestServices
                            .GetRequiredService<IAuthService>();

                        var session =
                            await authService.ValidateSessionAsync(
                                personnelId,
                                sessionId);

                        if (!session.IsValid)
                        {
                            context.Fail(
                                "Invalid or expired session.");

                            return;
                        }

                        // Veritabanından gelen güncel bilgi.

                        context.HttpContext.Items[
                            CustomClaimTypes.MustChangePassword] =
                                session.MustChangePassword;
                    },

                    OnChallenge = async context =>
                    {
                        context.HandleResponse();

                        if (context.Response.HasStarted)
                            return;

                        context.Response.StatusCode =
                            StatusCodes.Status401Unauthorized;

                        context.Response.Headers[
                            "WWW-Authenticate"] = "Bearer";

                        context.Response.Headers[
                            "Cache-Control"] = "no-store";

                        var localizer = context.HttpContext.RequestServices
    .GetRequiredService<IStringLocalizer<ApiMessages>>();

                        var response = ApiResponse<object>.Fail(
                            localizer[ApiMessageKeys.Unauthorized].Value);

                        await context.Response.WriteAsJsonAsync(
                            response,
                            cancellationToken:
                                context.HttpContext.RequestAborted);
                    },

                    OnForbidden = async context =>
                    {
                        if (context.Response.HasStarted)
                            return;

                        context.Response.StatusCode =
                            StatusCodes.Status403Forbidden;

                        var localizer = context.HttpContext.RequestServices
    .GetRequiredService<IStringLocalizer<ApiMessages>>();

                        var response = ApiResponse<object>.Fail(
                            localizer[ApiMessageKeys.Forbidden].Value);

                        await context.Response.WriteAsJsonAsync(
                            response,
                            cancellationToken:
                                context.HttpContext.RequestAborted);
                    }
                };
            });

            services.AddAuthorization(options =>
            {
                var policy = new AuthorizationPolicyBuilder(
                        JwtBearerDefaults.AuthenticationScheme)
                    .RequireAuthenticatedUser()
                    .Build();

                options.DefaultPolicy = policy;

                options.FallbackPolicy = policy;
            });

            return services;
        }
    }
}