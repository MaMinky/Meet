using Meet.Data;
using Meet.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Meet.Models;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

// ----------------------------------------------------
// 1. Cấu hình Dịch vụ (Services)
// ----------------------------------------------------

var connectionString = builder.Configuration.GetConnectionString("MeetConnection");
builder.Services.AddDbContext<MeetDbContext>(options =>
    options.UseSqlServer(connectionString ?? throw new InvalidOperationException("Connection string 'MeetConnection' not found.")));

builder.Services.AddScoped<ITokenService, TokenService>();

// Thêm CORS để Front-end độc lập có thể gọi API (rất quan trọng)
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Cấu hình JWT Authentication
var jwtKey = builder.Configuration["Jwt:Key"] ??
             throw new InvalidOperationException("JWT:Key not configured in appsettings.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ValidateLifetime = true,
        };
    });


// ----------------------------------------------------
// 2. Cấu hình Pipeline (Middleware) - THỨ TỰ RẤT QUAN TRỌNG
// ----------------------------------------------------

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseStaticFiles();

app.UseCors();

app.UseAuthentication();
app.UseAuthorization();


app.MapControllers();


app.UseEndpoints(endpoints =>
{
    endpoints.MapFallbackToFile("login.html");
});


app.Run();