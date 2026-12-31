
using ElmamounAmine_MVC.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Configuration de la base de données
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// 2. Configuration ASP.NET Identity avec les rôles
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = true;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();

// 3. Configuration MVC
builder.Services.AddControllersWithViews();

var app = builder.Build();

// 4. Création des rôles et attribution des utilisateurs
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

    // Création des rôles Admin et User
    string[] roles = { "Admin", "User" };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            var result = await roleManager.CreateAsync(new IdentityRole(role));

            if (!result.Succeeded)
            {
                Console.WriteLine($"Erreur création rôle {role}: " +
                    string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }
    }

    // Attribution du rôle Admin
    var adminEmail = "amine@gmail.com";

    var adminUser = await userManager.FindByEmailAsync(adminEmail);

    if (adminUser != null)
    {
        if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
        {
            var result = await userManager.AddToRoleAsync(adminUser, "Admin");

            if (!result.Succeeded)
            {
                Console.WriteLine("Erreur attribution Admin: " +
                    string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }

        var adminRoles = await userManager.GetRolesAsync(adminUser);

        Console.WriteLine("ADMIN COMPTE : " + adminEmail);
        Console.WriteLine("ADMIN ROLES : " + string.Join(", ", adminRoles));
    }
    else
    {
        Console.WriteLine("Utilisateur Admin introuvable : " + adminEmail);
    }

    // Attribution du rôle User
    var userEmail = "SAID@GMAIL.COM";

    var normalUser = await userManager.FindByEmailAsync(userEmail);

    if (normalUser != null)
    {
        if (!await userManager.IsInRoleAsync(normalUser, "User"))
        {
            var result = await userManager.AddToRoleAsync(normalUser, "User");

            if (!result.Succeeded)
            {
                Console.WriteLine("Erreur attribution User: " +
                    string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }

        var normalUserRoles = await userManager.GetRolesAsync(normalUser);

        Console.WriteLine("USER COMPTE : " + userEmail);
        Console.WriteLine("USER ROLES : " + string.Join(", ", normalUserRoles));
    }
    else
    {
        Console.WriteLine("Utilisateur User introuvable : " + userEmail);
    }
}

// 5. Configuration du pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// 6. Authentification et autorisation
app.UseAuthentication();
app.UseAuthorization();

// 7. Fichiers statiques
app.MapStaticAssets();

// 8. Routes MVC
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// 9. Routes Identity
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
