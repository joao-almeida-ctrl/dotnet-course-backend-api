using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using MinimalApi.Middleware;
using MinimalApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddSingleton<IUserService, UserService>();
builder.Services.AddScoped<RequestValidationFilter>();

var issuer = GetRequiredSetting(builder.Configuration, "Authentication:Jwt:Issuer");
var audience = GetRequiredSetting(builder.Configuration, "Authentication:Jwt:Audience");
var signingKey = GetRequiredSetting(builder.Configuration, "Authentication:Jwt:SigningKey");
var signingKeyBytes = Encoding.UTF8.GetBytes(signingKey);

if (signingKeyBytes.Length < 32)
{
    throw new InvalidOperationException(
        "Authentication:Jwt:SigningKey must contain at least 32 UTF-8 bytes.");
}

if (builder.Environment.IsDevelopment())
{
    var developmentSettings = new ConfigurationBuilder()
        .SetBasePath(builder.Environment.ContentRootPath)
        .AddJsonFile("appsettings.Development.json", optional: false)
        .Build();
    var mockEmail = GetRequiredSetting(developmentSettings, "Authentication:MockUser:Email");
    var mockPassword = GetRequiredSetting(developmentSettings, "Authentication:MockUser:Password");

    builder.Services.AddSingleton<IMockAuthenticationService>(
        new MockAuthenticationService(mockEmail, mockPassword, issuer, audience, signingKeyBytes));
}

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.IncludeErrorDetails = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = issuer,
            ValidateAudience = true,
            ValidAudience = audience,
            ValidateLifetime = true,
            RequireExpirationTime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(signingKeyBytes),
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            ClockSkew = TimeSpan.FromMinutes(1)
        };
        options.Events = new JwtBearerEvents
        {
            OnChallenge = async context =>
            {
                context.HandleResponse();
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json";
                context.Response.Headers["WWW-Authenticate"] = "Bearer";
                await context.Response.WriteAsJsonAsync(
                    new ApiErrorResponse("Unauthorized."),
                    context.HttpContext.RequestAborted);
            }
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    app.MapAuthEndpoints();
}

app.UseExceptionHandler();
app.UseAuthentication();
app.UseMiddleware<AuditLoggingMiddleware>();
app.UseHttpsRedirection();
app.UseStatusCodePages(async statusContext =>
{
    var response = statusContext.HttpContext.Response;
    await response.WriteAsJsonAsync(
        new ApiErrorResponse(ApiErrorResponse.MessageForStatusCode(response.StatusCode)),
        statusContext.HttpContext.RequestAborted);
});
app.UseAuthorization();

app.MapUserEndpoints();

app.Run();

static string GetRequiredSetting(IConfiguration configuration, string key) =>
    !string.IsNullOrWhiteSpace(configuration[key])
        ? configuration[key]!
        : throw new InvalidOperationException(
            $"Missing required configuration '{key}'. Set it in appsettings.Development.json, .NET User Secrets, or environment configuration.");