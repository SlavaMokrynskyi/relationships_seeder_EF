using relationships_seeder_EF.Entities;

namespace relationships_seeder_EF.Repositories
{
    public class StudentRepository
    {
        private readonly AppDbContext _context;

        public StudentRepository(AppDbContext context)
        {
            _context = context;
        }

        public void AddStudent(Student entity)
        {
            _context.Students.Add(entity);
            _context.SaveChanges();
        }
        public void EditStudent(Student entity)
        {
            _context.Students.Update(entity);
            _context.SaveChanges();
        }
        public void DeleteStudent(int entityId)
        {
            var entity = _context.Students.Find(entityId);
            if (entity != null)
            {
                _context.Students.Remove(entity);
                _context.SaveChanges();
            }
        }

        public Student? GetById(int id)
        {
            return _context.Students.Find(id);
        }
    }
}
