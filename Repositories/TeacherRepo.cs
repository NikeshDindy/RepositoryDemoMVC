using Microsoft.EntityFrameworkCore;
using RepoDemo.Data;
using RepoDemo.Models;

namespace RepoDemo.Repositories
{
    public class TeacherRepo : ITeacherRepo
    {
        public readonly SchoolContext _schoolContext;

        public TeacherRepo(SchoolContext context)
        {
               _schoolContext = context;
        }

        public async Task<IEnumerable<Teacher>> GetAllAsync()
        {
            var getlist = await _schoolContext.TeachersDataSet.ToListAsync();
            //return getlist.Count == 0 ? null : getlist;
            //if (!getlist.Any())
            //{
            //    Console.WriteLine("Student table is empty");
            //}
            return getlist;
        }

        public async Task<Teacher?> GetTeacherByIdAsync(int id)
        {
            Teacher? found = await _schoolContext.TeachersDataSet.FirstOrDefaultAsync(s => s.Id == id);
            return found;
        }

        public async Task AddAsync(Teacher teacher)
        {
            await _schoolContext.TeachersDataSet.AddAsync(teacher);
            await _schoolContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(Teacher teacher)
        {
            _schoolContext.TeachersDataSet.Attach(teacher);
            _schoolContext.Entry(teacher).State = EntityState.Modified;

            await _schoolContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            Teacher? found = await _schoolContext.TeachersDataSet.FindAsync(id);
            if (found != null)
            {
                _schoolContext.TeachersDataSet.Remove(found);
                await _schoolContext.SaveChangesAsync();
            }
        }

        public async Task SaveAsync()
        {
            await _schoolContext.SaveChangesAsync();
        }
    }
}
