using Microsoft.AspNetCore.Identity;
using MOBILIA.Models;

namespace MOBILIA.Data;

// Crée au démarrage le rôle « Admin » et un compte administrateur (s'ils n'existent pas déjà).
// Compte par défaut: admin@mobilia.tn / Admin123   (à changer avant une vraie mise en ligne).
public static class AdminSeeder
{
    public const string RoleAdmin = "Admin";
    public const string AdminEmail = "admin@mobilia.tn";
    public const string AdminMotDePasse = "Admin123";

    public static async Task SeedAsync(IServiceProvider services)
    {
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        var utilisateurs = services.GetRequiredService<UserManager<ApplicationUser>>();

        if (!await roles.RoleExistsAsync(RoleAdmin))
        {
            await roles.CreateAsync(new IdentityRole(RoleAdmin));
        }

        var admin = await utilisateurs.FindByEmailAsync(AdminEmail);
        if (admin == null)
        {
            admin = new ApplicationUser
            {
                UserName = AdminEmail,
                Email = AdminEmail,
                EmailConfirmed = true,
                Prenom = "Admin",
                Nom = "MOBILIA"
            };
            var resultat = await utilisateurs.CreateAsync(admin, AdminMotDePasse);
            if (!resultat.Succeeded) return;
        }

        if (!await utilisateurs.IsInRoleAsync(admin, RoleAdmin))
        {
            await utilisateurs.AddToRoleAsync(admin, RoleAdmin);
        }
    }
}
