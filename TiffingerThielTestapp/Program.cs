using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TiffingerThielTestapp.Components;
using TiffingerThielTestapp.Database;
using TiffingerThielTestapp.Domain;
using TiffingerThielTestapp.Services;

var builder = WebApplication.CreateBuilder(args);

string apiUrl = builder.Configuration["ApiToCall"] ?? throw new InvalidOperationException("ApiToCall is missing in configuration");
int productsLimit = int.TryParse(builder.Configuration["ProductsLimit"], out var limit) ? limit : 10;

// Dependency injection
builder.Services.AddSingleton<IDataService>(sp => new DataService(apiUrl, productsLimit));
builder.Services.AddScoped<IProductPersistenceService, ProductPersistenceService>();
builder.Services.AddScoped<IProductRetrievalService, ProductRetrievalService>();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddDbContext<ProductDbContext>(options =>
    options.UseSqlite("Data Source=products.db"));


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var myService = scope.ServiceProvider.GetRequiredService<IDataService>();
    var myDbService = scope.ServiceProvider.GetRequiredService<IProductPersistenceService>();
    var myRetrievalService = scope.ServiceProvider.GetRequiredService<IProductRetrievalService>();

    List<ProductDto> products = await myService.GetProductsAsync();
    await myDbService.SaveProductsAsync(products);
    List<ProductDto> retrievedProducts = await myRetrievalService.GetAllProductsAsync();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
