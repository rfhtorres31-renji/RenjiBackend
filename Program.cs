using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Threading.Channels;
using renjibackend.Data;
using renjibackend.Interfaces;
using renjibackend.Services;
using renjibackend.Utility;
using System.Text;
using renjibackend.Repositories;


var builder = WebApplication.CreateBuilder(args); // imports web app framework


// Security Middlewares Setup
// CORS setup
builder.Services.AddCors(options =>
{

    options.AddPolicy(name: "ClientPolicy",
                      policy =>
                      {
                          policy.WithOrigins("http://localhost:4200").
                                 WithHeaders("Content-Type", "Authorization", "Accept").
                                 WithMethods("GET", "POST", "PUT", "DELETE").
                                 AllowCredentials();
                      });
});

// ==============================  Dependency Injections  =============================== //

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = null;
}); // Enables attribute based controllers also the body parsing for API Controllers

builder.Services.AddDbContext<IrsdbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
           .EnableSensitiveDataLogging()
           .LogTo(Console.WriteLine, LogLevel.Information));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:SecretKey"])
            ),
            ValidateIssuer = false,
            ValidateAudience = false,

            ValidateLifetime = true,           // make sure token expiration is checked
            ClockSkew = TimeSpan.Zero          // remove the default 5 min grace period
        };
    });

builder.Services.AddHttpClient<IEmbeddingService, EmbeddingClient>((serviceProvider, client) =>
{
    var config = serviceProvider.GetRequiredService<IConfiguration>();
    var baseUrl = config["Ollama:BaseUrl"] ?? "http://localhost:11434";
    client.BaseAddress = new Uri(baseUrl);
});


// For User Authentication
builder.Services.AddScoped<IAuthenticationRepo, SQLServerAuthenticationRepository>();
builder.Services.AddScoped<IUserAuthentication, Authentication>();

// For Token Generations
builder.Services.AddScoped<IPasswordHashing, PasswordHashing>();
builder.Services.AddScoped<ITokenGenerator, TokenGenerator>();

// For Database Transactions
builder.Services.AddScoped<ITransaction, Transaction>();

// For Caching
builder.Services.AddScoped<ICacheRepo, SQLServerCachingRepository>();
builder.Services.AddScoped<ICacheIncidentReports, Caching>();
builder.Services.AddScoped<ICacheActionPlan, Caching>();




builder.Services.AddScoped<ReferencePlansService>();
builder.Services.AddScoped<EmbeddingClient>();
builder.Services.AddScoped<TokenGenerator>();




builder.Services.AddSingleton(Channel.CreateUnbounded<int>());
builder.Services.AddScoped<LlmClient>();
builder.Services.AddHostedService<AIPromptWorker>();
builder.Services.AddScoped<Caching>();
builder.Services.AddMemoryCache();



var app = builder.Build();


// middleware execution
app.UseRouting(); // Enables routing system
app.UseHttpsRedirection(); // Use of more secure encrypted connection
app.UseCors("ClientPolicy"); // Check the validy of origin URL
app.UseAuthentication(); // JWT Token retrieval and verification (Checks who they are)
app.UseAuthorization(); // Checking of Roles (Checks what they can do)
app.MapControllers(); // This binds the routes to the API controllers. Without this, controllers wont handle any API Requests.
app.MapGet("/", () => "Server 5101 is running...");
app.Run();


