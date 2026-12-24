using Boutique.Data;
using Boutique.Models;
using Boutique.Repositories;
using Boutique.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using System.Globalization;
using Boutique.Mappings;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;



var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// 1. EF Core : quel contexte, quelle base, quelle adresse
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Identity : utieli5lisateurs (ApplicationUser), rôles (IdentityRole), stockés via EF Core
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();
// Où envoyer l'utilisateur s'il doit se connecter ou n'a pas le droit
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Compte/Login";
    options.AccessDeniedPath = "/Compte/AccesRefuse";
    options.LogoutPath = "/Compte/Logout";  
});

// Repository générique : pour n'importe quel T
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<ICategorieService, CategorieService>();
builder.Services.AddScoped<IImageService, ImageService>();
builder.Services.AddScoped<IProduitService, ProduitService>();
builder.Services.AddScoped<IUtilisateurService, UtilisateurService>();
builder.Services.AddScoped<IPanierService, PanierService>();
builder.Services.AddScoped<ICommandeService, CommandeService>();
// AutoMapper : trouve automatiquement tous les profils du projet
builder.Services.AddAutoMapper(config =>
{
    // config.LicenseKey = "...";   // facultatif : clé Community gratuite
}, typeof(CatalogueProfile));


// JWT : authentification de l'API (le site garde les cookies)
var cleJwt = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Clé Jwt:Key manquante (dotnet user-secrets).");

builder.Services.AddAuthentication().AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidIssuer = "Boutique",
        ValidAudience = "Boutique",
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(cleJwt))
    };
});


// Swagger : documentation et page de test de l'API
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Le Petit Souk – API",
        Version = "v1",
        Description = "Catalogue de la boutique, consultable en JSON."
    });

    // On ne documente que les routes qui commencent par /api
    options.DocInclusionPredicate((nomDoc, route) =>
        route.RelativePath?.StartsWith("api/") == true);
    // Affiche les commentaires /// du code dans Swagger
    var fichierXml = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, fichierXml));
    // Bouton "Authorize"
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Collez le token obtenu avec /api/auth/login"
    });
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});
builder.Services.AddScoped<ICatalogueApiService, CatalogueApiService>();
builder.Services.AddScoped<ICommandeApiService, CommandeApiService>();
builder.Services.AddScoped<IStatistiquesClientsService, StatistiquesClientsService>();
builder.Services.AddScoped<IStatistiquesVentesService, StatistiquesVentesService>();

var app = builder.Build();

// La page Swagger, seulement pendant le développement
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Le Petit Souk – API v1");
        options.DocumentTitle = "Le Petit Souk – API";
    });
}

// Culture : français, mais avec le point comme séparateur décimal (25.50)
var culture = new CultureInfo("fr-FR");
culture.NumberFormat.NumberDecimalSeparator = ".";
culture.NumberFormat.CurrencyDecimalSeparator = ".";

app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(culture),
    SupportedCultures = new[] { culture },
    SupportedUICultures = new[] { culture }
});

// Créer les rôles et le compte admin au démarrage
using (var scope = app.Services.CreateScope())
{
    await DbInitializer.InitialiserAsync(scope.ServiceProvider);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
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
