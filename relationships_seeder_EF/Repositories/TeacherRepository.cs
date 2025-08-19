using Microsoft.EntityFrameworkCore.ChangeTracking;
using relationships_seeder_EF.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace relationships_seeder_EF.Repositories
{
    public class TeacherRepository
    {
        private readonly AppDbContext _context;

        public TeacherRepository(AppDbContext context)
        {
            _context = context;
        }

        public void AddTeacher(Teacher entity)
        {
            _context.Teachers.Add(entity);
            _context.SaveChanges();
        }
        public void EditTeacher(Teacher entity)
        {
            _context.Teachers.Update(entity);
            _context.SaveChanges();
        }
        public void DeleteTeacher(int entityId)
        {
            var entity = _context.Teachers.Find(entityId);
            if(entity != null)
            {
                _context.Teachers.Remove(entity);
                _context.SaveChanges();
            }
        }

        public Teacher? GetById(int id)
        {
            return _context.Teachers.Find(id);
        }
    }
}
