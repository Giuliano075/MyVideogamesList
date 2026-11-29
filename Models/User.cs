using System.ComponentModel.DataAnnotations;
namespace MyVideogamesList.Models;

public class User
{
    private string _username = null!;
    public string Username 
    { 
        get
        {
            return _username;
        }

        set
        {
            if(string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Username cannot be an empty string");
            }
            _username = value;
        } 
    }
    public string PasswordHash { get; set; }
    private string _email = null!;
    public string Email
    {
        get
        {
            return _email;
        }
        set
        {
            if (string.IsNullOrWhiteSpace(value) || !new EmailAddressAttribute().IsValid(value))
            {
                throw new ArgumentException("Email format is not valid", nameof(value));
            }
            _email = value;
        }
    }
    public string? RealName {get; set;}
    private DateOnly? _birthday;
    public DateOnly? Birthday
    {
        get
        {
            return _birthday;
        }
        set
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);
            if (value > today)
            {
                throw new ArgumentOutOfRangeException(nameof(value),"Birthday cannot be a future date");
            }
            else
            {
                _birthday = value;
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
