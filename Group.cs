using System;
using System.Collections.Generic;

namespace StudentGrades
{
    public class Group
    {                
        private static int _nextId = 1;
        public int Id { get; private set; }
        public Group(Course course, Teacher teacher, int totalPlaces)
        {
            if (totalPlaces <= 0)
                throw new ArgumentException("Количество мест должно быть больше 0", nameof(totalPlaces));
            if (course == null) throw new ArgumentNullException("Поле не может быть пустым", nameof(course));
            if (teacher == null) throw new ArgumentNullException("Поле не может быть пустым", nameof(teacher));
            Id = _nextId++;
            Course = course;
            Teacher = teacher;
            TotalPlaces = totalPlaces;
        }

        public int TotalPlaces { get; private set; } = 5;
        public int VacantPlaces => TotalPlaces - EnrolledStudents.Count;
        
        //Список зачисленных студентов
        private List<Student> _enrolledStudents  = new List<Student>();

        public IReadOnlyList<Student> EnrolledStudents => _enrolledStudents;

        internal void AddStudent(Student student)
        {
            _enrolledStudents.Add(student);
        }
        public Teacher Teacher { get; set; }
        public Course Course { get; set; }
    }
}
