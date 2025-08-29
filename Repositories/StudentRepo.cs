using Microsoft.EntityFrameworkCore;
using RepoDemo.Data;
using RepoDemo.Models;

namespace RepoDemo.Repositories
{
    public class StudentRepo : IStudentRepo
    {
        private readonly SchoolContext _schoolContext;

        public StudentRepo(SchoolContext schoolContext)
        {
            _schoolContext = schoolContext;
        }

        // Get all students
        public async Task<IEnumerable<Student>> GetAllStudentsAsync()
        {
            var students = await _schoolContext.StudentsDataSet
                .Include(s => s.Enrollments)
                .ThenInclude(e => e.Course)
                .ToListAsync();

            // Returns empty list if no students
            return students;
        }

        // Get a single student by ID
        public async Task<Student?> GetStudentByIdAsync(int id)
        {
            return await _schoolContext.StudentsDataSet
                .Include(s => s.Enrollments)
                .ThenInclude(e => e.Course)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        // Add a new student
        public async Task AddAsync(Student student)
        {
            await _schoolContext.StudentsDataSet.AddAsync(student);
            await _schoolContext.SaveChangesAsync();
        }

        // Update an existing student
        public async Task UpdateAsync(Student student)
        {
            _schoolContext.StudentsDataSet.Attach(student);
            _schoolContext.Entry(student).State = EntityState.Modified;

            await _schoolContext.SaveChangesAsync();
        }

        // Delete a student by ID
        public async Task DeleteAsync(int id)
        {
            var student = await _schoolContext.StudentsDataSet.FindAsync(id);
            if (student != null)
            {
                _schoolContext.StudentsDataSet.Remove(student);
                await _schoolContext.SaveChangesAsync();
            }
        }

    
    }
}

