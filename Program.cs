using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using RailwayDepot.Data;
using System.Globalization;
using System.Net.Http.Headers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Регистрация HttpClient и DepotApiService
builder.Services.AddHttpClient<DepotApiService>();

// Register DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register fake repository
builder.Services.AddTransient<ITrackRepository, FakeDepotRepository>();

// Локализация
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture("ru-RU");
    options.SupportedCultures = [new("ru-RU")];
    options.SupportedUICultures = [new("ru-RU")];
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// .NET 9: MapStaticAssets для оптимизированной раздачи статики (gzip, fingerprinting, caching)
app.MapStaticAssets();

app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Depot}/{action=Index}/{id?}");

app.Run();
