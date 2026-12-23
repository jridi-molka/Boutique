using AutoMapper;
using AutoMapper.QueryableExtensions;
using Boutique.Dtos;
using Boutique.Models;
using Boutique.Repositories;
using Boutique.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Boutique.Services;

public class CatalogueApiService : ICatalogueApiService
{
    private readonly IRepository<Produit> _produits;
    private readonly IRepository<Categorie> _categories;
    private readonly IMapper _mapper;

    public CatalogueApiService(IRepository<Produit> produits,
                               IRepository<Categorie> categories,
                               IMapper mapper)
    {
        _produits = produits;
        _categories = categories;
        _mapper = mapper;
    }

    // ---------- PRODUITS : LIRE ----------

    public async Task<PageDto<ProduitDto>> ListerProduitsAsync(CatalogueFiltre filtre, int parPage)
    {
        var requete = _produits.Query().Filtrer(filtre);

        var total = await requete.CountAsync();
        var totalPages = (int)Math.Ceiling(total / (double)parPage);
        var page = Math.Clamp(filtre.Page, 1, Math.Max(1, totalPages));

        var elements = await requete
            .Trier(filtre.Tri)
            .Skip((page - 1) * parPage)
            .Take(parPage)
            .ProjectTo<ProduitDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return new PageDto<ProduitDto>
        {
            Elements = elements,
            Page = page,
            ParPage = parPage,
            Total = total,
            TotalPages = totalPages
        };
    }

    public async Task<ProduitDto?> TrouverProduitAsync(int id)
    {
        return await _produits.Query()
            .Where(p => p.Id == id)
            .ProjectTo<ProduitDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
    }

    // ---------- PRODUITS : ÉCRIRE ----------

    public async Task<ProduitDto> CreerProduitAsync(ProduitEcritureDto dto)
    {
        var produit = _mapper.Map<Produit>(dto);
        produit.DateAjout = DateTime.Now;

        await _produits.AddAsync(produit);
        await _produits.SaveAsync();

        // On relit le produit créé pour renvoyer aussi le nom de sa catégorie
        return (await TrouverProduitAsync(produit.Id))!;
    }

    public async Task<bool> ModifierProduitAsync(int id, ProduitEcritureDto dto)
    {
        var produit = await _produits.GetByIdAsync(id);
        if (produit == null)
            return false;

        // Recopie les champs du DTO DANS le produit existant
        _mapper.Map(dto, produit);

        _produits.Update(produit);
        await _produits.SaveAsync();
        return true;
    }

    public async Task<ResultatSuppression> SupprimerProduitAsync(int id)
    {
        var produit = await _produits.GetByIdAsync(id);
        if (produit == null)
            return ResultatSuppression.Introuvable;

        var dejaCommande = await _produits.Query()
            .AnyAsync(p => p.Id == id && p.LignesCommande.Any());
        if (dejaCommande)
            return ResultatSuppression.DejaCommande;

        _produits.Delete(produit);
        await _produits.SaveAsync();
        return ResultatSuppression.Supprime;
    }

    // ---------- CATÉGORIES ----------

    public async Task<List<CategorieDto>> ListerCategoriesAsync()
    {
        return await _categories.Query()
            .OrderBy(c => c.Nom)
            .ProjectTo<CategorieDto>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }

    public async Task<CategorieDto?> TrouverCategorieAsync(int id)
    {
        return await _categories.Query()
            .Where(c => c.Id == id)
            .ProjectTo<CategorieDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
    }

    public async Task<bool> CategorieExisteAsync(int id)
    {
        return await _categories.Query().AnyAsync(c => c.Id == id);
    }
}