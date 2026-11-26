using System;
using System.Collections.Generic;

namespace StudentGrades
{
    /// <summary>
    /// Группа - предмет, преподаватель, кол-во мест. 
    /// Студенты записываются в группы на интересующий их предмет.
    /// </summary>
    public class Group
    {
        private static int _nextId = 1;

        /// <summary>
        /// Идентификационный номер группы.
        /// </summary>
        public int Id { get; private set; }

        /// <summary>
        /// Пользовательский конструктор для инициализации
        /// нового экземпляра Group
        /// </summary>
        /// <param name="course">Предмет группы</param>
        /// <param name="teacher">Преподаватель группы</param>
        /// <param name="totalPlaces">Всего мест в группе</param>
        /// <param name="id">Необязательный id, используется для сохранения/загрузки</param>
        /// <exception cref="ArgumentException">Количество мест должно быть больше 0</exception>
        /// <exception cref="ArgumentNullException">Поле не может быть пустым.</exception>
        internal Group(Course course, Teacher teacher, int totalPlaces, int? id = null)
        {
            if (totalPlaces <= 0)
            {
                throw new ArgumentException("Количество мест должно быть больше 0", nameof(totalPlaces));
            }
            if (course == null)
            {
                throw new ArgumentNullException(nameof(course), "Поле не может быть пустым");
            }
            if (teacher == null)
            {
                throw new ArgumentNullException(nameof(teacher), "Поле не может быть пустым");
            }

            if (id.HasValue)
            {
                Id = id.Value;
                if (_nextId <= Id)
                {
                    _nextId = Id + 1;
                }
            }
            else
            {
                Id = _nextId++;
            }

            Course = course;
            Teacher = teacher;
            TotalPlaces = totalPlaces;
        }

        /// <summary>
        /// Всего мест в группе.
        /// </summary>
        public int TotalPlaces { get; private set; }

        /// <summary>
        /// Свободные места в группе.
        /// </summary>
        public int VacantPlaces => TotalPlaces - EnrolledStudents.Count;

        private List<Student> _enrolledStudents = new List<Student>();

        /// <summary>
        /// Список студентов зачисленных в группу.
        /// </summary>
        public IReadOnlyList<Student> EnrolledStudents => _enrolledStudents.AsReadOnly();

        /// <summary>
        /// Связывание студента с группой. 
        /// Добавление студента в список зачисленных студентов.
        /// </summary>        
        internal void AddStudent(Student student)
        {
            _enrolledStudents.Add(student);
        }

        /// <summary>
        /// Преподаватель группы.
        /// </summary>
        public Teacher Teacher { get; private set; }

        /// <summary>
        /// Предмет группы.
        /// </summary>
        public Course Course { get; private set; }
    }
}
