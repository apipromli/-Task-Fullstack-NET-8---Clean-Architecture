using System.Reflection.Metadata;
using WebAppCleanArch.Domain.Entities;

namespace WebAppCleanArch.Domain.Seeds;

public static class StudentSeed
{
    public static List<Student> Students()
    {
        var math = new Course
        {
            Name = "Matematika",
            CourseCode = "MATH101"
        };

        var phys = new Course
        {
            Name = "Fisika",
            CourseCode = "PHYS101"
        };

        var student = new Student
        {
            Name = "Ade",
            Email = "ade@gmail.com",
            Age = 25,
            StudentCourses = new List<StudentCourse>
            {
                new StudentCourse { Course = math },
                new StudentCourse { Course = phys }
            }
        };

        return new List<Student> { student };
    }
}
