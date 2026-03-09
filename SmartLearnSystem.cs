using System;
using System.Collections.Generic;
using System.Linq;

public class SmartLearnSystem
{

    private List<Course> _courses = new List<Course>();
    private List<student> _students = new List<student>();
    private List<Instructor> _instructors = new List<Instructor>();


    private Dictionary<int, Course> _courseLookup = new Dictionary<int, Course>();
    private Dictionary<string, User> _userLookup = new Dictionary<string, User>();

    public void AddCourse(Course course)
    {
        _courses.Add(course);
        _courseLookup[course.CourseId] = course;
    }

    public void AddUser(User user)
    {
        if (user is student s) _students.Add(s);
        if (user is Instructor i) _instructors.Add(i);

        _userLookup[user.Username] = user;
    }


    public Course GetCourseById(int id)
    {
        _courseLookup.TryGetValue(id, out Course course);
        return course;
    }



    public List<Course> SearchCourses(string keyword)
    {
        return _courses
            .Where(c => c.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                        c.Description.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            .OrderBy(c => c.Title)
            .ToList();
    }


    public List<student> SearchStudents(string keyword)
    {
        return _students
            .Where(s => s.Username.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                        s.Email.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            .OrderBy(s => s.Username)
            .ToList();
    }

    public List<Course> FilterCoursesByCategory(string category)
    {
        return _courses
            .Where(c => c.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(c => c.CurrentEnrollments)
            .ToList();
    }


    public List<Instructor> SearchInstructors(string keyword)
    {
        return _instructors
            .Where(i => i.Username.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                        i.Email.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                        i.Department.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            .OrderBy(i => i.Username)
            .ToList();
    }

    public List<student> GetTopStudents(int count) =>
        _students.OrderByDescending(s => s.GetAverageProgress()).Take(count).ToList(); // [cite: 98]

    public List<student> GetActiveStudents() =>
        _students.Where(s => s.EnrolledCourses.Any()).ToList(); // [cite: 99]

    public double CalculateSystemAverageProgress() =>
        _students.Any() ? _students.Average(s => s.GetAverageProgress()) : 0; // [cite: 102]

    public List<Course> GetPopularCourses(int count) =>
        _courses.OrderByDescending(c => c.CurrentEnrollments).Take(count).ToList(); // [cite: 105]

    public List<Course> GetCoursesNeedingStudents() =>
        _courses.Where(c => c.CurrentEnrollments < 5).ToList(); // [cite: 105]


    public bool HasStudentCompletedAny() =>
        _students.Any(s => s.EnrolledCourses.Any(c => s.GetAverageProgress() == 100)); // [cite: 114]

    public bool AreAllCoursesFilled() =>
        _courses.OfType<InPersonCourse>().All(c => c.GetAvailableSeats() == 0); // [cite: 116]
    
}
