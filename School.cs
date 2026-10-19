using System;
using System.Collections.Generic;

namespace StudentGrades
{
    public class School
    {
        //Task 1: Написать метод AddGroup(group)

        //Список студентов
        private List<Student> students = new List<Student>();
        //email -> User. Пароли зарегистрированных пользователей хранятся здесь
        private Dictionary<string, User> usersByEmail = new Dictionary<string, User>(StringComparer.OrdinalIgnoreCase);
        private List<Teacher> teachers = new List<Teacher>();
        private Dictionary<int, Group> groups = new Dictionary<int, Group>();
        private GradeList gradeList = new GradeList();

        //Список всех Course
        public Dictionary<string, Course> Courses { get; } = new Dictionary<string, Course>();
        public Dictionary<int, Group> Groups => groups;

        public List<Teacher> Teachers
        {
            get { return teachers; }
        }

        private string AskEmail()
        {
            string email, input;
            do
            {
                Console.WriteLine("Введите адрес электронной почты в формате example@mail.ru");
                email = Console.ReadLine().Trim();
                while (usersByEmail.ContainsKey(email))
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
        /// <returns></returns>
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
            email = email.Trim();
            User newUser = null;
            //1. Валидация 
            if (!ValidateUserData(name, email, password)) return null;

            //2. Создаём объект в зависимости от роли
            if (role == UserRole.Student)
            {
                newUser = new Student(name, email, password);
                students.Add((Student)newUser);
            }
            else if (role == UserRole.Teacher)
            {
                newUser = new Teacher(name, email, password);
                teachers.Add((Teacher)newUser);
            }
            else
            {
                return null;
            }

            //3. Сохранение в общий словарь
            usersByEmail[email] = newUser;

            return newUser;

        }

        /// <summary>
        /// Регистрация студента, ввод и валидация.
        /// </summary>
        /// <returns></returns>
        public Student RegisterStudent()
        {
            var (name, email, password) = AskUserData();
            if (name == null) return null;

            return RegisterStudent(name, email, password);
        }
        /// <summary>
        /// Регистрация студента. Создание Student.
        /// </summary>
        /// <param name="email"></param>
        /// <param name="name"></param>
        /// <param name="password"></param>
        /// <returns></returns>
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
            student.Groups.Add(group);
            group.EnrolledStudents.Add(student);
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
        /// Общая валидация ввода
        /// </summary>
        /// <param name="name"></param>
        /// <param name="email"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        private bool ValidateUserData(string name, string email, string password)
        {
            if (usersByEmail.ContainsKey(email)) return false;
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
        /// <returns></returns>
        public User Authenticate(string email, string password)
        {
            if (usersByEmail.TryGetValue(email, out User user))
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
            gradeList.AddGrade(student, group, grade);
            return true;
        }
        public List<int> GetGrades(Student student, Group group)
        {
            if (student == null || group == null) return new List<int>();
            if (!group.EnrolledStudents.Contains(student)) return new List<int>();
            return gradeList.GetGrades(student, group);
        }
    }
}


