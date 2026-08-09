using HostelManagementSystem.Data;
using HostelManagementSystem.Models;
using HostelManagementSystem.Services;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// =====================================
// MVC
// =====================================

builder.Services.AddControllersWithViews();


// =====================================
// SESSION
// =====================================

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(12);

    options.Cookie.HttpOnly = true;

    options.Cookie.IsEssential = true;
});


// =====================================
// EMAIL SERVICE
// =====================================

builder.Services.AddScoped<EmailService>();


// =====================================
// PAYMENT REMINDER SERVICE
// =====================================

builder.Services.AddHostedService<PaymentReminderService>();


// =====================================
// DATABASE
// =====================================

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    );
});


// =====================================
// IDENTITY
// =====================================

builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        // Password settings

        options.Password.RequireDigit = true;

        options.Password.RequireUppercase = true;

        options.Password.RequireLowercase = true;

        options.Password.RequireNonAlphanumeric = false;

        options.Password.RequiredLength = 8;


        // User settings

        options.User.RequireUniqueEmail = true;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();


// =====================================
// APPLICATION COOKIE
// =====================================

builder.Services.ConfigureApplicationCookie(options =>
{
    // If a user is not logged in,
    // redirect to Owner Login

    options.LoginPath = "/Owner/Login";


    // If user does not have permission

    options.AccessDeniedPath = "/Owner/AccessDenied";


    // Cookie expiration

    options.ExpireTimeSpan = TimeSpan.FromDays(7);


    // Renew cookie when user is active

    options.SlidingExpiration = true;
});


// =====================================
// BUILD APPLICATION
// =====================================

var app = builder.Build();


// =====================================
// CREATE ROLES + SUPER ADMIN
// =====================================

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;


    // =====================================
    // ROLE MANAGER
    // =====================================

    var roleManager =
        services.GetRequiredService<RoleManager<IdentityRole>>();


    // =====================================
    // USER MANAGER
    // =====================================

    var userManager =
        services.GetRequiredService<UserManager<ApplicationUser>>();


    // =====================================
    // CREATE ROLES
    // =====================================

    string[] roles =
    {
        "SuperAdmin",
        "Owner",
        "Resident"
    };


    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(
                new IdentityRole(role)
            );
        }
    }


    // =====================================
    // CREATE SUPER ADMIN
    // =====================================

    string adminEmail = "admin@hostelhub.com";

    string adminPassword = "Admin@1234";


    var admin =
        await userManager.FindByEmailAsync(adminEmail);


    // =====================================
    // IF ADMIN DOES NOT EXIST
    // =====================================

    if (admin == null)
    {
        admin = new ApplicationUser
        {
            UserName = adminEmail,

            Email = adminEmail,

            FullName = "Super Admin",

            EmailConfirmed = true,

            IsActive = true,

            CreatedDate = DateTime.Now
        };


        var result =
            await userManager.CreateAsync(
                admin,
                adminPassword
            );


        // =====================================
        // CREATE ADMIN ROLE
        // =====================================

        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(
                admin,
                "SuperAdmin"
            );
        }
        else
        {
            // Display errors in console
            foreach (var error in result.Errors)
            {
                Console.WriteLine(
                    $"Admin creation error: {error.Description}"
                );
            }
        }
    }
    else
    {
        // =====================================
        // MAKE SURE ADMIN HAS SUPERADMIN ROLE
        // =====================================

        if (!await userManager.IsInRoleAsync(
                admin,
                "SuperAdmin"))
        {
            await userManager.AddToRoleAsync(
                admin,
                "SuperAdmin"
            );
        }
    }
}


// =====================================
// ERROR HANDLING
// =====================================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");

    app.UseHsts();
}


// =====================================
// HTTPS
// =====================================

app.UseHttpsRedirection();


// =====================================
// STATIC FILES
// =====================================

app.UseStaticFiles();


// =====================================
// ROUTING
// =====================================

app.UseRouting();


// =====================================
// SESSION
// =====================================

app.UseSession();


// =====================================
// AUTHENTICATION
// =====================================

app.UseAuthentication();


// =====================================
// AUTHORIZATION
// =====================================

app.UseAuthorization();


// =====================================
// DEFAULT ROUTE
// =====================================

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);


// =====================================
// RUN APPLICATION
// =====================================

app.Run();