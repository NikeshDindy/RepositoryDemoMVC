using RepoDemo.Models;

namespace RepoDemo.Repositories
{
    public interface ICourse
    {
        Task<IEnumerable<Course>> GetAllAsync();
        Task<Course?> GetByIdAsync(int id);
        Task AddAsync(Course course);
        Task UpdateAsync(Course course);
        Task DeleteAsync(int id);
        Task SaveAsync();
    }
}
