using System.ComponentModel.DataAnnotations;
namespace MyVideogamesList.Models;

public class User
{
    public string Username 
    { 
        get;
        set
        {
            if(string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Username cannot be an empty string");
            }
            field = value;
        } 
    }
    public string PasswordHash { get; set; }
    public string Email
    {
        get;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || !new EmailAddressAttribute().IsValid(value))
            {
                throw new ArgumentException("Email format is not valid", nameof(value));
            }
            field = value;
        }
    }
    public string? RealName {get; set;}
    public DateOnly? Birthday
    {
        get;
        set
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);
            if (value > today)
            {
                throw new ArgumentOutOfRangeException(nameof(value),"Birthday cannot be a future date");
            }
            else
            {
                field = value;
            }
        }
    }
    public User(string username, string passwordHash, string email)
    {
        Username = username;
        PasswordHash = passwordHash;
        Email = email;
    }
}
