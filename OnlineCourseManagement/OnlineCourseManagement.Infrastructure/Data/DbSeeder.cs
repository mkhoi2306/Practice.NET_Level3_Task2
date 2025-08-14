using OnlineCourseManagement.Domain.Entities;
using OnlineCourseManagement.Domain.Enums;

namespace OnlineCourseManagement.Infrastructure.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            // Ensure database is created
            await context.Database.EnsureCreatedAsync();

            // Check if data already exists
            if (context.Instructors.Any())
                return; // Data already seeded

            // Create sample instructors
            var instructor1 = new Instructor
            {
                Id = Guid.NewGuid(),
                Name = "Dr. John Smith",
                Email = "john.smith@example.com",
                Bio = "Experienced software developer with 15+ years in web development and software architecture.",
                Specialization = "Web Development & Software Architecture"
            };

            var instructor2 = new Instructor
            {
                Id = Guid.NewGuid(),
                Name = "Prof. Sarah Johnson",
                Email = "sarah.johnson@example.com",
                Bio = "Data science expert with expertise in machine learning and artificial intelligence.",
                Specialization = "Data Science & Machine Learning"
            };

            var instructor3 = new Instructor
            {
                Id = Guid.NewGuid(),
                Name = "Mike Chen",
                Email = "mike.chen@example.com",
                Bio = "Mobile app developer specializing in iOS and Android development.",
                Specialization = "Mobile Development"
            };

            context.Instructors.AddRange(instructor1, instructor2, instructor3);
            await context.SaveChangesAsync();

            // Create sample students
            var student1 = new Student
            {
                Id = Guid.NewGuid(),
                Name = "Alice Brown",
                Email = "alice.brown@student.com",
                DateOfBirth = new DateTime(1995, 5, 15),
                PhoneNumber = "+1-555-0101"
            };

            var student2 = new Student
            {
                Id = Guid.NewGuid(),
                Name = "Bob Wilson",
                Email = "bob.wilson@student.com",
                DateOfBirth = new DateTime(1993, 8, 22),
                PhoneNumber = "+1-555-0102"
            };

            var student3 = new Student
            {
                Id = Guid.NewGuid(),
                Name = "Carol Davis",
                Email = "carol.davis@student.com",
                DateOfBirth = new DateTime(1997, 12, 3),
                PhoneNumber = "+1-555-0103"
            };

            context.Students.AddRange(student1, student2, student3);
            await context.SaveChangesAsync();

            // Create sample courses
            var course1 = new Course
            {
                Id = Guid.NewGuid(),
                Title = "Complete Web Development Bootcamp 2024",
                Description = "Learn HTML, CSS, JavaScript, React, Node.js and become a full-stack web developer. This comprehensive course covers everything from basics to advanced topics.",
                Price = 299.99m,
                Duration = 50,
                Level = "Beginner",
                Status = CourseStatus.Active,
                InstructorId = instructor1.Id
            };

            var course2 = new Course
            {
                Id = Guid.NewGuid(),
                Title = "Data Science with Python & Machine Learning",
                Description = "Master data analysis, visualization, and machine learning with Python. Includes pandas, numpy, scikit-learn, and TensorFlow.",
                Price = 399.99m,
                Duration = 75,
                Level = "Intermediate",
                Status = CourseStatus.InActive, // Instructor hasn't activated yet
                InstructorId = instructor2.Id
            };

            var course3 = new Course
            {
                Id = Guid.NewGuid(),
                Title = "iOS App Development with Swift",
                Description = "Build professional iOS apps using Swift and Xcode. Learn UI design, Core Data, networking, and App Store deployment.",
                Price = 199.99m,
                Duration = 40,
                Level = "Intermediate",
                Status = CourseStatus.Active,
                InstructorId = instructor3.Id
            };

            var course4 = new Course
            {
                Id = Guid.NewGuid(),
                Title = "Advanced React & Redux",
                Description = "Deep dive into React ecosystem with Redux, Context API, Hooks, and performance optimization techniques.",
                Price = 249.99m,
                Duration = 35,
                Level = "Advanced",
                Status = CourseStatus.InActive,
                InstructorId = instructor1.Id
            };

            context.Courses.AddRange(course1, course2, course3, course4);
            await context.SaveChangesAsync();

            // Create sample lessons for Course 1 (Web Development)
            var webLessons = new List<Lesson>
            {
                new Lesson
                {
                    Id = Guid.NewGuid(),
                    Title = "Introduction to Web Development",
                    Content = "Overview of web development, tools, and technologies. Understanding the client-server architecture.",
                    Duration = 45,
                    Order = 1,
                    CourseId = course1.Id
                },
                new Lesson
                {
                    Id = Guid.NewGuid(),
                    Title = "HTML Fundamentals",
                    Content = "Learn HTML structure, semantic elements, forms, and best practices for creating web pages.",
                    Duration = 60,
                    Order = 2,
                    CourseId = course1.Id
                },
                new Lesson
                {
                    Id = Guid.NewGuid(),
                    Title = "CSS Styling and Layout",
                    Content = "Master CSS selectors, box model, flexbox, grid, and responsive design techniques.",
                    Duration = 90,
                    Order = 3,
                    CourseId = course1.Id
                },
                new Lesson
                {
                    Id = Guid.NewGuid(),
                    Title = "JavaScript Basics",
                    Content = "Variables, functions, objects, arrays, and DOM manipulation with vanilla JavaScript.",
                    Duration = 120,
                    Order = 4,
                    CourseId = course1.Id
                },
                new Lesson
                {
                    Id = Guid.NewGuid(),
                    Title = "Introduction to React",
                    Content = "Components, JSX, props, state, and building your first React application.",
                    Duration = 100,
                    Order = 5,
                    CourseId = course1.Id
                }
            };

            // Create sample lessons for Course 2 (Data Science)
            var dataLessons = new List<Lesson>
            {
                new Lesson
                {
                    Id = Guid.NewGuid(),
                    Title = "Python for Data Science Setup",
                    Content = "Installing Python, Jupyter notebooks, and essential libraries for data science.",
                    Duration = 30,
                    Order = 1,
                    CourseId = course2.Id
                },
                new Lesson
                {
                    Id = Guid.NewGuid(),
                    Title = "NumPy and Pandas Fundamentals",
                    Content = "Working with arrays, DataFrames, data cleaning, and manipulation techniques.",
                    Duration = 80,
                    Order = 2,
                    CourseId = course2.Id
                },
                new Lesson
                {
                    Id = Guid.NewGuid(),
                    Title = "Data Visualization with Matplotlib",
                    Content = "Creating charts, plots, and visualizations to understand data patterns.",
                    Duration = 70,
                    Order = 3,
                    CourseId = course2.Id
                },
                new Lesson
                {
                    Id = Guid.NewGuid(),
                    Title = "Introduction to Machine Learning",
                    Content = "ML concepts, supervised vs unsupervised learning, and scikit-learn basics.",
                    Duration = 90,
                    Order = 4,
                    CourseId = course2.Id
                }
            };

            // Create sample lessons for Course 3 (iOS Development)
            var iosLessons = new List<Lesson>
            {
                new Lesson
                {
                    Id = Guid.NewGuid(),
                    Title = "Xcode and Swift Setup",
                    Content = "Setting up development environment, understanding Xcode interface and Swift basics.",
                    Duration = 40,
                    Order = 1,
                    CourseId = course3.Id
                },
                new Lesson
                {
                    Id = Guid.NewGuid(),
                    Title = "Swift Programming Fundamentals",
                    Content = "Variables, constants, functions, classes, and Swift-specific features.",
                    Duration = 85,
                    Order = 2,
                    CourseId = course3.Id
                },
                new Lesson
                {
                    Id = Guid.NewGuid(),
                    Title = "UIKit and Interface Builder",
                    Content = "Creating user interfaces, connecting outlets and actions, Auto Layout.",
                    Duration = 95,
                    Order = 3,
                    CourseId = course3.Id
                },
                new Lesson
                {
                    Id = Guid.NewGuid(),
                    Title = "Navigation and View Controllers",
                    Content = "Managing multiple screens, navigation controllers, and passing data between views.",
                    Duration = 75,
                    Order = 4,
                    CourseId = course3.Id
                }
            };

            context.Lessons.AddRange(webLessons);
            context.Lessons.AddRange(dataLessons);
            context.Lessons.AddRange(iosLessons);
            await context.SaveChangesAsync();

            // Create sample enrollments
            var enrollments = new List<Enrollment>
            {
                new Enrollment
                {
                    Id = Guid.NewGuid(),
                    StudentId = student1.Id,
                    CourseId = course1.Id,
                    EnrollmentDate = DateTime.UtcNow.AddDays(-30),
                    Status = "Active",
                    Progress = 60.5m
                },
                new Enrollment
                {
                    Id = Guid.NewGuid(),
                    StudentId = student1.Id,
                    CourseId = course3.Id,
                    EnrollmentDate = DateTime.UtcNow.AddDays(-15),
                    Status = "Active",
                    Progress = 25.0m
                },
                new Enrollment
                {
                    Id = Guid.NewGuid(),
                    StudentId = student2.Id,
                    CourseId = course1.Id,
                    EnrollmentDate = DateTime.UtcNow.AddDays(-45),
                    Status = "Completed",
                    Progress = 100.0m
                },
                new Enrollment
                {
                    Id = Guid.NewGuid(),
                    StudentId = student3.Id,
                    CourseId = course3.Id,
                    EnrollmentDate = DateTime.UtcNow.AddDays(-7),
                    Status = "Active",
                    Progress = 10.0m
                }
            };

            context.Enrollments.AddRange(enrollments);
            await context.SaveChangesAsync();

            Console.WriteLine("Database seeded successfully!");
        }
    }
}
