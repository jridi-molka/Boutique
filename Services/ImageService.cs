namespace Boutique.Services;

public class ImageService : IImageService
{
    private const string Dossier = "images/produits";
    private const long TailleMax = 2 * 1024 * 1024; // 2 Mo
    private static readonly string[] ExtensionsAutorisees = { ".jpg", ".jpeg", ".png", ".webp" };

    private readonly IWebHostEnvironment _env;

    public ImageService(IWebHostEnvironment env)
    {
        _env = env;
    }

    public string? Verifier(IFormFile fichier)
    {
        if (fichier.Length == 0)
            return "Le fichier est vide.";

        if (fichier.Length > TailleMax)
            return "La photo ne doit pas dépasser 2 Mo.";

        var extension = Path.GetExtension(fichier.FileName).ToLowerInvariant();
        if (!ExtensionsAutorisees.Contains(extension))
            return "Formats acceptés : JPG, PNG ou WEBP.";

        return null; // tout va bien
    }

    public async Task<string> EnregistrerAsync(IFormFile fichier)
    {
        // Le dossier physique : ...\Boutique\wwwroot\images\produits
        var dossierPhysique = Path.Combine(_env.WebRootPath, Dossier);
        Directory.CreateDirectory(dossierPhysique);

        // Un nom unique, pour ne jamais écraser une autre photo
        var extension = Path.GetExtension(fichier.FileName).ToLowerInvariant();
        var nomFichier = $"{Guid.NewGuid()}{extension}";
        var cheminComplet = Path.Combine(dossierPhysique, nomFichier);

        await using var flux = new FileStream(cheminComplet, FileMode.Create);
        await fichier.CopyToAsync(flux);

        // L'adresse web, celle qu'on enregistre dans la base
        return $"/{Dossier}/{nomFichier}";
    }

    public void Supprimer(string? url)
    {
        // On ne supprime que nos propres photos de produits
        if (string.IsNullOrEmpty(url) || !url.StartsWith($"/{Dossier}/"))
            return;

        var cheminComplet = Path.Combine(_env.WebRootPath, url.TrimStart('/'));
        if (File.Exists(cheminComplet))
            File.Delete(cheminComplet);
    }
}