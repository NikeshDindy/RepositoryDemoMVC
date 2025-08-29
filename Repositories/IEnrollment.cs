using RepoDemo.Models;

namespace RepoDemo.Repositories
{
    public interface IEnrollment
    {
        Task<IEnumerable<Enrollment>> GetAllAsync();
        Task<Enrollment?> GetByIdAsync(int id);
        Task AddEnroll(Enrollment enrollment);
        Task UpdateAsync(Enrollment enrollment);
        Task DeleteAsync(int id);
        Task SaveAsync();
    }
}
