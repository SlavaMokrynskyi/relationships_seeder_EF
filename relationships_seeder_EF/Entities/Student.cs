using System.ComponentModel.DataAnnotations;

namespace relationships_seeder_EF.Entities
{
    public class Student
    {
        [Key]
        public int Id { get; set; }
        [Required,MaxLength(50)]
        public required string Name { get; set; }
        [Required, MaxLength(50)]
        public required string Surname { get; set; }
        public DateTime BirthDate { get; set; }
        public StudentCard? StudentCard { get; set; }
        public virtual ICollection<Course> Courses { get; set; } = new List<Course>();

        public override string ToString()
        {
            string cardInfo = StudentCard != null
                ? StudentCard.CardNumber
                : "No card assigned";

            string coursesInfo = Courses.Any()
                ? string.Join(", ", Courses.Select(c => c.Name))
                : "No courses";

            return $"Student Id: {Id}, Name: {Name} {Surname}, BirthDate: {BirthDate:yyyy-MM-dd}, Card: {cardInfo}, Courses: {coursesInfo}";
        }
    }
}
