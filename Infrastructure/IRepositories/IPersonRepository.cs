using Domain.Models;

namespace Infrastructure.IRepositories;

public interface IPersonRepository
{
    Task<(List<Person> Items, int Total)> GetAllAsync(int page, int size);
    Task<(List<Person> Items, int Total)> GetPeopleFromCityAsync(int cityId, int page, int size);
    Task<Person?> GetByIdAsync(int id);
    Task AddAsync(Person person);
    Task UpdateAsync(Person person);
    Task DeleteAsync(Person person);
}
