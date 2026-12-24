using AutoMapper;
using AutoMapper.QueryableExtensions;
using Boutique.Dtos;
using Boutique.Models;
using Boutique.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Boutique.Services;

public interface ICommandeApiService
{
    Task<List<CommandeDto>> MesCommandesAsync(string clientId);
}

public class CommandeApiService : ICommandeApiService
{
    private readonly IRepository<Commande> _commandes;
    private readonly IMapper _mapper;

    public CommandeApiService(IRepository<Commande> commandes, IMapper mapper)
    {
        _commandes = commandes;
        _mapper = mapper;
    }

    public Task<List<CommandeDto>> MesCommandesAsync(string clientId)
        => _commandes.Query()
            .Where(c => c.ClientId == clientId)
            .OrderByDescending(c => c.DateCommande)
            .ProjectTo<CommandeDto>(_mapper.ConfigurationProvider)
            .ToListAsync();
}