using DotNetEnv;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using NewsPortal.Infrastructure;
using NewsPortal.Infrastructure.Repositories.NewsRepository;
using NewsPortal.Infrastructure.Repositories.UserRepository;
using NewsPortal.Web;
using NewsPortal.Web.Configuration;
using NewsPortal.Web.Services.FileService;
using System.Globalization;

Env.Load(Path.Combine(Directory.GetCurrentDirectory(), ".env"));

var host = Environment.GetEnvironmentVariable("PG_HOST");
var port = Environment.GetEnvironmentVariable("PG_PORT");
var user = Environment.GetEnvironmentVariable("PG_USER");
var password = Environment.GetEnvironmentVariable("PG_PASSWORD");
var database = Environment.GetEnvironmentVariable("PG_DATABASE");
var connectionString = $"Host={host};Port={port};Username={user};Password={password};Database={database}";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

builder.Services
    .AddControllersWithViews()
    .AddViewLocalization()
    .AddDataAnnotationsLocalization(options =>
    {
        options.DataAnnotationLocalizerProvider = (type, factory) =>
            factory.Create(typeof(SharedResource));
    });

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<INewsRepository, NewsRepository>();
builder.Services.Configure<FileServiceOptions>(builder.Configuration.GetSection("FileService"));
builder.Services.AddScoped<IFileService, FileService>();
builder.Services.Configure<NewsSettings>(
    builder.Configuration.GetSection("NewsSettings"));


builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var supportedCultures = new[]
    {
        new CultureInfo("ru"),
        new CultureInfo("en")
    };

    options.DefaultRequestCulture = new RequestCulture("ru"); 
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
});
builder.Services.AddAuthentication("AdminCookie")
    .AddCookie("AdminCookie", options =>
    {
        options.LoginPath = "/Account/Login"; 
        options.AccessDeniedPath = "/Account/AccessDenied";
    });

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.Migrate();
    await DbInitializer.Seed(context);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

var locOptions = app.Services.GetRequiredService<IOptions<RequestLocalizationOptions>>().Value;
app.UseRequestLocalization(locOptions);

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();