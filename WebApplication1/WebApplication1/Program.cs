using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using WebApplication1;
using WebApplication1.Authentication;
using WebApplication1.Authorization;
using WebApplication1.Data;
using WebApplication1.Filters;

using WebApplication1.MiddleWare;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers( Options => 
{ 
    Options.Filters.Add<LogActivityFilter>(); 
    Options.Filters.Add<PermissionBasedAuthorizationFilter>();
});


// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("Constr"));
    options.LogTo(Console.WriteLine, Microsoft.Extensions.Logging.LogLevel.Information);

});

//  Add JWT Config Here:
var jwtOptions=builder.Configuration.GetSection("Jwt").Get<JwtOptions>();

builder.Services.AddSingleton(jwtOptions);

builder.Services.AddAuthentication()
.AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, Options => 
{
    Options.TokenValidationParameters = new TokenValidationParameters
    {
         ValidateIssuer = true,
         ValidIssuer=jwtOptions.Issuer,
         ValidateAudience = true,
         ValidAudience=jwtOptions.Audience,
         ValidateIssuerSigningKey = true,
          IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(jwtOptions.SigningKey)),
           ValidateLifetime = true,
           ClockSkew=TimeSpan.Zero
          


    };

});
  
    
    //.AddScheme<AuthenticationSchemeOptions,BasicAuthenticationHandler>("Basic", null);


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseMiddleware<RateLimitingMiddleware>();
app.UseMiddleware<ProfilingMiddleware>();
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.UseStaticFiles();
app.MapControllers();

app.Run();
