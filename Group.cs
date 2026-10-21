using System;
using System.Collections.Generic;

namespace StudentGrades
{
    public class Group
    {

        public Group() { Id = nextId++; }

        private static int nextId = 1;
        public int Id { get; private set; }

        public Group(Course course, Teacher teacher, int totalPlaces)
        {
            if (totalPlaces <= 0)
                throw new ArgumentException("Количество мест должно быть больше 0", nameof(totalPlaces));
            if (course == null) throw new ArgumentNullException("Поле не может быть пустым", nameof(course));
            if (teacher == null) throw new ArgumentNullException("Поле не может быть пустым", nameof(teacher));
            Id = nextId++;
            Course = course;
            Teacher = teacher;
            TotalPlaces = totalPlaces;
        }

        public int TotalPlaces { get; private set; } = 5;


        public int VacantPlaces => TotalPlaces - EnrolledStudents.Count;
        /*Подробная запись
         public int VacantPlaces
            {
                get { return TotalPlaces - EnrolledStudents.Count; }
            }
         */

        //Список зачисленных студентов
        public List<Student> EnrolledStudents { get; set; } = new List<Student>();

        public Teacher Teacher { get; set; }

        public Course Course { get; set; }
    }
}
