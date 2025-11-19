using System.Text;
using Desktop.boredom.api.db;
using Desktop.boredom.api.Helper;
using Desktop.boredom.api.Interfaces;
using Desktop.boredom.api.Repositories;
using Desktop.boredom.api.Services;
using Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
        options.LoginPath = "/auth/login";      // where to redirect if not logged in
        options.LogoutPath = "/auth/logout";    // optional
        options.AccessDeniedPath = "/auth/denied";
        options.ExpireTimeSpan = TimeSpan.FromHours(1);
        options.SlidingExpiration = true;
        options.Cookie.SameSite = SameSiteMode.None; // required for cross-site
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // must use HTTPS in prod
        options.Cookie.HttpOnly = true;
    });
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();  
    });
});

builder.Services.AddAuthorization();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IFolderRepository, FolderRepository>();
builder.Services.AddScoped<IIMageRepository, ImageRepository>();
builder.Services.AddScoped<EmailService>();
builder.Services.AddScoped<ImageHelper>();

builder.Services.AddDbContext<DataContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

var app = builder.Build();

app.UseCors("AllowFrontend");  

app.UseAuthentication();
app.UseAuthorization();
app.UseStaticFiles();

app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI();
    app.UseSwagger();
}


app.UseHttpsRedirection();

app.Run();
