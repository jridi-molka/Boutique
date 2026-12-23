using AutoMapper;
using Boutique.Dtos;
using Boutique.Models;

namespace Boutique.Mappings;

public class CommandeProfile : Profile
{
    public CommandeProfile()
    {
        CreateMap<LigneCommande, LigneCommandeDto>();
        CreateMap<Commande, CommandeDto>()
            .ForMember(d => d.Statut, o => o.MapFrom(c => c.Statut.ToString()));
    }
}