using Domain.Models;
using Infrastructure.Data;
using Infrastructure.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CityRepository(AppDbContext db) : ICityRepository
{
    public Task<(List<City> Items, int Total)> GetAllAsync(int page, int size) => PageAsync(db.Cities, page, size);

    public Task<(List<City> Items, int Total)> GetCitiesOfCountryAsync(int countryId, int page, int size) =>
        PageAsync(db.Cities.Where(x => x.CountryId == countryId), page, size);

    public async Task<City?> GetByIdAsync(int id) => await db.Cities.FindAsync(id);

    public async Task AddAsync(City city)
    {
        db.Cities.Add(city);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(City city)
    {
        db.Cities.Update(city);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(City city)
    {
        db.Cities.Remove(city);
        await db.SaveChangesAsync();
    }

    private static async Task<(List<City> Items, int Total)> PageAsync(IQueryable<City> query, int page, int size)
    {
        var total = await query.CountAsync();
        var items = await query.AsNoTracking().OrderBy(x => x.Id)
            .Skip((page - 1) * size).Take(size).ToListAsync();
        return (items, total);
    }
}
