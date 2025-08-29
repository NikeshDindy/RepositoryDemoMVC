using Microsoft.EntityFrameworkCore;
using RepoDemo.Data;
using RepoDemo.Models;

namespace RepoDemo.Repositories
{
    public class CourseRepo : ICourse
    {
        private readonly SchoolContext _context;

        public CourseRepo(SchoolContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Course>> GetAllAsync()
        {
            return await _context.CoursesDataSet.ToListAsync();
        }

        public async Task<Course?> GetByIdAsync(int id)
        {
            return await _context.CoursesDataSet.FindAsync(id);
        }

        public async Task AddAsync(Course course)
        {
            await _context.CoursesDataSet.AddAsync(course);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Course course)
        {
            _context.CoursesDataSet.Update(course);
            await _context.SaveChangesAsync();
            //await Task.CompletedTask; // no await needed, but keeps async signature
        }

        public async Task DeleteAsync(int id)
        {
            var course = await _context.CoursesDataSet.FindAsync(id);
            if (course != null)
            {
                _context.CoursesDataSet.Remove(course);
                await _context.SaveChangesAsync();
            }
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
