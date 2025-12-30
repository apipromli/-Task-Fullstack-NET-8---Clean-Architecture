using WebAppCleanArch.Domain.Entities;

namespace WebAppCleanArch.Application.Common.Interfaces
{
    public interface IStudentRepository
    {
        Task<List<Student>> GetAllAsync(string? search);
        Task<Student?> GetByIdAsync(int id);
        Task<List<Course>> GetAllCoursesAsync();
        Task CreateAsync(Student student, List<int> courseIds);
        Task UpdateAsync(Student student, List<int> courseIds);
        Task DeleteAsync(int id);
    }
}
