using HostelManagementSystem.Data;
using HostelManagementSystem.Models;
using HostelManagementSystem.Services;
<<<<<<< HEAD

=======
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// =====================================
// MVC
// =====================================

builder.Services.AddControllersWithViews();

<<<<<<< HEAD

=======
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
// =====================================
// SESSION
// =====================================

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(12);
<<<<<<< HEAD

    options.Cookie.HttpOnly = true;

    options.Cookie.IsEssential = true;
});


=======
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
// =====================================
// EMAIL SERVICE
// =====================================

builder.Services.AddScoped<EmailService>();

<<<<<<< HEAD

=======
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
// =====================================
// PAYMENT REMINDER SERVICE
// =====================================

builder.Services.AddHostedService<PaymentReminderService>();

<<<<<<< HEAD

=======
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
// =====================================
// DATABASE
// =====================================

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(
<<<<<<< HEAD
        builder.Configuration.GetConnectionString("DefaultConnection")
    );
});


=======
        builder.Configuration.GetConnectionString("DefaultConnection"));
});

>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
// =====================================
// IDENTITY
// =====================================

<<<<<<< HEAD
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
=======
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 8;

    options.User.RequireUniqueEmail = true;

})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// =====================================
// COOKIE
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
// =====================================

builder.Services.ConfigureApplicationCookie(options =>
{
<<<<<<< HEAD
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
=======
    options.LoginPath = "/Owner/Login";
    options.AccessDeniedPath = "/Owner/AccessDenied";
    options.LogoutPath = "/Owner/Logout";

    options.ExpireTimeSpan = TimeSpan.FromDays(7);
    options.SlidingExpiration = true;
});

var app = builder.Build();

// =====================================
// CREATE ROLES
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
// =====================================

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

<<<<<<< HEAD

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

=======
    var roleManager =
        services.GetRequiredService<RoleManager<IdentityRole>>();

    var userManager =
        services.GetRequiredService<UserManager<ApplicationUser>>();

>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
    string[] roles =
    {
        "SuperAdmin",
        "Owner",
        "Resident"
    };

<<<<<<< HEAD

=======
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
<<<<<<< HEAD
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
=======
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    string adminEmail = "admin@hostelhub.com";
    string adminPassword = "Admin@123";

    var admin = await userManager.FindByEmailAsync(adminEmail);
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a

    if (admin == null)
    {
        admin = new ApplicationUser
        {
            UserName = adminEmail,
<<<<<<< HEAD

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
=======
            Email = adminEmail,
            FullName = "Super Admin",
            EmailConfirmed = true,
            IsActive = true,
            CreatedDate = DateTime.Now
        };

        var result =
            await userManager.CreateAsync(admin, adminPassword);

        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(admin, "SuperAdmin");
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
        }
    }
}

<<<<<<< HEAD

// =====================================
// ERROR HANDLING
=======
// =====================================
// MIDDLEWARE
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
// =====================================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
<<<<<<< HEAD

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
=======
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthentication();

app.UseAuthorization();

// =====================================
// ROUTES
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a
// =====================================

app.MapControllerRoute(
    name: "default",
<<<<<<< HEAD
    pattern: "{controller=Home}/{action=Index}/{id?}"
);


// =====================================
// RUN APPLICATION
// =====================================
=======
    pattern: "{controller=Home}/{action=Index}/{id?}");
>>>>>>> 01771fcd4972bcbe2973385ff38845f65265d46a

app.Run();