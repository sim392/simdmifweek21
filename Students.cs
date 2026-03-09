// student.cs
using System;
using System.Collections.Generic;
using System.Linq;

public class student : User, ISearchable, INotifiable
{
    public List<Course> EnrolledCourses { get; } = new List<Course>();
    private Dictionary<Course, int> _progress = new Dictionary<Course, int>();
    private List<string> _notifications = new List<string>();

    public student(string username, string password, string email)
        : base(username, password, email)
    {
    }

    public void EnrollInCourse(Course course)
    {
        if (!EnrolledCourses.Contains(course))
        {
            EnrolledCourses.Add(course);
            _progress[course] = 0;
        }
    }

    public void UpdateProgress(Course course, int percentage)
    {
        if (_progress.ContainsKey(course))
        {
            if (percentage < 0 || percentage > 100)
            {
                Console.WriteLine("✗ Progress must be 0-100");
                return;
            }
            _progress[course] = percentage;
        }
    }

    public double GetAverageProgress()
    {
        if (_progress.Count == 0) return 0;
        return _progress.Values.Average();
    }

    public override void DisplayDashboard()
    {
        Console.WriteLine("╔════════════════════════════════╗");
        Console.WriteLine("║      STUDENT DASHBOARD         ║");
        Console.WriteLine("╚════════════════════════════════╝");
        Console.WriteLine($"Welcome, {Username}!");
        Console.WriteLine($"Enrolled Courses: {EnrolledCourses.Count}\n");
        Console.WriteLine("[1] Browse Available Courses");
        Console.WriteLine("[2] My Enrolled Courses");
        Console.WriteLine("[3] Update Progress");
        Console.WriteLine("[4] My Statistics");
        Console.WriteLine("[5] Logout");
    }

    public override string GetUserType()
    {
        return "Student";
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Enrolled Courses: {EnrolledCourses.Count}");
        Console.WriteLine($"Average Progress: {GetAverageProgress():F1}%");
    }

    public bool MatchesSearch(string keyword)
    {
        return Username.ToLower().Contains(keyword.ToLower()) ||
               Email.ToLower().Contains(keyword.ToLower());
    }

    public string GetSearchSummary()
    {
        return $"[Student] {Username} ({Email}) - {EnrolledCourses.Count} courses";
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