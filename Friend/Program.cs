using System.Text;
using Friend.Data;
using Friend.Interface;
using Friend.Middleware;
using Friend.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
// builder.Services.AddEndpointsApiExplorer();
// builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SocialMediaConnection")));

builder.Services.AddCors();

builder.Services.AddScoped<ITokenService, TokenService>(); // Register the TokenService with the dependency injection container as a scoped service so that it can be injected into controllers and other services as needed.
builder.Services.AddScoped<IMemberRepository, MemberRepository>();
// Scoped lifetime is appropriate for services that need to maintain state within a single request but should not persist beyond that request. This is the default lifetime for services in ASP.NET Core. It means that a new instance of the service will be created for each request.

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options => // Configure the JWT bearer authentication options. This will specify how the JWT token should be validated and used for authentication.
        {
            var TokenKey = builder.Configuration["TokenKey"] // Get the secret key used to sign the JWT tokens from the configuration file. This key is used to validate the token's signature and ensure that it has not been tampered with.
                ?? throw new InvalidOperationException("TokenKey is not configured."); // If the TokenKey is not found in the configuration, throw an exception to indicate that the application cannot start without it. This is a safeguard to ensure that the application does not start with an invalid or missing key.
            options.TokenValidationParameters = new TokenValidationParameters // Create a new instance of the TokenValidationParameters class to specify the validation parameters for the JWT token.
            {
                ValidateIssuerSigningKey = true, // Enable validation of the token's signing key to ensure that it is valid and has not been tampered with. This is a critical security measure to prevent unauthorized access to the API.
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(TokenKey)), // Set the signing key to the secret key obtained from the configuration file. This key is used to validate the token's signature.
                ValidateIssuer = false, // Disable validation of the token's issuer. This means that the token can be issued by any trusted authority and does not need to match a specific issuer. This is useful for applications that use multiple issuers or want to allow tokens issued by different authorities.
                ValidateAudience = false // Disable validation of the token's audience. This means that the token can be used by any audience and does not need to match a specific audience. This is useful for applications that want to allow tokens to be used by multiple audiences or do not require strict audience validation.
            };
        });
        
var app = builder.Build();

// Configure the HTTP request pipeline.
// if (app.Environment.IsDevelopment())
// {
//     app.UseSwagger();
//     app.UseSwaggerUI();
// }

// app.UseHttpsRedirection();

// app.UseAuthorization();
app.UseMiddleware<ExceptionMiddleware>();
app.UseCors(policy =>
    policy.AllowAnyHeader()
          .AllowAnyMethod()
          .WithOrigins("http://localhost:4200", "https://localhost:4200")); // Replace with your Angular app's URL

app.UseAuthentication();
app.UseAuthorization();


app.MapControllers();

using var scope = app.Services.CreateScope();
var services = scope.ServiceProvider;

try
{
    var context = services.GetRequiredService<AppDbContext>();
    await context.Database.MigrateAsync(); // Apply any pending migrations to the database. This will ensure that the database schema is up-to-date with the latest changes in the application code.
    await Seed.SeedUsers(context); // Seed the database with initial user data. This will create some default users in the database that can be used for testing and development purposes.
}
catch (Exception ex)
{
    var logger = services.GetRequiredService<ILogger<Program>>();
    logger.LogError(ex, "An error occurred during migration");
}

app.Run();
