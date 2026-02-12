using FileChangeDetector.Core.Extensions;
using FileChangeDetector.Storage.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Register Core layer services (Business Logic)
builder.Services.AddCoreServices();

// Register Storage layer services (Data Persistence)
builder.Services.AddStorageServices();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=FileAnalyzer}/{action=Index}/{id?}");

app.Run();
