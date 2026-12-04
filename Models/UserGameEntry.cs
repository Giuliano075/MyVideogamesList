namespace MyVideogamesList.Models;

public class UserGameEntry
{
    public required User UserEntry {get; set;}
    public required Videogame GameEntry {get; set;}
    public GameStatus StatusEntry {get; set;}
    public int Score 
    {
        get;
        set
        {
            if (value > 10 || value < 0)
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
    
}