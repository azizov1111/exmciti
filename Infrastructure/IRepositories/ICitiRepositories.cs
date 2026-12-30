using Domain.Models;

namespace Infrastructure.IRepositories;

public interface ICityRepository
{
    Task<(List<City> Items, int Total)> GetAllAsync(int page, int size);
    Task<(List<City> Items, int Total)> GetCitiesOfCountryAsync(int countryId, int page, int size);
    Task<City?> GetByIdAsync(int id);
    Task AddAsync(City city);
    Task UpdateAsync(City city);
    Task DeleteAsync(City city);
}
