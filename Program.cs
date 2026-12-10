using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using MOBILIA.Data;
using MOBILIA.Models;
using MOBILIA.Services;

var builder = WebApplication.CreateBuilder(args);

// --- Base de données ---
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// --- Identity (inscription / connexion) avec notre classe ApplicationUser ---
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;   // pas de confirmation par e-mail
        // Règles de mot de passe allégées pour faciliter les tests et la démo
        options.Password.RequiredLength = 6;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
    })
    .AddRoles<IdentityRole>()                       // active les rôles (Admin)
    .AddEntityFrameworkStores<ApplicationDbContext>();

// --- Nos services (la logique du site) ---
builder.Services.AddScoped<IProduitService, ProduitService>();
builder.Services.AddScoped<IPanierService, PanierService>();
builder.Services.AddScoped<ICommandeService, CommandeService>();
// Innovation: le conseiller. Pour passer à une version IA, remplacer ConseillerRegleService
// par une autre classe qui implémente IConseillerService (voir Services/IConseillerService.cs).
builder.Services.AddScoped<IConseillerService, ConseillerRegleService>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Au démarrage: crée la base et les tables si besoin (Migrate), puis ajoute les données de départ (Seed).
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();
    DbSeeder.Seed(db);
    await AdminSeeder.SeedAsync(scope.ServiceProvider);   // crée le rôle Admin et le compte administrateur
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

// Indique au serveur le type des fichiers 3D (.glb) utilisés par la vue 3D / réalité augmentée
var typesDeFichiers = new FileExtensionContentTypeProvider();
typesDeFichiers.Mappings[".glb"] = "model/gltf-binary";
app.UseStaticFiles(new StaticFileOptions { ContentTypeProvider = typesDeFichiers });

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

// Zone d'administration: /Admin/Produits, /Admin/Commandes...
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.Run();
