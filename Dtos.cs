using System.Collections.Generic;
namespace StudentGrades
{
    public class AdminDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }
    public class StudentDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }
    public class TeacherDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<string> Specializations { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }
    public class CourseDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }

    public class GroupDto
    {
        public int Id { get; set; }
        public string CourseName { get; set; }
        public int TeacherId { get; set; }
        public int TotalPlaces { get; set; }
        public List<int> EnrolledStudentIds { get; set; } = new List<int>();
    }

    public class GradeEntryDto
    {
        public int StudentId { get; set; }
        public int GroupId { get; set; }
        public List<int> Grades { get; set; } = new List<int>();
    }

    public class SchoolDto
    {
        public List<AdminDto> Admins { get; set; } = new List<AdminDto>();
        public List<StudentDto> Students { get; set; } = new List<StudentDto>();
        public List<TeacherDto> Teachers { get; set; } = new List<TeacherDto>();
        public List<CourseDto> Courses { get; set; } = new List<CourseDto>();
        public List<GroupDto> Groups { get; set; } = new List<GroupDto>();
        public List<GradeEntryDto> Grades { get; set; } = new List<GradeEntryDto>();
        public List<string> AvailableSpecializations { get; set; } = new List<string>();
    }
}
