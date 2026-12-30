using Domain.Models;

namespace Infrastructure.IRepositories;

public interface ICountryRepository
{
    Task<(List<Country> Items, int Total)> GetAllAsync(int page, int size);
    Task<Country?> GetByIdAsync(int id);
    Task AddAsync(Country country);
    Task UpdateAsync(Country country);
    Task DeleteAsync(Country country);
}
