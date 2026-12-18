using System.Transactions;
using MyVideogamesList.Models;

namespace MyVideogamesList.Services;

public class UserGameEntryService
{
    private readonly List<UserGameEntry> _gameEntries = new();
    public bool ExistsGameEntry(UserGameEntry entry)
    {
        return (FindUserGameMatch(entry.UserEntry, entry.GameEntry) != null);
    }

    public void AddGameEntry(UserGameEntry entry)
    {
        if (!ExistsGameEntry(entry))
        {
            _gameEntries.Add(entry);
        }
        else
        {
            throw new ArgumentException($"{entry.GameEntry.Title} is already on your list.", nameof(entry));
        }
    }

    public void DeleteGameEntry(UserGameEntry entry)
    {
        UserGameEntry? storedEntry = FindUserGameMatch(entry.UserEntry, entry.GameEntry);
    
        if (storedEntry != null)
        {
            _gameEntries.Remove(storedEntry);
        }
        else
        {
            throw new ArgumentException($"{entry.GameEntry.Title} is not on the list.", nameof(entry));
        }
    }
    public UserGameEntry? FindUserGameMatch(User user, Videogame game)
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