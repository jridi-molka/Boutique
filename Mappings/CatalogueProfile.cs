using AutoMapper;
using Boutique.Dtos;
using Boutique.Models;

namespace Boutique.Mappings;

public class CatalogueProfile : Profile
{
    public CatalogueProfile()
    {
        // Produit (base) → ProduitDto (API)
        CreateMap<Produit, ProduitDto>()
            .ForMember(dto => dto.EnStock, option => option.MapFrom(p => p.Stock > 0));

        // ProduitEcritureDto (reçu par l'API) → Produit (base)
        CreateMap<ProduitEcritureDto, Produit>();

        // Categorie (base) → CategorieDto (API)
        CreateMap<Categorie, CategorieDto>()
            .ForMember(dto => dto.NbProduits, option => option.MapFrom(c => c.Produits.Count));
    }
}