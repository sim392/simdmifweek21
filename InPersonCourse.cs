// InPersonCourse.cs
using System;

public class InPersonCourse : Course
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
    public string RoomNumber { get; set; }
    public string Building { get; set; }

    public InPersonCourse(int courseId, string title, string description, Instructor instructor, string category, int maxStudents, string building, string roomNumber)
        : base(courseId, title, description, instructor, category)
    {
        MaxStudents = maxStudents;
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
        return "In-Person";
    }

    public override void DisplayCourseInfo()
    {
        Console.WriteLine("╔═══════════════════════════════════════╗");
        Console.WriteLine($"║ IN-PERSON: {Title}                    ║");
        Console.WriteLine("╚═══════════════════════════════════════╝");
        Console.WriteLine($"Course ID: {CourseId}");
        Console.WriteLine($"Instructor: Prof. {Instructor.Username}");
        Console.WriteLine($"Category: {Category}");
        Console.WriteLine($"Location: {Building}, Room {RoomNumber}");
        Console.WriteLine($"Capacity: {CurrentEnrollments}/{MaxStudents}");
        Console.WriteLine($"Seats Remaining: {GetAvailableSeats()}");
        Console.WriteLine($"Rating: {GetAverageRating():F1} ★ ({GetTotalRatings()} reviews)");
        string status = CanEnroll(null) ? "✓ Open for Enrollment" : "✗ Full";
        Console.WriteLine($"Status: {status}");
    }
}