// Enrollment.cs
using System;

public class Enrollment
{
    public student Student { get; }
    public Course Course { get; }
    public DateTime EnrollmentDate { get; } = DateTime.Now;
    public int Progress { get; set; } = 0;

    public Enrollment(student student, Course course)
    {
        Student = student;
        Course = course;
    }

    public void UpdateProgress(int percentage)
    {
        if (percentage < 0 || percentage > 100)
        {
            Console.WriteLine("✗ Progress must be 0-100");
            return;
        }
        Progress = percentage;
    }
}

