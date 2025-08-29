using RepoDemo.Models;

namespace RepoDemo.Repositories
{
    public interface ITeacherRepo
    {
        Task<IEnumerable<Teacher>> GetAllAsync();
        Task<Teacher?> GetTeacherByIdAsync(int id);
        Task AddAsync(Teacher teacher);
        Task UpdateAsync(Teacher teacher);
        Task DeleteAsync(int id);
        Task SaveAsync();
    }
}
