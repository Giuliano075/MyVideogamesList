using MyVideogamesList.Models;

namespace MyVideogamesList.Services;

public class CatalogService : ICatalogService
{
    private readonly List<Videogame> _games = new();
    private int _nextId = 1;

    public Videogame? SearchGame(Videogame game)
    {
        foreach (Videogame indexGame in _games)
        {
            if (indexGame.Id == game.Id)
            {
                return indexGame;
            }
        }
        return null;
    }

    public List<Videogame> ListGames()
    {
        return new List<Videogame>(_games);
    }

    public void AddGame(Videogame game)
    {
        if (ExistsGame(game))
        {
            throw new ArgumentException("Game is already on the list", nameof(game));
        }

        game.Id = _nextId;
        _nextId++;
        _games.Add(game);
    }

    private bool ExistsGame(Videogame game)
    {
        foreach (Videogame indexGame in _games)
        {
            if (string.Equals(indexGame.Title, game.Title, StringComparison.OrdinalIgnoreCase)
                && string.Equals(indexGame.Developer.Name, game.Developer.Name, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }
        return false;
    }
}