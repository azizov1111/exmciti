using Domain.Models;

Console.WriteLine("People, Cities and Countries project");

Person person = new Person
{
    Name = "Ali",
    Age = 20,
    CityId = 1
};

Console.WriteLine($"Person: {person.Name}, Age: {person.Age}");
