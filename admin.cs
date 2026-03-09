// Admin.cs
using System;

public class Admin : User
{
    public bool CanManageUsers { get; set; } = true;
    public bool CanManageCourses { get; set; } = true;
    public string AdminLevel { get; set; } = "Super";

    public Admin(string username, string password, string email) : base(username, password, email) { }

    public override void DisplayDashboard()
    {
        Console.WriteLine("╔════════════════════════════════╗");
        Console.WriteLine("║     ADMIN DASHBOARD            ║");
        Console.WriteLine("╚════════════════════════════════╝");
        Console.WriteLine($"Welcome, Admin {Username}!");
        Console.WriteLine($"Level: {AdminLevel}");
        Console.WriteLine();
        Console.WriteLine("[1] Manage Users");
        Console.WriteLine("[2] Manage Courses");
        Console.WriteLine("[3] View System Reports");
        Console.WriteLine("[4] System Settings");
        Console.WriteLine("[5] Logout");
    }

    public override string GetUserType()
    {
        return "Admin";
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Admin Level: {AdminLevel}");
        Console.WriteLine($"Manage Users: {CanManageUsers}");
        Console.WriteLine($"Manage Courses: {CanManageCourses}");
    }
}
