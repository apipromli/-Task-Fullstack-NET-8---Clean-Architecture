// using Microsoft.EntityFrameworkCore;
// using WebAppCleanArch.Application.Common.Interfaces;
// using WebAppCleanArch.Domain.Entities;
// using WebAppCleanArch.Infrastructure.Persistence.Context;

// namespace WebAppCleanArch.Infrastructure.Persistence.Repositories
// {
//     public class StudentRepository : IStudentRepository
//     {
//         private readonly ApplicationDbContext _context;

//         public StudentRepository(ApplicationDbContext context)
//         {
//             _context = context;
//         }

//         public async Task<List<Student>> GetAllAsync(string? search)
//         {
//             var query = _context.Students
//                 .Include(s => s.StudentCourses)
//                     .ThenInclude(sc => sc.Course)
//                 .AsQueryable();

//             if (!string.IsNullOrWhiteSpace(search))
//             {
//                 query = query.Where(s =>
//                     s.Name.Contains(search) ||
//                     s.Email.Contains(search) ||
//                     s.StudentCourses.Any(sc =>
//                         sc.Course.Name.Contains(search) ||
//                         sc.Course.CourseCode.Contains(search)));
//             }

//             return await query.ToListAsync();
//         }

//         public async Task<Student?> GetByIdAsync(int id)
//         {
//             return await _context.Students
//                 .Include(s => s.StudentCourses)
//                 .ThenInclude(sc => sc.Course)
//                 .FirstOrDefaultAsync(s => s.Id == id);
//         }

//         public Task<List<Course>> GetAllCoursesAsync()
//             => _context.Courses.ToListAsync();

//         public async Task CreateAsync(Student student, List<int> courseIds)
//         {
//             _context.Students.Add(student);
//             await _context.SaveChangesAsync();

//             foreach (var id in courseIds)
//             {
//                 _context.StudentCourses.Add(new StudentCourse
//                 {
//                     StudentId = student.Id,
//                     CourseId = id
//                 });
//             }

//             await _context.SaveChangesAsync();
//         }

//         public async Task UpdateAsync(Student student, List<int> courseIds)
//         {
//             _context.Update(student);

//             var oldCourses = _context.StudentCourses
//                 .Where(sc => sc.StudentId == student.Id);

//             _context.StudentCourses.RemoveRange(oldCourses);

//             foreach (var id in courseIds)
//             {
//                 _context.StudentCourses.Add(new StudentCourse
//                 {
//                     StudentId = student.Id,
//                     CourseId = id
//                 });
//             }

//             await _context.SaveChangesAsync();
//         }

//         public async Task DeleteAsync(int id)
//         {
//             var student = await _context.Students.FindAsync(id);
//             if (student != null)
//             {
//                 _context.Students.Remove(student);
//                 await _context.SaveChangesAsync();
//             }
//         }
//     }
// }
