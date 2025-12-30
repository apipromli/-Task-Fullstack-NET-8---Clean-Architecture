using Microsoft.EntityFrameworkCore;
using WebAppCleanArch.Application.Common.Interfaces;
using WebAppCleanArch.Domain.Entities;
using WebAppCleanArch.Infrastructure.Persistence.Context;

namespace WebAppCleanArch.Infrastructure.Data
{
    public class StudentRepository : IStudentRepository
    {
        private readonly ApplicationDbContext _context;

        public StudentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

     public async Task<List<Student>> GetAllAsync(string? search)
{
    var query = _context.Students
        .Include(s => s.StudentCourses)
            .ThenInclude(sc => sc.Course)
        .AsQueryable();

    if (!string.IsNullOrWhiteSpace(search))
    {
        query = query.Where(s =>
            s.Name.Contains(search) ||
            s.Email.Contains(search) ||
            s.StudentCourses.Any(sc =>
                sc.Course.Name.Contains(search)
            )
        );
    }

    return await query.ToListAsync();
}


        // ================= GET STUDENT BY ID =================
        public async Task<Student?> GetByIdAsync(int id)
        {
            return await _context.Students
                .Include(s => s.StudentCourses)
                    .ThenInclude(sc => sc.Course)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        // ================= GET ALL COURSES =================
        public async Task<List<Course>> GetAllCoursesAsync()
        {
            return await _context.Courses.ToListAsync();
        }

        // ================= CREATE STUDENT =================
        public async Task CreateAsync(Student student, List<int> courseIds)
        {
            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            foreach (var courseId in courseIds)
            {
                _context.StudentCourses.Add(new StudentCourse
                {
                    StudentId = student.Id,
                    CourseId = courseId
                });
            }

            await _context.SaveChangesAsync();
        }

        // ================= UPDATE STUDENT =================
        public async Task UpdateAsync(Student student, List<int> courseIds)
        {
            _context.Students.Update(student);

            var existingCourses = _context.StudentCourses
                .Where(sc => sc.StudentId == student.Id);

            _context.StudentCourses.RemoveRange(existingCourses);

            foreach (var courseId in courseIds)
            {
                _context.StudentCourses.Add(new StudentCourse
                {
                    StudentId = student.Id,
                    CourseId = courseId
                });
            }

            await _context.SaveChangesAsync();
        }

        // ================= DELETE STUDENT =================
        public async Task DeleteAsync(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) return;

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
        }
    }
}
