using StockAppNetCore.ServiceContracts;
using StockAppNetCore.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IFinHubService,FinHubService>();

// Adding HttpClient for external API calls

builder.Services.AddHttpClient();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.MapControllers();


app.Run();
