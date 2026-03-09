// OnlineCourse.cs
using System;

public class OnlineCourse : Course
{
    public int VideoDurationMinutes { get; set; }
    public string StreamingUrl { get; }

    public OnlineCourse(int courseId, string title, string description, Instructor instructor, string category, int videoDurationMinutes)
        : base(courseId, title, description, instructor, category)
    {
        VideoDurationMinutes = videoDurationMinutes;
        StreamingUrl = $"https://smartlearn.com/stream/{courseId}";
    }

    public override bool CanEnroll(student student)
    {
        return true;
    }

    public override int GetAvailableSeats()
    {
        return int.MaxValue;
    }

    public override string GetCourseType()
    {
        return "Online";
    }

    public override void DisplayCourseInfo()
    {
        Console.WriteLine("╔═══════════════════════════════════════╗");
        Console.WriteLine($"║ ONLINE: {Title}                       ║");
        Console.WriteLine("╚═══════════════════════════════════════╝");
        Console.WriteLine($"Course ID: {CourseId}");
        Console.WriteLine($"Instructor: Prof. {Instructor.Username}");
        Console.WriteLine($"Category: {Category}");
        double hours = VideoDurationMinutes / 60.0;
        Console.WriteLine($"Duration: {VideoDurationMinutes} minutes ({hours:F1} hours)");
        Console.WriteLine($"Capacity: Unlimited");
        Console.WriteLine($"Current Students: {CurrentEnrollments}");
        Console.WriteLine($"Rating: {GetAverageRating():F1} ★ ({GetTotalRatings()} reviews)");
        Console.WriteLine($"Status: ✓ Open for Enrollment");
    }
}