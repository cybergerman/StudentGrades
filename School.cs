using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentGrades
{
    public class School
    {
        //Список студентов
        private List<Student> _students = new List<Student>();
        //email -> User. Пароли зарегистрированных пользователей хранятся здесь
        private Dictionary<string, User> _usersByEmail = new Dictionary<string, User>(StringComparer.OrdinalIgnoreCase);
        private List<Teacher> _teachers = new List<Teacher>();
        private Dictionary<int, Group> _groups = new Dictionary<int, Group>();
        private GradeList _gradeList = new GradeList();
        private Dictionary<string, Course> _courses = new Dictionary<string, Course>();
        public IReadOnlyDictionary<string, Course> Courses => _courses;
        public IReadOnlyDictionary<int, Group> Groups => _groups;

        public IReadOnlyDictionary<string, User> UsersByEmail => _usersByEmail;
        public List<Teacher> Teachers
        {
            get { return _teachers; }
        }

        private User RegisterUser(string name, string email, string password, UserRole role)
        {
            //Если email != null обрезать, иначе вернуть null
            email = email?.Trim();
            User newUser = null;
            //1. Валидация 
            EnsureUserCanBeRegistered(name, email, password);

            //2. Создаём объект в зависимости от роли
            if (role == UserRole.Student)
            {
                var student = new Student(name, email, password);
                _students.Add(student);
                newUser = student;
            }
            else if (role == UserRole.Teacher)
            {
                var teacher = new Teacher(name, email, password);
                _teachers.Add(teacher);
                newUser = teacher;
            }
            else
            {
                return null;
            }

            //3. Сохранение в общий словарь
            _usersByEmail[email] = newUser;

            return newUser;

        }

        /// <summary>
        /// Вызов ввода и валидации для регистрации студента.
        /// </summary>
        /// <returns>Вызывает метод регистрации и передаёт ему аргументы</returns>
        public Student RegisterStudent()
        {
            var (name, email, password) = ConsoleInput.AskUserData(_usersByEmail);
            if (name == null) return null;

            return RegisterStudent(name, email, password);
        }
        /// <summary>
        /// Регистрация студента. Создание Student.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="email"></param>
        /// <param name="password"></param>
        /// <returns>Вызов метода с созданием экземпляра Student</returns>
        public Student RegisterStudent(string name, string email, string password)
        {
            return RegisterUser(name, email, password, UserRole.Student) as Student;
        }
        public bool EnrollStudentToGroup(Student student, Group group)
        {
            if (student == null || group == null)
            {
                return false;
            }

            if (group.VacantPlaces < 1)
            {
                return false;
            }
            if (student.Groups.Contains(group))
            {
                return false;
            }
            student.AddGroup(group);
            group.AddStudent(student);
            return true;
        }

        public Teacher RegisterTeacher(string name, string email, string password)
        {
            return RegisterUser(name, email, password, UserRole.Teacher) as Teacher;
        }

        public Teacher RegisterTeacher()
        {
            var (name, email, password) = ConsoleInput.AskUserData(_usersByEmail);
            if (name == null) return null;

            return RegisterTeacher(name, email, password);
        }
        /// <summary>
        /// Добавить группу в список групп, назначить преподавателя группы
        /// </summary>
        /// <param name="group"></param>
        public void AddGroup(Group group)
        {
            if (group == null) return;
            _groups.Add(group.Id, group);

            group.Teacher.AddTaughtGroup(group);
        }
        /// <summary>
        /// Добавить новый курс в список курсов школы
        /// </summary>
        /// <param name="course"></param>
        public void AddCourse(Course course)
        {
            if (course == null) return;
            if (string.IsNullOrEmpty(course.Name)) return;
            if (!_courses.ContainsKey(course.Name))
            {
                _courses.Add(course.Name, course);
            }
        }

        /// <summary>
        /// Общая валидация ввода
        /// </summary>
        /// <param name="name"></param>
        /// <param name="email"></param>
        /// <param name="password"></param>
        /// <returns>Результат валидации</returns>
        private void EnsureUserCanBeRegistered(string name, string email, string password)
        {
            if (_usersByEmail.ContainsKey(email)) throw new ArgumentException("Ошибка. Этот email уже зарегистрирован");
            if (!InputValidator.IsValidEmail(email)) throw new ArgumentException("Ошибка. Введите email в формате: example@mail.ru");
            if (!InputValidator.IsValidName(name)) throw new ArgumentException("Ошибка. Введите имя в формате: Иван Иванов");
            if (!InputValidator.IsValidPassword(password)) throw new ArgumentException("Ошибка. Неверный пароль");
        }
        /// <summary>
        /// Проверяет email и password пользователя
        /// </summary>
        /// <param name="email"></param>
        /// <param name="password"></param>
        /// <returns>Авторизованный пользователь или null</returns>
        public User Authenticate(string email, string password)
        {
            email = email?.Trim();
            if (_usersByEmail.TryGetValue(email, out User user))
            {
                if (user.Password == password)
                {
                    return user;
                }
            }
            return null;
        }
        public bool AddGrade(Student student, Group group, int grade)
        {
            if (student == null || group == null || grade < 2 || grade > 5)
            {
                return false;
            }
            if (!group.EnrolledStudents.Contains(student))
            {
                return false;
            }
            _gradeList.AddGrade(student, group, grade);
            return true;
        }
        public List<int> GetGrades(Student student, Group group)
        {
            if (student == null || group == null) return new List<int>();
            if (!group.EnrolledStudents.Contains(student)) return new List<int>();
            return _gradeList.GetGrades(student, group);
        }
    }
}


