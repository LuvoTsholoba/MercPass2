using Microsoft.SqlServer.Server;
using MercPass2.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<MyWebsiteData>(options =>
options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));//Registering the Sqlite

builder.Services.AddIdentity<IdentityUser,IdentityRole>().AddEntityFrameworkStores<MyWebsiteData>().AddDefaultTokenProviders();//Registering the Identity



var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

    foreach (var role in new[] { "Merchandiser", "Manager" })
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));


        }

    var managerEmail = builder.Configuration["Seed:ManagerEmail"];
    var managerPassword = builder.Configuration["Seed:ManagerPassword"];


    if(managerPassword != null && await userManager.FindByEmailAsync(managerEmail) == null)
    {
        var manager = new IdentityUser { UserName = managerEmail, Email = managerEmail, EmailConfirmed = true };
        await userManager.CreateAsync(manager, managerPassword);
        await userManager.AddToRoleAsync(manager, "Manager");
    }



}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
