using Microsoft.EntityFrameworkCore;
using QAPortal_Backend.DataAccessLayer.Data;
using QAPortal_Backend.BusinessLogicLayer.Services;
using QAPortal_Backend.BusinessLogicLayer.Interfaces;
using QAPortal_Backend.DataAccessLayer.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using QAPortal_Backend.DataAccessLayer.Repositories;
using QAPortal_Backend.BusinessLogicLayer.Profiles;
using QAPortal_Backend.BusinessLogicLayer.Extensions;
using QAPortal_Backend.DataAccessLayer.Extensions;
using QAPortal_Backend.PresentationLayer.Middleware;
using WebPush;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpContextAccessor();


var jwtToken = builder.Configuration["AppSettings:Token"];

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                builder.Configuration.GetSection("AppSettings:Token").Value)),
            ValidateIssuer = false,
            ValidateAudience = false
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddDbContext<QAPortalDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")
    ));


builder.Services.AddAutoMapper(typeof(UserProfile), typeof(QuestionProfile), typeof(AnswerProfile));

builder.Services.AddBllServices();
builder.Services.AddDalRepositories();

builder.Services.AddHttpContextAccessor();


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = "ExternalCookie";
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;

})
.AddCookie("ExternalCookie", options =>
{
    options.Cookie.Name = "QAPortal.External";
    options.ExpireTimeSpan = TimeSpan.FromMinutes(5); 
})
.AddGoogle("Google", options =>
{
    options.ClientId = builder.Configuration["Authentication:Google:ClientId"];
    options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
    options.CallbackPath = "/signin-google";
});

var app = builder.Build();

// var vapidKeys = VapidHelper.GenerateVapidKeys();
// Console.WriteLine($"Public: {vapidKeys.PublicKey}");
// Console.WriteLine($"Private: {vapidKeys.PrivateKey}");

// Configure the HTTP request pipeline.v
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseHttpsRedirection();
app.UseCors("AllowFrontend"); 

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();