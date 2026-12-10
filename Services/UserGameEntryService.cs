using System.Transactions;
using MyVideogamesList.Models;

namespace MyVideogamesList.Services;

public class UserGameEntryService
{
    private readonly List<UserGameEntry> _gameEntries = new();
    public bool ExistsGameEntry(UserGameEntry gameEntry)
    {
        return (FindUserGameMatch(gameEntry.UserEntry, gameEntry.GameEntry) != null);
    }

    public void AddGameEntry(UserGameEntry gameEntry)
    {
        if (!ExistsGameEntry(gameEntry))
        {
            _gameEntries.Add(gameEntry);
            Console.WriteLine($"{gameEntry.GameEntry.Title} was added to the list.");
        }
        else
        {
            Console.WriteLine($"{gameEntry.GameEntry.Title} is already on your list.");
        }
    }

    public void DeleteGameEntry(UserGameEntry gameEntry)
    {
        UserGameEntry? storedEntry = FindUserGameMatch(gameEntry.UserEntry, gameEntry.GameEntry);
    
        if (storedEntry != null)
        {
            _gameEntries.Remove(storedEntry);
            Console.WriteLine($"{gameEntry.GameEntry.Title} was deleted from the list.");
        }
        else
        {
            Console.WriteLine($"{gameEntry.GameEntry.Title} is not on your list.");
        }
    }
    public Videogame? FindById(Videogame game)
    {
        foreach (var gameTitle in _gameEntries)
        {
            if (gameTitle.GameEntry.Id == game.Id)
            {
                return gameTitle.GameEntry;
            }
        }
        return null;
    }

    private UserGameEntry? FindUserGameMatch(User user, Videogame game)
    {
        foreach (UserGameEntry entry in _gameEntries)
        {
            if (entry.GameEntry == game && entry.UserEntry == user)
            {
                return entry;
            }
        }
        return null;
    }

}