using LMS.Domain.Entities;

namespace LMS.Infrastructure.Repositories;

public interface IModuleRepository
{
    Task<Module> AddAsync(Module m);
    Task<IEnumerable<Module>> GetByCourseAsync(int courseId);
    Task<Module?> GetByIdAsync(int id);
    Task UpdateAsync(Module m);
    Task DeleteAsync(Module m);
}
