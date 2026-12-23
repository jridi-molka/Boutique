namespace Boutique.Services;

public enum ResultatSuppression
{
    Supprime,      // → 204 No Content
    Introuvable,   // → 404 Not Found
    DejaCommande   // → 409 Conflict
}