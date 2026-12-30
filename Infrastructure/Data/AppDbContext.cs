using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Person> People { get; set; }
    public DbSet<City> Cities { get; set; }
    public DbSet<Country> Countries { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Country>()
            .HasMany(country => country.Cities)
            .WithOne(city => city.Country)
            .HasForeignKey(city => city.CountryId);

        modelBuilder.Entity<City>()
            .HasMany(city => city.People)
            .WithOne(person => person.City)
            .HasForeignKey(person => person.CityId);
    }
}
