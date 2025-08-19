using relationships_seeder_EF.Entities;
using System.ComponentModel.DataAnnotations;

namespace relationships_seeder_EF.Entities
{
    public class StudentCard
    {
        [Key]
        public int Id { get; set; }
        [Required, StringLength(9)]
        public required string CardNumber { get; set; }
        public DateTime IssueDate { get; set; }
        public int StudentId { get; set; }
        public Student? Student { get; set; }

        public override string ToString()
        {
            string studentName = Student != null ? $"{Student.Name} {Student.Surname}" : "No student assigned";
            return $"Card Id: {Id}, Number: {CardNumber}, IssueDate: {IssueDate:yyyy-MM-dd}, Student: {studentName}";
        }
    }
}
