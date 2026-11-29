using System.Security.AccessControl;
using MyVideogamesList.Models;

Company SantaMonica = new Company("Santa Monica");
SantaMonica.Id = 1;
SantaMonica.Ceo = "Yumi Yang";
SantaMonica.FoundationYear = 1999;

Company Sony = new Company("Sony Interactive Entertainment");

Sony.Id = 2;
Sony.Ceo = "Hideaki Nishino";
Sony.FoundationYear = 1993;

Videogame GodOfWar = new Videogame("God of War", SantaMonica, Sony);

Console.WriteLine($"Game: {GodOfWar.Title}");
Console.WriteLine($"Developer: {GodOfWar.Developer.Name}");
Console.WriteLine($"Publisher: {GodOfWar.Publisher.Name}");
