using Domain.Models;
using Infrastructure.Data;
using Infrastructure.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CountryRepository(AppDbContext db) : ICountryRepository
{
    public Task<(List<Country> Items, int Total)> GetAllAsync(int page, int size) => PageAsync(db.Countries, page, size);

    public async Task<Country?> GetByIdAsync(int id) => await db.Countries.FindAsync(id);

    public async Task AddAsync(Country country)
    {
        db.Countries.Add(country);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Country country)
    {
        db.Countries.Update(country);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Country country)
    {
        db.Countries.Remove(country);
        await db.SaveChangesAsync();
    }

    private static async Task<(List<Country> Items, int Total)> PageAsync(IQueryable<Country> query, int page, int size)
    {
        var total = await query.CountAsync();
        var items = await query.AsNoTracking().OrderBy(x => x.Id)
            .Skip((page - 1) * size).Take(size).ToListAsync();
        return (items, total);
    }
}
