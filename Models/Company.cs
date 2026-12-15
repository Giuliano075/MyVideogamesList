namespace MyVideogamesList.Models;

public class Company
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string? Ceo 
    { 
        get;
        set
        {
            field = (string.IsNullOrWhiteSpace(value)) ? null : value;
        }
    }
    public DateOnly FoundationDate
    {
        get;
        set
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);
            if (value > today)
            {
                throw new ArgumentOutOfRangeException(nameof(value),"The Foundation Date cannot be a future date.");
            }
            else
            {
                field = value;
            }
        }
    }

    public Company(int id, string name, string? ceo, DateOnly foundationDate)
    {
        Id = id;
        Name = name;
        Ceo = ceo;
        FoundationDate = foundationDate;
    }

}
