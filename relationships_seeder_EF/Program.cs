using Microsoft.EntityFrameworkCore;
using relationships_seeder_EF;
using relationships_seeder_EF.Entities;
using relationships_seeder_EF.Repositories;

class Program
{
    static void Main()
    {
        using var context = new AppDbContext();

        Seeder.Seed(context);

        var teacherRepo = new TeacherRepository(context);
        var courseRepo = new CourseRepository(context);
        var studentRepo = new StudentRepository(context);
        var studentCardRepo = new StudentCardRepository(context);

        foreach (var teacher in context.Teachers.Include(t => t.Courses))
        {
            Console.WriteLine(teacher);
        }

        foreach (var course in context.Courses.Include(c => c.Teacher).Include(c => c.Students))
        {
            Console.WriteLine(course);
        }

        foreach (var student in context.Students.Include(s => s.StudentCard).Include(s => s.Courses))
        {
            Console.WriteLine(student);
        }

        var newStudent = new Student
        {
            Name = "Frank",
            Surname = "Green",
            BirthDate = new DateTime(2004, 7, 10),
            StudentCard = new StudentCard
            {
                CardNumber = "555555555",
                IssueDate = DateTime.Now
            }
        };
        studentRepo.AddStudent(newStudent);
        Console.WriteLine("Added new student: " + newStudent);

        var mathCourse = context.Courses.First(c => c.Name == "Mathematics");
        newStudent.Courses.Add(mathCourse);
        studentRepo.EditStudent(newStudent);
        Console.WriteLine("Student after adding course: " + studentRepo.GetById(newStudent.Id));

        studentRepo.DeleteStudent(newStudent.Id);
        Console.WriteLine("Deleted student. Exists? " + (studentRepo.GetById(newStudent.Id) != null));
    }
}
