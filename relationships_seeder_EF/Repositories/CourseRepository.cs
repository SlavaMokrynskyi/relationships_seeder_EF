using relationships_seeder_EF.Entities;

namespace relationships_seeder_EF.Repositories
{
    public class CourseRepository
    {
        private readonly AppDbContext _context;

        public CourseRepository(AppDbContext context)
        {
            _context = context;
        }

        public void AddCourse(Course entity)
        {
            _context.Courses.Add(entity);
            _context.SaveChanges();
        }
        public void EditCourse(Course entity)
        {
            _context.Courses.Update(entity);
            _context.SaveChanges();
        }
        public void DeleteCourse(int entityId)
        {
            var entity = _context.Courses.Find(entityId);
            if (entity != null)
            {
                _context.Courses.Remove(entity);
                _context.SaveChanges();
            }
        }

        public Course? GetById(int id)
        {
            return _context.Courses.Find(id);
        }
    }
}