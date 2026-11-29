using System.Security.AccessControl;

namespace MyVideogamesList.Models;

public class Videogame
{
    public int Id { get; set; }
    public string Title { get; set; }
    public DateOnly? ReleaseDate { get; set; }
    public Company Developer { get; set; }
    public Company Publisher { get; set; }
    public string Engine { get; set; } = string.Empty;
    public bool HasCrossplay { get; set; }
    public List<string> Genres { get; set; } = new();
    public List<string> Platforms { get; set; } = new();

    public Videogame(string title, Company developer, Company publisher)
    {
        Title = title;
        Developer = developer;
        Publisher = publisher;
    }
}