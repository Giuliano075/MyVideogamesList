namespace MyVideogamesList.Models;

public class UserGameEntry
{
    public User UserEntry {get; set;}
    public Videogame GameEntry {get; set;}
    public GameStatus StatusEntry {get; set;}
    public int Score 
    {
        get;
        set
        {
            if (value > 10 || value < 1)
            {
                throw new ArgumentOutOfRangeException (nameof(value), "Score cannot be bigger than 10 or less than 0");
            }
            else
            {
                field = value;
            }
        }
    }
    public string? Review 
    {
        get;
        set
        {
            field = (string.IsNullOrWhiteSpace(value)) ? null : value;
        }
    }
    
    public UserGameEntry(User userEntry, Videogame gameEntry, GameStatus statusEntry, int score)
    {
        UserEntry = userEntry;
        GameEntry = gameEntry;
        StatusEntry = statusEntry;
        Score = score;
    }
}