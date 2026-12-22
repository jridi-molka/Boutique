namespace Boutique.Repositories;

public interface IRepository<T> where T : class
{
    // Lire
    Task<List<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);
    IQueryable<T> Query();

    // Écrire
    Task AddAsync(T entity);
    void Update(T entity);
    void Delete(T entity);

    // Enregistrer dans la base
    Task SaveAsync();
}