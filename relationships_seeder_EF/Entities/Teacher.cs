using System.ComponentModel.DataAnnotations;

namespace relationships_seeder_EF.Entities
{
    public class Teacher
    {
        [Key]
        public int Id { get; set; }
        [Required, MaxLength(100)]
        public required string Name { get; set; }
        [Required, MaxLength(100)]
        public required string Surname { get; set; }
        public DateTime BirthDate { get; set; }
        public ICollection<Course> Courses { get; set; } = new List<Course>();

        public override string ToString()
        {
            var courseNames = Courses.Any()
                ? string.Join(", ", Courses.Select(c => c.Name))
                : "No courses";

            return $"Teacher Id: {Id}, Name: {Name} {Surname}, BirthDate: {BirthDate:yyyy-MM-dd}, Courses: {courseNames}";
        }
    }
}
