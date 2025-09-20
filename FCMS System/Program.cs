using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using FCMS_System.Data;
using FCMS_System.Areas.Identity.Data;
var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("FCMSConn") ?? throw new InvalidOperationException("Connection string 'FCMSConn' not found.");

builder.Services.AddDbContext<FCMSDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddDbContext<FCMS_SystemIdentityContext>(options => options.UseSqlServer(connectionString));


builder.Services.AddDefaultIdentity<FCMSUser>(options => options.SignIn.RequireConfirmedAccount = true).AddEntityFrameworkStores<FCMS_SystemIdentityContext>();

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
