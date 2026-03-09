// HybridCourse.cs
using System;
using System.Collections.Generic;

public class HybridCourse : Course
{
    private int _maxStudents;
    public int MaxStudents
    {
        get { return _maxStudents; }
        set
        {
            if (value <= 0)
            {
                Console.WriteLine("✗ Max students must be greater than 0");
                return;
            }
            _maxStudents = value;
        }
    }
    public int OnlineVideoDuration { get; set; }
    public string RoomNumber { get; set; }
    public string Building { get; set; }
    public List<DateTime> InPersonSessions { get; } = new List<DateTime>();

    public HybridCourse(int courseId, string title, string description, Instructor instructor, string category, int maxStudents, int onlineVideoDuration, string building, string roomNumber)
        : base(courseId, title, description, instructor, category)
    {
        MaxStudents = maxStudents;
        OnlineVideoDuration = onlineVideoDuration;
        Building = building;
        RoomNumber = roomNumber;
    }

    public override bool CanEnroll(student student)
    {
        return CurrentEnrollments < MaxStudents;
    }

    public override int GetAvailableSeats()
    {
        return MaxStudents - CurrentEnrollments;
    }

    public override string GetCourseType()
    {
        return "Hybrid";
    }

    public override void DisplayCourseInfo()
    {
        Console.WriteLine("╔═══════════════════════════════════════╗");
        Console.WriteLine($"║ HYBRID: {Title}                       ║");
        Console.WriteLine("╚═══════════════════════════════════════╝");
        Console.WriteLine($"Course ID: {CourseId}");
        Console.WriteLine($"Instructor: Prof. {Instructor.Username}");
        Console.WriteLine($"Category: {Category}");
        Console.WriteLine($"Online Component: {OnlineVideoDuration} minutes");
        Console.WriteLine($"In-Person Location: {Building}, Room {RoomNumber}");
        Console.WriteLine($"Capacity: {CurrentEnrollments}/{MaxStudents}");
        Console.WriteLine($"Rating: {GetAverageRating():F1} ★ ({GetTotalRatings()} reviews)");
        string status = CanEnroll(null) ? "✓ Open for Enrollment" : "✗ Full";
        Console.WriteLine($"Status: {status}");
    }
}

