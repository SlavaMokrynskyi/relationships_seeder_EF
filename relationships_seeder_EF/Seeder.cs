using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using relationships_seeder_EF.Entities;

namespace relationships_seeder_EF
{
    public class Seeder
    {
        public static void Seed(AppDbContext context)
        {
            try
            {
                context.Database.Migrate();
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Can't connect to database");
                throw new Exception(ex.Message);
            }

            if (!context.Teachers.Any())
            {
                var teacher1 = new Teacher
                {
                    Name = "John",
                    Surname = "Doe",
                    BirthDate = new DateTime(1980, 5, 15)
                };
                var teacher2 = new Teacher
                {
                    Name = "Joshua",
                    Surname = "Walter",
                    BirthDate = new DateTime(1991, 5, 7)
                };

                context.Teachers.AddRange(teacher1, teacher2);
                context.SaveChanges();
            }

            if (!context.Courses.Any())
            {
                var teachers = context.Teachers.ToList();

                var course1 = new Course { Name = "Mathematics", TeacherId = teachers[0].Id };
                var course2 = new Course { Name = "Physics", TeacherId = teachers[0].Id };
                var course3 = new Course { Name = "English", TeacherId = teachers[1].Id };
                var course4 = new Course { Name = "Literature", TeacherId = teachers[1].Id };

                context.Courses.AddRange(course1, course2, course3, course4);
                context.SaveChanges();
            }
            if (!context.Students.Any())
            {
                var students = new List<Student>
                {
                    new Student
                    {
                        Name = "Alice",
                        Surname = "Smith",
                        BirthDate = new DateTime(2000, 3, 10),
                        StudentCard = new StudentCard
                        {
                            CardNumber = "123456789",
                            IssueDate = new DateTime(2028, 10, 21)
                        }
                    },
                    new Student
                    {
                        Name = "Bob",
                        Surname = "Johnson",
                        BirthDate = new DateTime(2001, 4, 20),
                        StudentCard = new StudentCard
                        {
                            CardNumber = "123444819",
                            IssueDate = new DateTime(2029, 12, 10)
                        }
                    },
                    new Student
                    {
                        Name = "Charlie",
                        Surname = "Brown",
                        BirthDate = new DateTime(2002, 5, 15),
                        StudentCard = new StudentCard
                        {
                            CardNumber = "987654321",
                            IssueDate = new DateTime(2030, 1, 5)
                        }
                    },
                    new Student
                    {
                        Name = "Diana",
                        Surname = "White",
                        BirthDate = new DateTime(2003, 6, 25),
                        StudentCard = new StudentCard
                        {
                            CardNumber = "876543219",
                            IssueDate = new DateTime(2031, 2, 10)
                        }
                    },
                    new Student
                    {
                        Name = "Ethan",
                        Surname = "Black",
                        BirthDate = new DateTime(2000, 3, 10),
                        StudentCard = new StudentCard
                        {
                            CardNumber = "112233445",
                            IssueDate = new DateTime(2028, 10, 21)
                        }
                    },
                };

                context.Students.AddRange(students);
                context.SaveChanges();

                var courses = context.Courses.ToList();
                var math = courses.FirstOrDefault(c => c.Name == "Mathematics");
                var physics = courses.FirstOrDefault(c => c.Name == "Physics");
                var english = courses.FirstOrDefault(c => c.Name == "English");
                var literature = courses.FirstOrDefault(c => c.Name == "Literature");

                foreach (var student in students)
                {
                    int index = students.IndexOf(student);

                    if (index % 2 == 0)
                    {
                        if (math != null) student.Courses.Add(math);
                        if (physics != null) student.Courses.Add(physics);
                    }
                    else 
                    {
                        if (english != null) student.Courses.Add(english);
                        if (literature != null) student.Courses.Add(literature);
                    }
                }

                context.SaveChanges();
            }

            Console.WriteLine("Seeding completed successfully!");
        }
    }
}
