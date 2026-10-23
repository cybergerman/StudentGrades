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
        public List<Teacher> Teachers
        {
            get { return _teachers; }
        }

        private string AskEmail()
        {
            string email, input;
            do
            {
                Console.WriteLine("Введите адрес электронной почты в формате example@mail.ru");
                email = Console.ReadLine().Trim();
                while (_usersByEmail.ContainsKey(email))
                {
                    Console.WriteLine("Этот адрес уже используется в системе");
                    Console.WriteLine("1. Ввести другой email");
                    Console.WriteLine("2. Прервать регистрацию");
                    input = Console.ReadLine();
                    switch (input)
                    {
                        case "1":
                            Console.WriteLine("Введите email");
                            email = Console.ReadLine().Trim(); break;
                        case "2": return null;
                        default: Console.WriteLine("Неверный ввод"); break;
                    }
                }

            }
            while (!InputValidator.IsValidEmail(email));

            return email;
        }

        private string AskName()
        {
            string name;
            do
            {
                Console.WriteLine("Введите своё имя в формате: Иван Иванов.");
                Console.WriteLine("Имя от 6 до 25 символов. Не используйте спецсимволы.");
                name = Console.ReadLine();
            } while (!InputValidator.IsValidName(name));

            return name;
        }
        private string AskPassword()
        {
            string password;
            do
            {
                Console.WriteLine("Установите пароль в формате 8-20 символов. Не используйте спецсимволы.");
                password = Console.ReadLine();
            } while (!InputValidator.IsValidPassword(password));
            return password;
        }
        /// <summary>
        /// Сбор данных в одном методе 
        /// </summary>
        /// <returns>Кортеж пользовательских данных</returns>
        private (string name, string email, string password) AskUserData()
        {
            string email = AskEmail();
            if (email == null) return (null, null, null); //Прервали ввод
            string name = AskName();
            string password = AskPassword();
            return (name, email, password);
        }


        private User RegisterUser(string name, string email, string password, UserRole role)
        {
            //Если email != null обрезать, иначе вернуть null
            email = email?.Trim();
            User newUser = null;
            //1. Валидация 
            if (!ValidateUserData(name, email, password)) return null;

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
            var (name, email, password) = AskUserData();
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
            var (name, email, password) = AskUserData();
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
        private bool ValidateUserData(string name, string email, string password)
        {
            if (_usersByEmail.ContainsKey(email)) return false;
            if (!InputValidator.IsValidEmail(email)) return false;
            if (!InputValidator.IsValidName(name)) return false;
            if (!InputValidator.IsValidPassword(password)) return false;

            return true;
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


