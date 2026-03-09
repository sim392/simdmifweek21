
using System;
using System.Collections.Generic;
using System.Linq;

public abstract class Course : IEnrollable, ISearchable, IRatable
{
    public int CourseId { get; }
    private string _title;
    public string Description { get; set; }
    public Instructor Instructor { get; set; }
    public int CurrentEnrollments { get; protected set; } = 0;
    public string Category { get; set; }
    protected List<student> EnrolledStudents { get; } = new List<student>();
    private List<int> _ratings = new List<int>();
    private List<string> _reviews = new List<string>();

    protected Course(int courseId, string title, string description, Instructor instructor, string category)
    {
        CourseId = courseId;
        Title = title;
        Description = description;
        Instructor = instructor;
        Category = category;
        instructor.TeachingCourses.Add(this);
    }

    public string Title
    {
        get { return _title; }
        set
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length > 100)
            {
                Console.WriteLine("✗ Title must be 1-100 characters");
                return;
            }
            _title = value;
        }
    }

    public abstract void DisplayCourseInfo();
    public abstract string GetCourseType();
    public abstract int GetAvailableSeats();

    public abstract bool CanEnroll(student student);

    public void Enroll(student student)
    {
        if (!CanEnroll(student)) return;
        EnrolledStudents.Add(student);
        CurrentEnrollments++;
        student.EnrollInCourse(this);
        if (student is INotifiable notifiableStudent)
        {
            notifiableStudent.SendNotification($"Enrolled in {Title}");
        }
        if (Instructor is INotifiable notifiableInstructor)
        {
            notifiableInstructor.SendNotification($"Student {student.Username} enrolled in {Title}");
        }
    }

    public void Drop(student student)
    {
        if (EnrolledStudents.Remove(student))
        {
            CurrentEnrollments--;
            Console.WriteLine("✓ Successfully dropped");
            student.EnrolledCourses.Remove(this);
        }
    }

    public bool MatchesSearch(string keyword)
    {
        string lower = keyword.ToLower();
        return Title.ToLower().Contains(lower) || Description.ToLower().Contains(lower) || Category.ToLower().Contains(lower) || Instructor.Username.ToLower().Contains(lower);
    }

    public string GetSearchSummary()
    {
        return $"[{GetCourseType()}] {Title} - {Category} by {Instructor.Username}";
    }

    public void AddRating(int stars, string review)
    {
        if (stars < 1 || stars > 5)
        {
            Console.WriteLine("✗ Rating must be 1-5");
            return;
        }
        _ratings.Add(stars);
        _reviews.Add(review);
    }

    public double GetAverageRating()
    {
        if (_ratings.Count == 0) return 0;
        return _ratings.Average();
    }

    public int GetTotalRatings()
    {
        return _ratings.Count;
    }
}

