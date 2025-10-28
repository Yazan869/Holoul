using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Holoul.Areas.Identity.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Identity.UI.Services;
using Holoul.Services;
using Holoul.Hubs;
using Holoul.Models;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("EDbContextConnection")
    ?? throw new InvalidOperationException("Connection string 'EDbContextConnection' not found.");

builder.Services.AddDbContext<EDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDefaultIdentity<HoloulUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<EDbContext>();

builder.Services.AddDbContext<HoloulContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
builder.Services.Configure<GeminiSettings>(builder.Configuration.GetSection("GeminiSettings"));
builder.Services.AddScoped<GeminiService>();

builder.Services.AddTransient<IEmailSender, SmtpEmailSender>();
builder.Services.AddHttpClient();

builder.Services.AddSignalR();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});


var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


app.MapRazorPages();

using (var scope = app.Services.CreateScope())
{
    var RoleManager =
        scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var roles = new[] { "Admin", "User" };
    foreach (var role in roles)
    {
        if (!await RoleManager.RoleExistsAsync(role))
            await RoleManager.CreateAsync(new IdentityRole(role));
    }
}

using (var scope = app.Services.CreateScope())
{
    var userManager =
        scope.ServiceProvider.GetRequiredService<UserManager<HoloulUser>>();
    string email = "AdminHoloul@Admin.com";
    string email1 = "TestHoloul@User.com";
    string password = "Test@1234";


    if (await userManager.FindByEmailAsync(email) == null)
    {

        var user = new HoloulUser();

        user.UserName = email;
        user.Email = email;
        user.EmailConfirmed = true;
        user.FirstName = "Admin";
        user.LastName = "User";
        await userManager.CreateAsync(user, password);

        await userManager.AddToRoleAsync(user, "Admin");

    }

    if (await userManager.FindByEmailAsync(email1) == null)
    {

        var user = new HoloulUser();

        user.UserName = email1;
        user.Email = email1;
        user.EmailConfirmed = true;
        user.FirstName = "User";
        user.LastName = "Test";
        await userManager.CreateAsync(user, password);

        await userManager.AddToRoleAsync(user, "User");

    }
}
// --- START OF NEW CODE ---
// This block seeds the Categories table if it is empty.
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<EDbContext>();
    if (!context.Categorys.Any())
    {
        context.Categorys.AddRange(
            new Category
            {
                CategoryName = "Energy Inefficiency",
                Description = "High utility bills and wasted resources due to outdated systems and poor insulation causing environmental impact.",
                CategoryImage = "/img/categories/energy.png" // IMPORTANT: You must create this image file
            },
            new Category
            {
                CategoryName = "Smart Device Integration",
                Description = "Difficulty connecting and managing multiple smart devices from different manufacturers in a cohesive ecosystem.",
                CategoryImage = "/img/categories/smart-home.png" // IMPORTANT: You must create this image file
            },
            new Category
            {
                CategoryName = "Home Security",
                Description = "Concerns about protecting property and loved ones with reliable, accessible, and intelligent monitoring systems.",
                CategoryImage = "/img/categories/security.png" // IMPORTANT: You must create this image file
            },
            new Category
            {
                CategoryName = "Indoor Air Quality",
                Description = "Allergens, pollutants, and humidity issues affecting health and comfort of household members year-round.",
                CategoryImage = "/img/categories/air-quality.png" // IMPORTANT: You must create this image file
            },
            new Category
            {
                CategoryName = "Water Management",
                Description = "Detecting leaks, monitoring usage, and ensuring clean water supply efficiently throughout the home.",
                CategoryImage = "/img/categories/water.png" // IMPORTANT: You must create this image file
            },
            new Category
            {
                CategoryName = "Maintenance Scheduling",
                Description = "Keeping track of regular home maintenance tasks and anticipating repairs before they become emergencies.",
                CategoryImage = "/img/categories/maintenance.png" // IMPORTANT: You must create this image file
            }
        );
        await context.SaveChangesAsync();
    }
}
// --- END OF NEW CODE ---
app.MapHub<SolutionHub>("/solutionHub");

app.Run();

public class GeminiSettings
{
    public string? ApiKey { get; set; }
}