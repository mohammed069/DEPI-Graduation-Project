using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MissingPersons.BLL;
using MissingPersons.DAL.Models;
using MissingPersons.MVC;
using MissingPersons.MVC.Helpers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<LostFoundContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<User, IdentityRole<int>>()
    .AddEntityFrameworkStores<LostFoundContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options => {
    options.LoginPath = "/Accounts/Login";
    options.AccessDeniedPath = "/Accounts/AccessDenied";
});

builder.Services.AddHttpContextAccessor();
builder.Services.AddBLL();
builder.Services.AddScoped<ImageUploader>();

var app = builder.Build();
using(var scope = app.Services.CreateScope()) {
    await DatabaseMigrator.MigratorAndSeedAsync(scope.ServiceProvider);
}

if(!app.Environment.IsDevelopment()) {
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();