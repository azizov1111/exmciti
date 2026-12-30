namespace Domain.Models;

public class City
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Population { get; set; }

    public int CountryId { get; set; }
    public Country? Country { get; set; }
    public List<Person> People { get; set; } = new List<Person>();
}
