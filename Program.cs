using Microsoft.EntityFrameworkCore;
using PKCatalog.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<PKContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("PKContext")));

var app = builder.Build();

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
    pattern: "{controller=PKClass}/{action=Index}/{id?}");

app.Run();




