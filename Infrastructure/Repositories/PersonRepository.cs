using Domain.Models;
using Infrastructure.Data;
using Infrastructure.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class PersonRepository(AppDbContext db) : IPersonRepository
{
    public Task<(List<Person> Items, int Total)> GetAllAsync(int page, int size) => PageAsync(db.People, page, size);

    public Task<(List<Person> Items, int Total)> GetPeopleFromCityAsync(int cityId, int page, int size) =>
        PageAsync(db.People.Where(x => x.CityId == cityId), page, size);

    public async Task<Person?> GetByIdAsync(int id) => await db.People.FindAsync(id);

    public async Task AddAsync(Person person)
    {
        db.People.Add(person);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Person person)
    {
        db.People.Update(person);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Person person)
    {
        db.People.Remove(person);
        await db.SaveChangesAsync();
    }

    private static async Task<(List<Person> Items, int Total)> PageAsync(IQueryable<Person> query, int page, int size)
    {
        var total = await query.CountAsync();
        var items = await query.AsNoTracking().OrderBy(x => x.Id)
            .Skip((page - 1) * size).Take(size).ToListAsync();
        return (items, total);
    }
}
