// Instructor.cs
using System;
using System.Collections.Generic;

public class Instructor : User, INotifiable
{
    public string Department { get; set; } = "Computer Science";
    public List<Course> TeachingCourses { get; } = new List<Course>();
    private List<string> _notifications = new List<string>();

    public Instructor(string username, string password, string email) : base(username, password, email) { }

    public override void DisplayDashboard()
    {
        Console.WriteLine("╔════════════════════════════════╗");
        Console.WriteLine("║   INSTRUCTOR DASHBOARD         ║");
        Console.WriteLine("╚════════════════════════════════╝");
        Console.WriteLine($"Welcome, Professor {Username}!");
        Console.WriteLine($"Department: {Department}");
        Console.WriteLine($"Teaching {TeachingCourses.Count} course(s)");
        Console.WriteLine();
        Console.WriteLine("[1] My Courses");
        Console.WriteLine("[2] Create New Course");
        Console.WriteLine("[3] View Student Roster");
        Console.WriteLine("[4] Grade Assignments");
        Console.WriteLine("[5] Logout");
    }

    public override string GetUserType()
    {
        return "Instructor";
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Department: {Department}");
        Console.WriteLine($"Courses Teaching: {TeachingCourses.Count}");
    }

    public void SendNotification(string message)
    {
        string timed = $"{DateTime.Now}: {message}";
        _notifications.Add(timed);
        Console.WriteLine($"🔔 {timed}");
    }

    public List<string> GetNotificationHistory()
    {
        return new List<string>(_notifications);
    }
}