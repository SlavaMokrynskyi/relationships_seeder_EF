using System.ComponentModel.DataAnnotations;

namespace relationships_seeder_EF.Entities
{
    public class Course
    {
        [Key]
        public int Id { get; set; }
        [Required, MaxLength(100)]
        public required string Name { get; set; }
        public int TeacherId { get; set; }
        public Teacher? Teacher { get; set; }
        public virtual ICollection<Student> Students { get; set; } = new List<Student>();

    public override string ToString()
        {
            string teacherName = Teacher != null ? $"{Teacher.Name} {Teacher.Surname}" : "No teacher assigned";

            string studentsInfo = Students.Any()
                ? string.Join(", ", Students.Select(s => $"{s.Name} {s.Surname}"))
                : "No students";

            return $"Course Id: {Id}, Name: {Name}, Teacher: {teacherName}, Students: {studentsInfo}";
        }
    }
}
