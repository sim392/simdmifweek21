// User.cs
using System;

public abstract class User
{
    public string Username { get; }
    private string _password;
    private string _email;
    public DateTime DateRegistered { get; }
    public bool IsActive { get; set; }

    protected User(string username, string password, string email)
    {
        Username = username;
        _password = password;
        _email = email;
        DateRegistered = DateTime.Now;
        IsActive = true;
    }

    public string password
    {
        get { return _password; }
        set
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length < 8)
            {
                Console.WriteLine("✗ Password must be at least 8 characters");
                return;
            }
            if (!value.Any(char.IsDigit))
            {
                Console.WriteLine("✗ Password must contain at least 1 number");
                return;
            }
            _password = value;
        }
    }

    public string Email
    {
        get { return _email; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                Console.WriteLine("✗ Invalid email - must contain @");
                return;
            }
            if (!value.Contains("@"))
            {
                Console.WriteLine("✗ Invalid email - must contain @");
                return;
            }
            _email = value;
        }
    }

    public bool ValidatePassword(string input)
    {
        return _password == input; // In real app, use hashing
    }

    public abstract void DisplayDashboard();

    public abstract string GetUserType();

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Username: {Username}");
        Console.WriteLine($"Email: {Email}");
        Console.WriteLine($"Registered: {DateRegistered}");
        Console.WriteLine($"Status: {(IsActive ? "Active" : "Inactive")}");
    }
}