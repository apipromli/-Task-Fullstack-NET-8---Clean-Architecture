using WebAppCleanArch.Application.Common.Interfaces;
using WebAppCleanArch.Domain.Entities;

namespace WebAppCleanArch.Application.Students
{
    public class StudentService
    {
        private readonly IStudentRepository _repo;

        public StudentService(IStudentRepository repo)
        {
            _repo = repo;
        }

        public Task<List<Student>> GetStudentsAsync(string? search)
            => _repo.GetAllAsync(search);

        public Task<Student?> GetStudentAsync(int id)
            => _repo.GetByIdAsync(id);

        public Task<List<Course>> GetCoursesAsync()
            => _repo.GetAllCoursesAsync();

        public Task CreateAsync(Student student, List<int> courseIds)
            => _repo.CreateAsync(student, courseIds);

        public Task UpdateAsync(Student student, List<int> courseIds)
            => _repo.UpdateAsync(student, courseIds);

        public Task DeleteAsync(int id)
            => _repo.DeleteAsync(id);
    }
}
