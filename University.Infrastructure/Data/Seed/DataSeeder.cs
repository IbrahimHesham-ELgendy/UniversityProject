using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using University.Core.Entities;
using University.Core.Enums;
using University.Core.Identity;

namespace University.Infrastructure.Data.Seed;

public static class DataSeeder
{
    public static async Task SeedAsync(
        AppDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        await SeedRolesAsync(roleManager);
        await SeedFacultiesAsync(context);
        await SeedDepartmentsAsync(context);
        await SeedSemestersAsync(context);
        await SeedClassroomsAsync(context);
        await SeedProfessorsAsync(context, userManager);
        await SeedStudentsAsync(context, userManager);
        await SeedCoursesAsync(context);
        await SeedSchedulesAsync(context);
        await SeedEnrollmentsAsync(context);
    }

    // 1. Roles
    private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        string[] roles = ["Admin", "Professor", "Student"];

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    // 2. Faculties
    private static async Task SeedFacultiesAsync(AppDbContext context)
    {
        if (await context.Faculties.AnyAsync()) return;

        var faculties = new List<Faculty>
        {
            new()
            {
                Name = "Faculty of Engineering",
                Dean = "Dr. Ahmed Hassan",
                Description = "Engineering and Technology Faculty",
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Name = "Faculty of Medicine",
                Dean = "Dr. Sara Mohamed",
                Description = "Medical Sciences Faculty",
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Name = "Faculty of Commerce",
                Dean = "Dr. Omar Ali",
                Description = "Business and Commerce Faculty",
                CreatedAt = DateTime.UtcNow
            }
        };

        await context.Faculties.AddRangeAsync(faculties);
        await context.SaveChangesAsync();
    }

    // 3. Departments
    private static async Task SeedDepartmentsAsync(AppDbContext context)
    {
        if (await context.Departments.AnyAsync()) return;

        var engineeringFaculty = await context.Faculties
            .FirstAsync(f => f.Name == "Faculty of Engineering");

        var medicineFaculty = await context.Faculties
            .FirstAsync(f => f.Name == "Faculty of Medicine");

        var commerceFaculty = await context.Faculties
            .FirstAsync(f => f.Name == "Faculty of Commerce");

        var departments = new List<Department>
        {
            // Engineering
            new()
            {
                Name = "Computer Science",
                Description = "Computer Science and Programming",
                FacultyId = engineeringFaculty.Id,
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Name = "Information Systems",
                Description = "Information Systems and Databases",
                FacultyId = engineeringFaculty.Id,
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Name = "Artificial Intelligence",
                Description = "AI and Machine Learning",
                FacultyId = engineeringFaculty.Id,
                CreatedAt = DateTime.UtcNow
            },
            // Medicine
            new()
            {
                Name = "General Medicine",
                Description = "General Medical Practice",
                FacultyId = medicineFaculty.Id,
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Name = "Pharmacy",
                Description = "Pharmaceutical Sciences",
                FacultyId = medicineFaculty.Id,
                CreatedAt = DateTime.UtcNow
            },
            // Commerce
            new()
            {
                Name = "Accounting",
                Description = "Financial Accounting and Auditing",
                FacultyId = commerceFaculty.Id,
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Name = "Business Administration",
                Description = "Business Management and Administration",
                FacultyId = commerceFaculty.Id,
                CreatedAt = DateTime.UtcNow
            }
        };

        await context.Departments.AddRangeAsync(departments);
        await context.SaveChangesAsync();
    }

    // 4. Semesters
    private static async Task SeedSemestersAsync(AppDbContext context)
    {
        if (await context.Semesters.AnyAsync()) return;

        var semesters = new List<Semester>
        {
            new()
            {
                Name = "Fall 2024",
                AcademicYear = "2024-2025",
                Type = SemesterType.Fall,
                StartDate = new DateTime(2024, 9, 1),
                EndDate = new DateTime(2025, 1, 31),
                RegistrationStartDate = new DateTime(2024, 8, 1),
                RegistrationEndDate = new DateTime(2024, 8, 31),
                IsActive = false,
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Name = "Spring 2025",
                AcademicYear = "2024-2025",
                Type = SemesterType.Spring,
                StartDate = new DateTime(2025, 2, 1),
                EndDate = new DateTime(2025, 6, 30),
                RegistrationStartDate = new DateTime(2025, 1, 1),
                RegistrationEndDate = new DateTime(2025, 1, 31),
                IsActive = false,
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Name = "Fall 2025",
                AcademicYear = "2025-2026",
                Type = SemesterType.Fall,
                StartDate = new DateTime(2025, 9, 1),
                EndDate = new DateTime(2026, 1, 31),
                RegistrationStartDate = new DateTime(2025, 8, 1),
                RegistrationEndDate = new DateTime(2025, 8, 31),
                IsActive = true,   // ← الـ Active Semester
                CreatedAt = DateTime.UtcNow
            }
        };

        await context.Semesters.AddRangeAsync(semesters);
        await context.SaveChangesAsync();
    }

    // 5. Classrooms
    private static async Task SeedClassroomsAsync(AppDbContext context)
    {
        if (await context.Classrooms.AnyAsync()) return;

        var classrooms = new List<Classroom>
        {
            new()
            {
                Building = "Building A",
                Floor = 1,
                RoomNumber = "A101",
                Capacity = 50,
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Building = "Building A",
                Floor = 1,
                RoomNumber = "A102",
                Capacity = 40,
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Building = "Building A",
                Floor = 2,
                RoomNumber = "A201",
                Capacity = 60,
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Building = "Building B",
                Floor = 1,
                RoomNumber = "B101",
                Capacity = 100,
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Building = "Building B",
                Floor = 2,
                RoomNumber = "B201",
                Capacity = 80,
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Building = "Building C",
                Floor = 0,
                RoomNumber = "C001",
                Capacity = 200,
                CreatedAt = DateTime.UtcNow
            }
        };

        await context.Classrooms.AddRangeAsync(classrooms);
        await context.SaveChangesAsync();
    }

    // 6. Professors
    private static async Task SeedProfessorsAsync(
        AppDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        if (await context.Professors.AnyAsync()) return;

        var csDept = await context.Departments
            .FirstAsync(d => d.Name == "Computer Science");
        var isDept = await context.Departments
            .FirstAsync(d => d.Name == "Information Systems");
        var aiDept = await context.Departments
            .FirstAsync(d => d.Name == "Artificial Intelligence");

        var professorsData = new[]
        {
            new
            {
                User = new ApplicationUser
                {
                    FirstName = "Khaled",
                    LastName = "Mahmoud",
                    Email = "khaled.mahmoud@university.edu",
                    UserName = "khaled.mahmoud@university.edu",
                    PhoneNumber = "01012345678",
                    DateOfBirth = new DateTime(1975, 3, 15),
                    Gender = Gender.Male,
                    Address = "Cairo, Egypt",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                Professor = new Professor
                {
                    Specialization = "Software Engineering",
                    Salary = 15000m,
                    HireDate = new DateTime(2010, 9, 1),
                    Rank = ProfessorRank.Full,
                    IsActive = true,
                    DepartmentId = csDept.Id,
                    CreatedAt = DateTime.UtcNow
                }
            },
            new
            {
                User = new ApplicationUser
                {
                    FirstName = "Nadia",
                    LastName = "Ibrahim",
                    Email = "nadia.ibrahim@university.edu",
                    UserName = "nadia.ibrahim@university.edu",
                    PhoneNumber = "01112345678",
                    DateOfBirth = new DateTime(1980, 7, 20),
                    Gender = Gender.Female,
                    Address = "Alexandria, Egypt",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                Professor = new Professor
                {
                    Specialization = "Database Systems",
                    Salary = 12000m,
                    HireDate = new DateTime(2015, 2, 1),
                    Rank = ProfessorRank.Associate,
                    IsActive = true,
                    DepartmentId = isDept.Id,
                    CreatedAt = DateTime.UtcNow
                }
            },
            new
            {
                User = new ApplicationUser
                {
                    FirstName = "Youssef",
                    LastName = "Salah",
                    Email = "youssef.salah@university.edu",
                    UserName = "youssef.salah@university.edu",
                    PhoneNumber = "01212345678",
                    DateOfBirth = new DateTime(1985, 11, 5),
                    Gender = Gender.Male,
                    Address = "Giza, Egypt",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                Professor = new Professor
                {
                    Specialization = "Machine Learning",
                    Salary = 13000m,
                    HireDate = new DateTime(2018, 9, 1),
                    Rank = ProfessorRank.Assistant,
                    IsActive = true,
                    DepartmentId = aiDept.Id,
                    CreatedAt = DateTime.UtcNow
                }
            },
            new
            {
                User = new ApplicationUser
                {
                    FirstName = "Mona",
                    LastName = "Farouk",
                    Email = "mona.farouk@university.edu",
                    UserName = "mona.farouk@university.edu",
                    PhoneNumber = "01512345678",
                    DateOfBirth = new DateTime(1978, 4, 12),
                    Gender = Gender.Female,
                    Address = "Cairo, Egypt",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                Professor = new Professor
                {
                    Specialization = "Computer Networks",
                    Salary = 14000m,
                    HireDate = new DateTime(2012, 3, 1),
                    Rank = ProfessorRank.Associate,
                    IsActive = true,
                    DepartmentId = csDept.Id,
                    CreatedAt = DateTime.UtcNow
                }
            }
        };

        foreach (var data in professorsData)
        {
            var createResult = await userManager
                .CreateAsync(data.User, "Professor@123");

            if (createResult.Succeeded)
            {
                await userManager.AddToRoleAsync(data.User, "Professor");

                data.Professor.ApplicationUserId = data.User.Id;
                await context.Professors.AddAsync(data.Professor);
            }
        }

        await context.SaveChangesAsync();
    }

    // 7. Students
    private static async Task SeedStudentsAsync(
        AppDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        if (await context.Students.AnyAsync()) return;

        var csDept = await context.Departments
            .FirstAsync(d => d.Name == "Computer Science");
        var isDept = await context.Departments
            .FirstAsync(d => d.Name == "Information Systems");
        var aiDept = await context.Departments
            .FirstAsync(d => d.Name == "Artificial Intelligence");

        var studentsData = new[]
        {
            new
            {
                User = new ApplicationUser
                {
                    FirstName = "Ali",
                    LastName = "Hassan",
                    Email = "ali.hassan@student.university.edu",
                    UserName = "ali.hassan@student.university.edu",
                    PhoneNumber = "01023456789",
                    DateOfBirth = new DateTime(2002, 5, 10),
                    Gender = Gender.Male,
                    Address = "Cairo, Egypt",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                Student = new Student
                {
                    NationalId = "30205101234567",
                    Level = StudentLevel.Third,
                    Status = StudentStatus.Active,
                    GPA = 3.5m,
                    EnrollmentDate = new DateTime(2022, 9, 1),
                    DepartmentId = csDept.Id,
                    CreatedAt = DateTime.UtcNow
                }
            },
            new
            {
                User = new ApplicationUser
                {
                    FirstName = "Fatma",
                    LastName = "Ahmed",
                    Email = "fatma.ahmed@student.university.edu",
                    UserName = "fatma.ahmed@student.university.edu",
                    PhoneNumber = "01123456789",
                    DateOfBirth = new DateTime(2003, 8, 22),
                    Gender = Gender.Female,
                    Address = "Alexandria, Egypt",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                Student = new Student
                {
                    NationalId = "30308221234567",
                    Level = StudentLevel.Second,
                    Status = StudentStatus.Active,
                    GPA = 3.8m,
                    EnrollmentDate = new DateTime(2023, 9, 1),
                    DepartmentId = csDept.Id,
                    CreatedAt = DateTime.UtcNow
                }
            },
            new
            {
                User = new ApplicationUser
                {
                    FirstName = "Mohamed",
                    LastName = "Karim",
                    Email = "mohamed.karim@student.university.edu",
                    UserName = "mohamed.karim@student.university.edu",
                    PhoneNumber = "01223456789",
                    DateOfBirth = new DateTime(2001, 3, 5),
                    Gender = Gender.Male,
                    Address = "Giza, Egypt",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                Student = new Student
                {
                    NationalId = "30103051234567",
                    Level = StudentLevel.Fourth,
                    Status = StudentStatus.Active,
                    GPA = 2.9m,
                    EnrollmentDate = new DateTime(2021, 9, 1),
                    DepartmentId = isDept.Id,
                    CreatedAt = DateTime.UtcNow
                }
            },
            new
            {
                User = new ApplicationUser
                {
                    FirstName = "Nour",
                    LastName = "Samy",
                    Email = "nour.samy@student.university.edu",
                    UserName = "nour.samy@student.university.edu",
                    PhoneNumber = "01323456789",
                    DateOfBirth = new DateTime(2004, 1, 15),
                    Gender = Gender.Female,
                    Address = "Cairo, Egypt",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                Student = new Student
                {
                    NationalId = "30401151234567",
                    Level = StudentLevel.First,
                    Status = StudentStatus.Active,
                    GPA = 0.0m,
                    EnrollmentDate = new DateTime(2024, 9, 1),
                    DepartmentId = aiDept.Id,
                    CreatedAt = DateTime.UtcNow
                }
            },
            new
            {
                User = new ApplicationUser
                {
                    FirstName = "Omar",
                    LastName = "Tarek",
                    Email = "omar.tarek@student.university.edu",
                    UserName = "omar.tarek@student.university.edu",
                    PhoneNumber = "01423456789",
                    DateOfBirth = new DateTime(2002, 11, 30),
                    Gender = Gender.Male,
                    Address = "Mansoura, Egypt",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                Student = new Student
                {
                    NationalId = "30211301234567",
                    Level = StudentLevel.Third,
                    Status = StudentStatus.Active,
                    GPA = 3.2m,
                    EnrollmentDate = new DateTime(2022, 9, 1),
                    DepartmentId = csDept.Id,
                    CreatedAt = DateTime.UtcNow
                }
            }
        };

        foreach (var data in studentsData)
        {
            var createResult = await userManager
                .CreateAsync(data.User, "Student@123");

            if (createResult.Succeeded)
            {
                await userManager.AddToRoleAsync(data.User, "Student");

                data.Student.ApplicationUserId = data.User.Id;
                await context.Students.AddAsync(data.Student);
            }
        }

        await context.SaveChangesAsync();
    }

    // 8. Courses
    private static async Task SeedCoursesAsync(AppDbContext context)
    {
        if (await context.Courses.AnyAsync()) return;

        var csDept = await context.Departments
            .FirstAsync(d => d.Name == "Computer Science");
        var isDept = await context.Departments
            .FirstAsync(d => d.Name == "Information Systems");
        var aiDept = await context.Departments
            .FirstAsync(d => d.Name == "Artificial Intelligence");

        var activeSemester = await context.Semesters
            .FirstAsync(s => s.IsActive);

        var courses = new List<Course>
        {
            // CS Courses
            new()
            {
                Code = "CS101",
                Title = "Introduction to Programming",
                Description = "Basic programming concepts using C#",
                CreditHours = 3,
                Capacity = 40,
                DepartmentId = csDept.Id,
                SemesterId = activeSemester.Id,
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Code = "CS201",
                Title = "Data Structures",
                Description = "Arrays, LinkedLists, Trees, Graphs",
                CreditHours = 3,
                Capacity = 35,
                DepartmentId = csDept.Id,
                SemesterId = activeSemester.Id,
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Code = "CS301",
                Title = "Algorithms",
                Description = "Algorithm design and complexity",
                CreditHours = 3,
                Capacity = 30,
                DepartmentId = csDept.Id,
                SemesterId = activeSemester.Id,
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Code = "CS401",
                Title = "Software Engineering",
                Description = "SDLC, Design Patterns, Architecture",
                CreditHours = 3,
                Capacity = 30,
                DepartmentId = csDept.Id,
                SemesterId = activeSemester.Id,
                CreatedAt = DateTime.UtcNow
            },
            // IS Courses
            new()
            {
                Code = "IS101",
                Title = "Database Fundamentals",
                Description = "SQL, Relational Databases",
                CreditHours = 3,
                Capacity = 40,
                DepartmentId = isDept.Id,
                SemesterId = activeSemester.Id,
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Code = "IS201",
                Title = "Advanced Databases",
                Description = "NoSQL, Database Optimization",
                CreditHours = 3,
                Capacity = 30,
                DepartmentId = isDept.Id,
                SemesterId = activeSemester.Id,
                CreatedAt = DateTime.UtcNow
            },
            // AI Courses
            new()
            {
                Code = "AI101",
                Title = "Introduction to AI",
                Description = "AI concepts and applications",
                CreditHours = 3,
                Capacity = 35,
                DepartmentId = aiDept.Id,
                SemesterId = activeSemester.Id,
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Code = "AI201",
                Title = "Machine Learning",
                Description = "Supervised and Unsupervised Learning",
                CreditHours = 3,
                Capacity = 30,
                DepartmentId = aiDept.Id,
                SemesterId = activeSemester.Id,
                CreatedAt = DateTime.UtcNow
            }
        };

        await context.Courses.AddRangeAsync(courses);
        await context.SaveChangesAsync();

        // Prerequisites 
        var cs101 = await context.Courses.FirstAsync(c => c.Code == "CS101");
        var cs201 = await context.Courses.FirstAsync(c => c.Code == "CS201");
        var cs301 = await context.Courses.FirstAsync(c => c.Code == "CS301");
        var is101 = await context.Courses.FirstAsync(c => c.Code == "IS101");
        var is201 = await context.Courses.FirstAsync(c => c.Code == "IS201");
        var ai101 = await context.Courses.FirstAsync(c => c.Code == "AI101");

        var prerequisites = new List<CoursePrerequisite>
        {
            // CS201 يحتاج CS101
            new() { CourseId = cs201.Id, PrerequisiteCourseId = cs101.Id },
            // CS301 يحتاج CS201
            new() { CourseId = cs301.Id, PrerequisiteCourseId = cs201.Id },
            // IS201 يحتاج IS101
            new() { CourseId = is201.Id, PrerequisiteCourseId = is101.Id },
            // AI201 يحتاج AI101
            new() { CourseId = ai101.Id + 1, PrerequisiteCourseId = ai101.Id }
        };

        await context.CoursePrerequisites.AddRangeAsync(prerequisites);
        await context.SaveChangesAsync();
    }

    // 9. Schedules
    private static async Task SeedSchedulesAsync(AppDbContext context)
    {
        if (await context.Schedules.AnyAsync()) return;

        var cs101 = await context.Courses.FirstAsync(c => c.Code == "CS101");
        var cs201 = await context.Courses.FirstAsync(c => c.Code == "CS201");
        var cs301 = await context.Courses.FirstAsync(c => c.Code == "CS301");
        var is101 = await context.Courses.FirstAsync(c => c.Code == "IS101");
        var ai101 = await context.Courses.FirstAsync(c => c.Code == "AI101");

        var prof1 = await context.Professors
            .Include(p => p.ApplicationUser)
            .FirstAsync(p => p.ApplicationUser.Email ==
                "khaled.mahmoud@university.edu");

        var prof2 = await context.Professors
            .Include(p => p.ApplicationUser)
            .FirstAsync(p => p.ApplicationUser.Email ==
                "nadia.ibrahim@university.edu");

        var prof3 = await context.Professors
            .Include(p => p.ApplicationUser)
            .FirstAsync(p => p.ApplicationUser.Email ==
                "youssef.salah@university.edu");

        var prof4 = await context.Professors
            .Include(p => p.ApplicationUser)
            .FirstAsync(p => p.ApplicationUser.Email ==
                "mona.farouk@university.edu");

        var roomA101 = await context.Classrooms
            .FirstAsync(c => c.RoomNumber == "A101");
        var roomA102 = await context.Classrooms
            .FirstAsync(c => c.RoomNumber == "A102");
        var roomA201 = await context.Classrooms
            .FirstAsync(c => c.RoomNumber == "A201");
        var roomB101 = await context.Classrooms
            .FirstAsync(c => c.RoomNumber == "B101");
        var roomB201 = await context.Classrooms
            .FirstAsync(c => c.RoomNumber == "B201");

        var schedules = new List<Schedule>
        {
            new()
            {
                CourseId = cs101.Id,
                ProfessorId = prof1.Id,
                ClassroomId = roomB101.Id,
                Day = DayOfWeek.Sunday,
                StartTime = new TimeOnly(9, 0),
                EndTime = new TimeOnly(11, 0),
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                CourseId = cs101.Id,
                ProfessorId = prof1.Id,
                ClassroomId = roomB101.Id,
                Day = DayOfWeek.Tuesday,
                StartTime = new TimeOnly(9, 0),
                EndTime = new TimeOnly(11, 0),
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                CourseId = cs201.Id,
                ProfessorId = prof1.Id,
                ClassroomId = roomA201.Id,
                Day = DayOfWeek.Monday,
                StartTime = new TimeOnly(11, 0),
                EndTime = new TimeOnly(13, 0),
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                CourseId = cs301.Id,
                ProfessorId = prof4.Id,
                ClassroomId = roomA101.Id,
                Day = DayOfWeek.Wednesday,
                StartTime = new TimeOnly(9, 0),
                EndTime = new TimeOnly(11, 0),
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                CourseId = is101.Id,
                ProfessorId = prof2.Id,
                ClassroomId = roomB201.Id,
                Day = DayOfWeek.Sunday,
                StartTime = new TimeOnly(11, 0),
                EndTime = new TimeOnly(13, 0),
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                CourseId = is101.Id,
                ProfessorId = prof2.Id,
                ClassroomId = roomB201.Id,
                Day = DayOfWeek.Thursday,
                StartTime = new TimeOnly(9, 0),
                EndTime = new TimeOnly(11, 0),
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                CourseId = ai101.Id,
                ProfessorId = prof3.Id,
                ClassroomId = roomA102.Id,
                Day = DayOfWeek.Monday,
                StartTime = new TimeOnly(9, 0),
                EndTime = new TimeOnly(11, 0),
                CreatedAt = DateTime.UtcNow
            }
        };

        await context.Schedules.AddRangeAsync(schedules);
        await context.SaveChangesAsync();
    }

    // 10. Enrollments 
    private static async Task SeedEnrollmentsAsync(AppDbContext context)
    {
        if (await context.Enrollments.AnyAsync()) return;

        var activeSemester = await context.Semesters
            .FirstAsync(s => s.IsActive);

        var cs101 = await context.Courses.FirstAsync(c => c.Code == "CS101");
        var cs201 = await context.Courses.FirstAsync(c => c.Code == "CS201");
        var cs301 = await context.Courses.FirstAsync(c => c.Code == "CS301");
        var is101 = await context.Courses.FirstAsync(c => c.Code == "IS101");
        var ai101 = await context.Courses.FirstAsync(c => c.Code == "AI101");

        var ali = await context.Students
            .Include(s => s.ApplicationUser)
            .FirstAsync(s => s.ApplicationUser.Email ==
                "ali.hassan@student.university.edu");

        var fatma = await context.Students
            .Include(s => s.ApplicationUser)
            .FirstAsync(s => s.ApplicationUser.Email ==
                "fatma.ahmed@student.university.edu");

        var mohamed = await context.Students
            .Include(s => s.ApplicationUser)
            .FirstAsync(s => s.ApplicationUser.Email ==
                "mohamed.karim@student.university.edu");

        var nour = await context.Students
            .Include(s => s.ApplicationUser)
            .FirstAsync(s => s.ApplicationUser.Email ==
                "nour.samy@student.university.edu");

        var omar = await context.Students
            .Include(s => s.ApplicationUser)
            .FirstAsync(s => s.ApplicationUser.Email ==
                "omar.tarek@student.university.edu");

        var enrollments = new List<Enrollment>
        {
            // Ali → CS201 + CS301 (Third Level)
            new()
            {
                StudentId = ali.Id,
                CourseId = cs201.Id,
                SemesterId = activeSemester.Id,
                EnrollDate = DateTime.UtcNow,
                Status = EnrollmentStatus.Active
            },
            new()
            {
                StudentId = ali.Id,
                CourseId = cs301.Id,
                SemesterId = activeSemester.Id,
                EnrollDate = DateTime.UtcNow,
                Status = EnrollmentStatus.Active
            },
            // Fatma → CS101 (Second Level)
            new()
            {
                StudentId = fatma.Id,
                CourseId = cs101.Id,
                SemesterId = activeSemester.Id,
                EnrollDate = DateTime.UtcNow,
                Status = EnrollmentStatus.Active
            },
            // Mohamed → IS101 (Fourth Level)
            new()
            {
                StudentId = mohamed.Id,
                CourseId = is101.Id,
                SemesterId = activeSemester.Id,
                EnrollDate = DateTime.UtcNow,
                Status = EnrollmentStatus.Active
            },
            // Nour → AI101 (First Level)
            new()
            {
                StudentId = nour.Id,
                CourseId = ai101.Id,
                SemesterId = activeSemester.Id,
                EnrollDate = DateTime.UtcNow,
                Status = EnrollmentStatus.Active
            },
            // Omar → CS201 + CS301 (Third Level)
            new()
            {
                StudentId = omar.Id,
                CourseId = cs201.Id,
                SemesterId = activeSemester.Id,
                EnrollDate = DateTime.UtcNow,
                Status = EnrollmentStatus.Active
            },
            new()
            {
                StudentId = omar.Id,
                CourseId = cs101.Id,
                SemesterId = activeSemester.Id,
                EnrollDate = DateTime.UtcNow,
                Status = EnrollmentStatus.Active
            }
        };

        await context.Enrollments.AddRangeAsync(enrollments);
        await context.SaveChangesAsync();
    }
}