namespace MyVideogamesList.Models;

public class Company
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string? Ceo { get; set; }
    private int _foundationYear;
    public int FoundationYear
    {
        get
        {
            return _foundationYear;
        }
        set
        {
            if (value > DateTime.Now.Year)
            {
                throw new ArgumentOutOfRangeException(nameof(value),"Foundation Year cannot be bigger than the current year");
            }
            else
            {
                _foundationYear = value;
            }
        }
    }

    public Company(string name)
    {
        Name = name;
    }

}