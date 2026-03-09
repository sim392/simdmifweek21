// Program.cs
using System;
using System.Linq;

public class Program
{
    static List<User> users = new List<User>();
    static List<Course> courses = new List<Course>();
    static User currentUser;

    static void Main(string[] args)
    {
        // Sample users
        users.Add(new student("alice", "pass1234", "alice@email.com"));
        users.Add(new Instructor("bob", "pass1234", "bob@email.com"));
        users.Add(new Admin("charlie", "pass1234", "charlie@email.com"));

        // Instructors for courses
        Instructor smith = new Instructor("smith", "pass1234", "smith@email.com") { Department = "Computer Science" };
        users.Add(smith);
        Instructor johnson = new Instructor("johnson", "pass1234", "johnson@email.com") { Department = "Computer Science" };
        users.Add(johnson);
        Instructor garcia = new Instructor("garcia", "pass1234", "garcia@email.com") { Department = "Computer Science" };
        users.Add(garcia);

        InitializeCourses(smith, johnson, garcia);

        // Main loop
        while (true)
        {
            Console.WriteLine("Welcome to SmartLearn");
            Console.WriteLine("1. Login");
            Console.WriteLine("2. Register (as Student)");
            Console.WriteLine("3. Universal Search");
            Console.WriteLine("4. Exit");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Login();
                if (currentUser != null)
                {
                    bool loggedIn = true;
                    while (loggedIn)
                    {
                        currentUser.DisplayDashboard();
                        string option = Console.ReadLine();
                        // Inside the while (loggedIn) loop in Program.cs
                        if (currentUser is student student)
                        {
                            switch (option)
                            {
                                case "1":
                                    BrowseCourses(student);
                                    break;
                                case "2":
                                    // Call a method to show enrolled courses
                                    student.DisplayInfo(); // student.cs has course count and progress
                                    break;
                                case "3":
                                    HandleUpdateProgress(student); // We need to create this helper method
                                    break;
                                case "4":
                                    // Displaying specific stats
                                    Console.WriteLine($"\n--- Stats for {student.Username} ---");
                                    student.DisplayInfo();
                                    break;
                                case "5":
                                    loggedIn = false;
                                    break;
                                default:
                                    Console.WriteLine("Invalid option.");
                                    break;
                            }
                        }
                    }
                    currentUser = null;
                }
            }
            else if (choice == "2")
            {
                Register();
            }
            else if (choice == "3")
            {
                UniversalSearch();
            }
            else if (choice == "4")
            {
                break;
            }
        }
    }

    static void InitializeCourses(Instructor smith, Instructor johnson, Instructor garcia)
    {
        // Online
        courses.Add(new OnlineCourse(101, "C# Fundamentals", "Learn C# basics", smith, "Programming", 450));
        courses.Add(new OnlineCourse(102, "Python for Beginners", "Python intro", smith, "Programming", 360));
        courses.Add(new OnlineCourse(103, "Web Development Basics", "HTML/CSS/JS", garcia, "Web Development", 540));
        courses.Add(new OnlineCourse(104, "Data Structures", "Algorithms and DS", johnson, "Computer Science", 600));
        courses.Add(new OnlineCourse(105, "Machine Learning Intro", "ML basics", garcia, "AI", 720));

        // In-Person
        courses.Add(new InPersonCourse(201, "Database Design Workshop", "DB design", johnson, "Database", 25, "Engineering Building", "B-101"));
        courses.Add(new InPersonCourse(202, "Network Security Lab", "Security lab", smith, "Security", 20, "CS Building", "C-205"));
        courses.Add(new InPersonCourse(203, "Mobile App Development", "Mobile apps", garcia, "Mobile", 30, "Tech Center", "A-301"));

        // Hybrid
        courses.Add(new HybridCourse(301, "Full-Stack Development", "Full stack web", garcia, "Web Development", 30, 720, "CS Building", "C-201"));
        courses.Add(new HybridCourse(302, "Cloud Computing", "Cloud tech", johnson, "Cloud", 25, 600, "Engineering Building", "D-101"));
    }

    static void Login()
    {
        Console.WriteLine("Username:");
        string username = Console.ReadLine();
        Console.WriteLine("Password:");
        string password = Console.ReadLine();
        currentUser = users.FirstOrDefault(u => u.Username == username && u.ValidatePassword(password));
        if (currentUser == null)
        {
            Console.WriteLine("Invalid credentials");
        }
    }

    static void Register()
    {
        Console.WriteLine("Username:");
        string username = Console.ReadLine();
        Console.WriteLine("Password:");
        string password = Console.ReadLine();
        Console.WriteLine("Email:");
        string email = Console.ReadLine();
        if (users.Any(u => u.Username == username))
        {
            Console.WriteLine("Username taken");
            return;
        }
        var newStudent = new student(username, password, email);
        users.Add(newStudent);
        Console.WriteLine("✓ Registered");
    }

    static void UniversalSearch()
    {
        List<ISearchable> searchables = new List<ISearchable>();
        searchables.AddRange(courses);
        foreach (var user in users)
        {
            if (user is ISearchable searchable)
            {
                searchables.Add(searchable);
            }
        }
        Console.WriteLine("Enter search keyword:");
        string keyword = Console.ReadLine();
        var results = SearchEngine.Search(searchables, keyword);
        SearchEngine.DisplayResults(results);
    }

    static void BrowseCourses(student student)
    {
        Console.WriteLine("╔════════════════════════════════╗");
        Console.WriteLine("║   AVAILABLE COURSES            ║");
        Console.WriteLine("╚════════════════════════════════╝");
        foreach (var course in courses)
        {
            course.DisplayCourseInfo();
            Console.WriteLine();
        }
        Console.WriteLine("Enter course ID to enroll (or 0 to cancel):");
        if (int.TryParse(Console.ReadLine(), out int id) && id != 0)
        {
            var course = courses.FirstOrDefault(c => c.CourseId == id);
            if (course != null)
            {
                if (course.CanEnroll(student))
                {
                    course.Enroll(student);
                    Console.WriteLine("✓ Enrolled successfully");
                }
                else
                {
                    Console.WriteLine("✗ Cannot enroll (full or already enrolled)");
                }
            }
            else
            {
                Console.WriteLine("✗ Course not found");
            }
        }
    }
    static void HandleUpdateProgress(student student)
    {
        if (student.EnrolledCourses.Count == 0)
        {
            Console.WriteLine("You are not enrolled in any courses.");
            return;
        }

        Console.WriteLine("\nYour Courses:");
        foreach (var c in student.EnrolledCourses)
        {
            Console.WriteLine($"ID: {c.CourseId} - {c.Title}");
        }

        Console.Write("Enter Course ID to update: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            var course = student.EnrolledCourses.FirstOrDefault(c => c.CourseId == id);
            if (course != null)
            {
                Console.Write("Enter new progress % (0-100): ");
                if (int.TryParse(Console.ReadLine(), out int progress))
                {
                    student.UpdateProgress(course, progress);
                    Console.WriteLine("✓ Progress updated.");
                }
            }
            else
            {
                Console.WriteLine("✗ You are not enrolled in that course.");
            }
        }
    }
} 
