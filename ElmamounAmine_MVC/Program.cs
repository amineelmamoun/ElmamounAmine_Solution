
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

// 4. Création des rôles et attribution du rôle Admin
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

    // Création des rôles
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

    // Attribution du rôle Admin au compte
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

        // Vérification des rôles du compte
        var userRoles = await userManager.GetRolesAsync(adminUser);
        Console.WriteLine("ROLES = " + string.Join(", ", userRoles));

        Console.WriteLine("Compte : " + adminEmail);
        Console.WriteLine("Rôles : " + string.Join(", ", userRoles));
    }
    else
    {
        Console.WriteLine("Utilisateur Admin introuvable : " + adminEmail);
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
