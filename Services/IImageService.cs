namespace Boutique.Services;

public interface IImageService
{
    string? Verifier(IFormFile fichier);
    Task<string> EnregistrerAsync(IFormFile fichier);
    void Supprimer(string? url);
}