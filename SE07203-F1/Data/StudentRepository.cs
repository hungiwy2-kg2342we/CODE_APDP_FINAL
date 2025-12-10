using Microsoft.EntityFrameworkCore;
using SE07203_F1.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace SE07203_F1.Data
{
    // Repository cụ thể cho Student
    public class StudentRepository : IRepository<Student>
    {
        private readonly ApplicationDbContext _context;

        public StudentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Student>> GetAllAsync()
        {
            // Logic Eager Loading (Include) nằm tại đây
            return await _context.Students
                .Include(s => s.Account)
                .Include(s => s.Department)
                .ToListAsync();
        }

        public async Task<Student> GetByIdAsync(int id)
        {
            return await _context.Students
                .Include(s => s.Account)
                .Include(s => s.Department)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task AddAsync(Student entity)
        {
            await _context.Students.AddAsync(entity);
        }

        public void Update(Student entity)
        {
            _context.Students.Update(entity);
        }

        public void Delete(Student entity)
        {
            _context.Students.Remove(entity);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}