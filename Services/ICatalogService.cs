using MyVideogamesList.Models;

namespace MyVideogamesList.Services;

public interface ICatalogService
{
    Videogame? SearchGame(Videogame game);
    List<Videogame> ListGames();
    void AddGame(Videogame game);
}