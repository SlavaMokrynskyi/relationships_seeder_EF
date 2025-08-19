using relationships_seeder_EF.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace relationships_seeder_EF.Repositories
{
    public class StudentCardRepository
    {
        private readonly AppDbContext _context;

        public StudentCardRepository(AppDbContext context)
        {
            _context = context;
        }

        public void AddStudentCard(StudentCard entity)
        {
            _context.StudentCards.Add(entity);
            _context.SaveChanges();
        }
        public void EditStudentCard(StudentCard entity)
        {
            _context.StudentCards.Update(entity);
            _context.SaveChanges();
        }
        public void DeleteStudentCard(int entityId)
        {
            var entity = _context.StudentCards.Find(entityId);
            if (entity != null)
            {
                _context.StudentCards.Remove(entity);
                _context.SaveChanges();
            }
        }

        public StudentCard? GetById(int id)
        {
            return _context.StudentCards.Find(id);
        }
    }
}
