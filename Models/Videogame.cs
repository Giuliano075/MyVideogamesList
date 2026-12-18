using System.Dynamic;
using System.Runtime.CompilerServices;
using System.Security.AccessControl;

namespace MyVideogamesList.Models;

public class Videogame
{
    public int Id { get; set; }
    public decimal Price { get; set; }
    public string Title { get; set; }
    public DateOnly? ReleaseDate { get; set; }
    public Company Developer { get; set; }
    public Company Publisher { get; set; }
    public string Engine { get; set; } = string.Empty;
    public bool HasCrossplay { get; set; }
    public bool HasDemo { get; set; }
    public bool IsEarlyAccess { get; set; }
    public List<string> Genres { get; set; } = new();
    public List<string> Platforms { get; set; } = new();
    public VideogameType GameType { get; set; }
    public Videogame? ParentGame { get; set; }

    public Videogame(string title, Company developer, Company publisher, decimal price)
    {
        Title = title;
        Developer = developer;
        Publisher = publisher;
        Price = price;
    }
}