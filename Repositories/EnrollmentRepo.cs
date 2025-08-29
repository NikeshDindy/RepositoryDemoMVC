using Microsoft.EntityFrameworkCore;
using RepoDemo.Data;
using RepoDemo.Models;

namespace RepoDemo.Repositories
{
    public class EnrollmentRepo : IEnrollment
    {
        public SchoolContext _schoolContext;

        public EnrollmentRepo(SchoolContext schoolContext)
        {
            _schoolContext = schoolContext;
        }
        public async Task<IEnumerable<Enrollment>> GetAllAsync()
        {
            var getlist = await _schoolContext.EnrollmentsDataSet
                .Include(e => e.Student)
                .Include(e  => e.Course)
                .ToListAsync();
            return getlist;
        }
        public async Task<Enrollment?> GetByIdAsync(int id)
        {
            Enrollment? found = await _schoolContext.EnrollmentsDataSet
            .Include(e => e.Student)    // load Student too
            .Include(e => e.Course)     // load Course too
            .FirstOrDefaultAsync(e => e.Enrollid == id);
            return found;
        }
        public async Task AddEnroll(Enrollment enrollment)
        {
            await _schoolContext.EnrollmentsDataSet.AddAsync(enrollment);
            await _schoolContext.SaveChangesAsync();
        }
        public async Task UpdateAsync(Enrollment enrollment)
        {
            //_schoolContext.EnrollmentsDataSet.Attach(enrollment);
            //_schoolContext.Entry(enrollment).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            _schoolContext.EnrollmentsDataSet.Update(enrollment);
            await _schoolContext.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            Enrollment? found = await _schoolContext.EnrollmentsDataSet.FindAsync(id);
            if(found != null)
            {
                _schoolContext.EnrollmentsDataSet.Remove(found);
                await _schoolContext.SaveChangesAsync();
            }
        }
        public async Task SaveAsync()
        {
            await _schoolContext.SaveChangesAsync();
        }
    }
}
