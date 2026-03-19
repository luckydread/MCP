using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using McpServer.Tools;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using ModelContextProtocol.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// JWT settings
var jwtSection = builder.Configuration.GetSection("Jwt");
var secretKey = jwtSection["SecretKey"]!;
var issuer = jwtSection["Issuer"]!;
var audience = jwtSection["Audience"]!;
var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));

// Allowed OAuth2 clients
var allowedClients = builder.Configuration
    .GetSection("OAuthClients")
    .Get<List<OAuthClient>>() ?? [];

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = issuer,
            ValidAudience = audience,
            IssuerSigningKey = signingKey
        };
    });

builder.Services.AddAuthorization();

builder.Services
    .AddMcpServer()
    .WithHttpTransport()
    .WithTools<ExampleTool>()
    .WithTools<ApiAdvisorTool>();

var app = builder.Build();

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

// OAuth2 token endpoint (client credentials grant)
app.MapPost("/oauth/token", (IFormCollection form) =>
{
    if (form["grant_type"] != "client_credentials")
        return Results.BadRequest(new { error = "unsupported_grant_type" });

    var clientId = form["client_id"].ToString();
    var clientSecret = form["client_secret"].ToString();

    var client = allowedClients.FirstOrDefault(c =>
        c.ClientId == clientId && c.ClientSecret == clientSecret);

    if (client is null)
        return Results.Unauthorized();

    var claims = new[] { new Claim("client_id", clientId) };
    var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
    var token = new JwtSecurityToken(
        issuer: issuer,
        audience: audience,
        claims: claims,
        expires: DateTime.UtcNow.AddHours(1),
        signingCredentials: credentials);

    return Results.Ok(new
    {
        access_token = new JwtSecurityTokenHandler().WriteToken(token),
        token_type = "Bearer",
        expires_in = 3600
    });
}).AllowAnonymous().DisableAntiforgery();

app.MapMcp().RequireAuthorization();

app.Run();

record OAuthClient(string ClientId, string ClientSecret);
