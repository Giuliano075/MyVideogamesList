using MyVideogamesList.Models;

namespace MyVideogamesList.Services;

public class UserGameEntryService
{
    private readonly List<UserGameEntry> _gameEntries = new();
    public bool HasGameEntry(UserGameEntry gameEntry)
    {
        for (int i = 0; i < _gameEntries.Count; i++)
        {
            if (gameEntry.GameEntry == _gameEntries[i].GameEntry && gameEntry.UserEntry == _gameEntries[i].UserEntry)
            {
                return true;
            }
        }
        return false;
    }

    public void AddGameEntry(UserGameEntry gameEntry)
    {
        bool foundGameEntry = HasGameEntry(gameEntry);
        if (!foundGameEntry)
        {
            _gameEntries.Add(gameEntry);
            Console.WriteLine($"{gameEntry.GameEntry} was added to the list.");
        }
        else
        {
            Console.WriteLine($"{gameEntry.GameEntry} is already on your list.");
        }
    }
}